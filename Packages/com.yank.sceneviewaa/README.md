# Scene View AA

Anti-aliasing for the Scene View of Unity.

| Render pipeline | Unity |
|---|---|
| Built-in | 2022.3 to 6000.7 (Unity 7000 removed it) |
| URP | 2022.3 to 7000 |

## Use

Click **AA** on the toolbar of the Scene View and choose a mode. It starts as **Off**. Unity remembers your choice for all projects on your computer.

- **Off**: no anti-aliasing
- **FXAA**: fast, and a little blurry
- **SMAA**: sharper than FXAA
- **MSAA**: only smooths the edges of meshes. Only in the Built-in Render Pipeline, with the sample count of **Project Settings > Quality > Anti Aliasing**.

In URP, turn on **Post Processing** in the effects menu of the Scene View toolbar. You don't have to add anything to the Renderer, and your assets don't change.

If you can't see **AA**, click in the Scene View, press the <kbd>`</kbd> key to open the Overlays menu, and turn on **Anti-aliasing**.

Known issue: in Unity 6000.7, MSAA has no effect after you switch a project from URP to the Built-in Render Pipeline while it is open.

## Install

1. In Unity open **Edit > Project Settings > Package Manager** and add a scoped registry:
   - Name: `Yan-K`
   - URL: `https://registry.npmjs.org`
   - Scope: `com.yank`
2. Open the Package Manager, choose **My Registries** and install Scene View AA.

## Links

- [繁體中文](https://github.com/Yan-K/Unity-SceneViewAA/blob/main/README.zh-TW.md)
- [日本語](https://github.com/Yan-K/Unity-SceneViewAA/blob/main/README.ja.md)
- [License](LICENSE.md)
- [Third Party Notices](<Third Party Notices.md>)
