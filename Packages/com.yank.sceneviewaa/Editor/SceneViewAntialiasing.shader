Shader "Hidden/YanK/SceneViewAntialiasing"
{
    Properties
    {
        [HideInInspector] _MainTex ("", 2D) = "white" {}
        [HideInInspector] _AreaTex ("", 2D) = "black" {}
        [HideInInspector] _SearchTex ("", 2D) = "black" {}
    }

    HLSLINCLUDE
    #pragma target 3.5
    #include "UnityCG.cginc"

    Texture2D _MainTex;
    float4 _MainTex_TexelSize;
    SamplerState sampler_LinearClamp;
    SamplerState sampler_PointClamp;

    // TexelSize.y is negative when Unity flips the image.
    #define TEXEL abs(_MainTex_TexelSize)

    float3 Encode(float3 c)
    {
        #ifdef UNITY_COLORSPACE_GAMMA
        return c;
        #else
        return c <= 0.0031308 ? c * 12.92 : 1.055 * pow(max(c, 1e-5), 1.0 / 2.4) - 0.055;
        #endif
    }

    float3 Decode(float3 c)
    {
        #ifdef UNITY_COLORSPACE_GAMMA
        return c;
        #else
        return c <= 0.04045 ? c / 12.92 : pow((c + 0.055) / 1.055, 2.4);
        #endif
    }

    v2f_img Vert(appdata_img v)
    {
        v2f_img o;
        UNITY_INITIALIZE_OUTPUT(v2f_img, o);
        o.pos = UnityObjectToClipPos(v.vertex);
        o.uv = v.texcoord;
        return o;
    }
    ENDHLSL

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        // The Scene View clips values above 1 when it displays them. Clip first, or very bright edges stay jagged.
        Pass
        {
            Name "Copy"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            float4 Frag(v2f_img i) : SV_Target
            {
                return float4(saturate(_MainTex.SampleLevel(sampler_PointClamp, i.uv, 0).rgb), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Copy to gamma"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            float4 Frag(v2f_img i) : SV_Target
            {
                return float4(Encode(saturate(_MainTex.SampleLevel(sampler_PointClamp, i.uv, 0).rgb)), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "FXAA"
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #define CONTRAST_ABSOLUTE 0.0312
            #define CONTRAST_RELATIVE 0.125
            #define SUBPIXEL 0.75
            #define SEARCH_STEPS 10
            static const float k_Steps[SEARCH_STEPS] = { 1, 1, 1, 1, 1.5, 2, 2, 2, 4, 8 };

            float Luma(float2 uv)
            {
                return dot(_MainTex.SampleLevel(sampler_LinearClamp, uv, 0).rgb, float3(0.299, 0.587, 0.114));
            }

            float4 Frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float2 px = TEXEL.xy;
                float3 color = _MainTex.SampleLevel(sampler_PointClamp, uv, 0).rgb;

                float m = Luma(uv);
                float n = Luma(uv + px * float2(0, 1)), s = Luma(uv - px * float2(0, 1));
                float e = Luma(uv + px * float2(1, 0)), w = Luma(uv - px * float2(1, 0));
                float high = max(m, max(max(n, s), max(e, w)));
                float contrast = high - min(m, min(min(n, s), min(e, w)));
                if (contrast < max(CONTRAST_ABSOLUTE, CONTRAST_RELATIVE * high))
                    return float4(Decode(color), 1);

                float ne = Luma(uv + px), sw = Luma(uv - px);
                float nw = Luma(uv + px * float2(-1, 1)), se = Luma(uv + px * float2(1, -1));

                // How far this pixel differs from its surroundings: softens single pixels and thin lines.
                float average = (2 * (n + s + e + w) + ne + nw + se + sw) / 12;
                float subpixel = smoothstep(0, 1, saturate(abs(average - m) / contrast));
                subpixel = subpixel * subpixel * SUBPIXEL;

                float horizontalEdge = 2 * abs(n + s - 2 * m) + abs(ne + se - 2 * e) + abs(nw + sw - 2 * w);
                float verticalEdge = 2 * abs(e + w - 2 * m) + abs(ne + nw - 2 * n) + abs(se + sw - 2 * s);
                bool horizontal = horizontalEdge >= verticalEdge;

                // Step across the edge, towards the side with the larger difference.
                float positive = horizontal ? n : e, negative = horizontal ? s : w;
                float positiveGradient = abs(positive - m), negativeGradient = abs(negative - m);
                bool towardsPositive = positiveGradient >= negativeGradient;
                float across = (horizontal ? px.y : px.x) * (towardsPositive ? 1 : -1);
                float edgeLuma = 0.5 * (m + (towardsPositive ? positive : negative));
                float threshold = 0.25 * max(positiveGradient, negativeGradient);

                // Walk along the edge in both directions until it ends.
                float2 edgeUV = uv + (horizontal ? float2(0, across) : float2(across, 0)) * 0.5;
                float2 along = horizontal ? float2(px.x, 0) : float2(0, px.y);
                float distanceA = 0, distanceB = 0, deltaA = 0, deltaB = 0;
                bool endA = false, endB = false;
                [unroll] for (int k = 0; k < SEARCH_STEPS; k++)
                {
                    if (!endA)
                    {
                        distanceA += k_Steps[k];
                        deltaA = Luma(edgeUV + along * distanceA) - edgeLuma;
                        endA = abs(deltaA) >= threshold;
                    }
                    if (!endB)
                    {
                        distanceB += k_Steps[k];
                        deltaB = Luma(edgeUV - along * distanceB) - edgeLuma;
                        endB = abs(deltaB) >= threshold;
                    }
                }

                // Blend only on the side of the edge that the nearest end belongs to.
                bool nearestIsA = distanceA <= distanceB;
                bool endIsBrighter = (nearestIsA ? deltaA : deltaB) >= 0;
                float edge = endIsBrighter == (m - edgeLuma >= 0)
                    ? 0
                    : 0.5 - min(distanceA, distanceB) / (distanceA + distanceB);

                float offset = max(subpixel, edge) * across;
                uv += horizontal ? float2(0, offset) : float2(offset, 0);
                return float4(Decode(_MainTex.SampleLevel(sampler_LinearClamp, uv, 0).rgb), 1);
            }
            ENDHLSL
        }

        HLSLINCLUDE
        #define SMAA_PRESET_MEDIUM
        #define SMAA_CUSTOM_SL
        #define SMAATexture2D(tex) Texture2D tex
        #define SMAATexturePass2D(tex) tex
        #define SMAASampleLevelZero(tex, uv) tex.SampleLevel(sampler_LinearClamp, uv, 0)
        #define SMAASampleLevelZeroPoint(tex, uv) tex.SampleLevel(sampler_PointClamp, uv, 0)
        #define SMAASampleLevelZeroOffset(tex, uv, offset) tex.SampleLevel(sampler_LinearClamp, uv, 0, offset)
        #define SMAASample(tex, uv) tex.Sample(sampler_LinearClamp, uv)
        #define SMAASampleOffset(tex, uv, offset) tex.Sample(sampler_LinearClamp, uv, offset)
        // Only edge detection uses this one. It needs gamma values, to find the edges that the eye sees.
        #define SMAASamplePoint(tex, uv) float4(Encode(tex.Sample(sampler_PointClamp, uv).rgb), 1)
        #define SMAA_FLATTEN [flatten]
        #define SMAA_BRANCH [branch]
        #define SMAA_RT_METRICS TEXEL
        #define mad(a, b, c) ((a) * (b) + (c))
        ENDHLSL

        Pass
        {
            Name "SMAA edges"
            HLSLPROGRAM
            #pragma vertex VertEdges
            #pragma fragment Frag
            #include "SMAA/SMAA.hlsl"

            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 offsets[3] : TEXCOORD1;
            };

            Varyings VertEdges(appdata_img v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                SMAAEdgeDetectionVS(o.uv, o.offsets);
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                return float4(SMAAColorEdgeDetectionPS(i.uv, i.offsets, _MainTex), 0, 0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "SMAA weights"
            HLSLPROGRAM
            #pragma vertex VertWeights
            #pragma fragment Frag
            #include "SMAA/SMAA.hlsl"

            Texture2D _AreaTex;
            Texture2D _SearchTex;

            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 pixel : TEXCOORD1;
                float4 offsets[3] : TEXCOORD2;
            };

            Varyings VertWeights(appdata_img v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                SMAABlendingWeightCalculationVS(o.uv, o.pixel, o.offsets);
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                return SMAABlendingWeightCalculationPS(i.uv, i.pixel, i.offsets, _MainTex, _AreaTex, _SearchTex, 0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "SMAA blend"
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex VertBlend
            #pragma fragment Frag
            #include "SMAA/SMAA.hlsl"

            Texture2D _BlendTex;

            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 offset : TEXCOORD1;
            };

            Varyings VertBlend(appdata_img v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                SMAANeighborhoodBlendingVS(o.uv, o.offset);
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                return SMAANeighborhoodBlendingPS(i.uv, i.offset, _MainTex, _BlendTex);
            }
            ENDHLSL
        }

        // An image effect leaves Unity's target without the scene's depth. Put it back, or the grid shows through objects.
        Pass
        {
            Name "Depth"
            ColorMask 0
            ZWrite On
            HLSLPROGRAM
            #pragma vertex VertDepth
            #pragma fragment Frag

            Texture2D<float> _CameraDepthTexture;

            float4 VertDepth(uint id : SV_VertexID) : SV_POSITION
            {
                return float4(id == 1 ? 3 : -1, id == 2 ? 3 : -1, 0, 1);
            }

            float Frag(float4 pos : SV_POSITION) : SV_Depth
            {
                return _CameraDepthTexture.Load(int3(pos.xy, 0));
            }
            ENDHLSL
        }
    }
}
