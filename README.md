# Scene View AA

by [Yan-K Media Works](https://Yan-K.tv/)

[繁體中文](README.zh-TW.md) | [日本語](README.ja.md)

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

### From npm

1. In Unity open **Edit > Project Settings > Package Manager** and add a scoped registry:
   - Name: `Yan-K`
   - URL: `https://registry.npmjs.org`
   - Scope: `com.yank`
2. Open **Window > Package Manager** (newer versions: **Window > Package Management > Package Manager**), choose **My Registries** and install Scene View AA.

### From OpenUPM

Add a scoped registry as above, with the URL `https://package.openupm.com`. Or use the [OpenUPM CLI](https://openupm.com/docs/getting-started-cli.html):

```
openupm add com.yank.sceneviewaa
```

### From a release

1. Download `com.yank.sceneviewaa-<version>.unitypackage` from [Releases](https://github.com/Yan-K/Unity-SceneViewAA/releases).
2. Drag it into the Project window of Unity, or choose **Assets > Import Package > Custom Package…** and select it.
3. Click **Import**. Scene View AA is now in `Packages/com.yank.sceneviewaa` of your project.

To update, delete `Packages/com.yank.sceneviewaa` before you import the new version.

### With Git

1. Install [Git](https://git-scm.com/) on your computer.
2. In Unity open **Window > Package Manager** (newer versions: **Window > Package Management > Package Manager**).
3. Click **+**, choose **Add package from git URL…** (Unity 6: **Install package from git URL…**) and enter:

```
https://github.com/Yan-K/Unity-SceneViewAA.git?path=/Packages/com.yank.sceneviewaa
```

## License

[MIT](LICENSE) © [Yan-K Media Works](https://Yan-K.tv/)

Uses [SMAA](https://github.com/iryoku/smaa). See [Third Party Notices](<Packages/com.yank.sceneviewaa/Third Party Notices.md>).
