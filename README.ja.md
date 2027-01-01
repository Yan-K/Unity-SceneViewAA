# Scene View AA

by [Yan-K Media Works](https://Yan-K.tv/)

[English](README.md) | [繁體中文](README.zh-TW.md)

Unity の Scene ビューにアンチエイリアスをかけます。

| レンダーパイプライン | Unity |
|---|---|
| Built-in | 2022.3 から 6000.7（Unity 7000 で Built-in は廃止されました） |
| URP | 2022.3 から 7000 |

## 使い方

Scene ビューのツールバーで **AA** をクリックし、モードを選びます。初期設定は **Off** です。選んだモードは保存され、このコンピューターのすべてのプロジェクトで共有されます。

- **Off**：アンチエイリアスなし
- **FXAA**：高速ですが、少しぼやけます
- **SMAA**：FXAA よりくっきりしています
- **MSAA**：メッシュの輪郭だけを滑らかにします。Built-in でのみ使えます。サンプル数は **Project Settings > Quality > Anti Aliasing** の設定に従います。

URP では、Scene ビューのツールバーにあるエフェクトのメニューで **Post Processing** をオンにしてください。Renderer に何かを追加する必要はなく、プロジェクトのアセットも変更されません。

**AA** が見つからないときは、Scene ビューをクリックしてから <kbd>`</kbd> キーで Overlays メニューを開き、**Anti-aliasing** をオンにします。

既知の問題：Unity 6000.7 では、プロジェクトを開いたまま URP から Built-in に切り替えると、MSAA が効きません。

## インストール

### npm から

1. Unity で **Edit > Project Settings > Package Manager** を開き、Scoped Registry を追加します。
   - Name: `Yan-K`
   - URL: `https://registry.npmjs.org`
   - Scope: `com.yank`
2. **Window > Package Manager**（新しいバージョンでは **Window > Package Management > Package Manager**）を開き、**My Registries** で Scene View AA をインストールします。

### OpenUPM から

上と同じ手順で Scoped Registry を追加します。URL は `https://package.openupm.com` です。[OpenUPM CLI](https://openupm.com/docs/getting-started-cli.html) も使えます。

```
openupm add com.yank.sceneviewaa
```

### リリースから

1. [Releases](https://github.com/Yan-K/Unity-SceneViewAA/releases) から `com.yank.sceneviewaa-<バージョン>.unitypackage` をダウンロードします。
2. Unity の Project ウィンドウにドラッグするか、**Assets > Import Package > Custom Package…** でこのファイルを選びます。
3. **Import** をクリックします。Scene View AA はプロジェクトの `Packages/com.yank.sceneviewaa` に入ります。

更新するときは、`Packages/com.yank.sceneviewaa` を削除してから新しいバージョンをインポートします。

### Git で

1. コンピューターに [Git](https://git-scm.com/) をインストールします。
2. Unity で **Window > Package Manager** を開きます（新しいバージョンでは **Window > Package Management > Package Manager**）。
3. **+** をクリックし、**Add package from git URL…**（Unity 6 では **Install package from git URL…**）を選んで、次の URL を入力します。

```
https://github.com/Yan-K/Unity-SceneViewAA.git?path=/Packages/com.yank.sceneviewaa
```

## ライセンス

[MIT](LICENSE) © [Yan-K Media Works](https://Yan-K.tv/)

[SMAA](https://github.com/iryoku/smaa) を使用しています。[Third Party Notices](<Packages/com.yank.sceneviewaa/Third Party Notices.md>) をご覧ください。
