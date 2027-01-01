# Scene View AA

by [Yan-K Media Works](https://Yan-K.tv/)

[English](README.md) | [日本語](README.ja.md)

Unity Scene View 的抗鋸齒。

| Render pipeline | Unity |
|---|---|
| Built-in | 2022.3 到 6000.7（Unity 7000 移除了 Built-in） |
| URP | 2022.3 到 7000 |

## 使用

按 Scene View 工具列的 **AA** 選擇模式，預設是 **Off**。選擇會記住，這台電腦的所有專案共用。

- **Off**：不做抗鋸齒
- **FXAA**：速度快，畫面會稍微模糊
- **SMAA**：比 FXAA 清晰
- **MSAA**：只處理模型的邊緣。只有 Built-in 能用，倍數跟著 **Project Settings > Quality > Anti Aliasing**。

使用 URP 時，要在 Scene View 工具列的效果選單打開 **Post Processing**。不用在 Renderer 加任何東西，也不會改到專案的資產。

看不到 **AA** 時，先點一下 Scene View，按 <kbd>`</kbd> 鍵打開 Overlays 選單，再打開 **Anti-aliasing**。

已知問題：在 Unity 6000.7，專案開著時從 URP 切到 Built-in 後，MSAA 沒有效果。

## 安裝

### 從 npm

1. 在 Unity 打開 **Edit > Project Settings > Package Manager**，新增一個 Scoped Registry：
   - Name: `Yan-K`
   - URL: `https://registry.npmjs.org`
   - Scope: `com.yank`
2. 打開 **Window > Package Manager**（較新的版本：**Window > Package Management > Package Manager**），選 **My Registries**，再安裝 Scene View AA。

### 從 OpenUPM

照上面的方式新增 Scoped Registry，URL 改用 `https://package.openupm.com`。也可以用 [OpenUPM CLI](https://openupm.com/docs/getting-started-cli.html)：

```
openupm add com.yank.sceneviewaa
```

### 從 release

1. 從 [Releases](https://github.com/Yan-K/Unity-SceneViewAA/releases) 下載 `com.yank.sceneviewaa-<版本>.unitypackage`。
2. 拖進 Unity 的 Project 視窗，或選 **Assets > Import Package > Custom Package…** 再選這個檔案。
3. 按 **Import**。Scene View AA 會裝在專案的 `Packages/com.yank.sceneviewaa`。

更新時，先刪掉 `Packages/com.yank.sceneviewaa` 再匯入新版本。

### 用 Git

1. 在電腦上安裝 [Git](https://git-scm.com/)。
2. 在 Unity 打開 **Window > Package Manager**（較新的版本：**Window > Package Management > Package Manager**）。
3. 按 **+**，選 **Add package from git URL…**（Unity 6：**Install package from git URL…**），輸入：

```
https://github.com/Yan-K/Unity-SceneViewAA.git?path=/Packages/com.yank.sceneviewaa
```

## 授權

[MIT](LICENSE) © [Yan-K Media Works](https://Yan-K.tv/)

使用了 [SMAA](https://github.com/iryoku/smaa)，見 [Third Party Notices](<Packages/com.yank.sceneviewaa/Third Party Notices.md>)。
