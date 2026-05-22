# Relic Bar Toggle

Relic Bar Toggle 是一个很小的《杀戮尖塔 2》mod，用来给遗物栏增加显示/隐藏快捷键。

当遗物数量很多时，遗物栏会遮挡大量游戏画面。安装后按 `T` 可以切换遗物栏显示状态，不修改玩法数据、遗物效果或存档。

[English README](README.md)

## 功能

- 按 `T` 隐藏或显示遗物栏。
- 直接调用游戏自带的 `NRelicInventory.AnimHide()` 和 `AnimShow()` UI 方法。
- 不依赖 BaseLib。
- 不包含 `.pck` 素材。
- 不影响游戏玩法。

## 环境要求

- 已启用 mod 加载的《杀戮尖塔 2》。
- 如果从源码构建，需要 .NET 9 SDK。

## 安装

1. 从 GitHub release 下载 `RelicBarToggle-v0.1.0.zip`。
2. 将压缩包里的 `RelicBarToggle` 文件夹解压到游戏的 `mods` 目录。
3. 重启《杀戮尖塔 2》，并加载 mod。

macOS Steam 版通常位于：

```text
~/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods/
```

安装后的目录结构应该是：

```text
mods/
  RelicBarToggle/
    RelicBarToggle.dll
    RelicBarToggle.pdb
    RelicBarToggle.json
```

## 构建

```bash
dotnet build RelicBarToggle.csproj -c Release
```

构建后的 DLL 位于：

```text
.godot/mono/temp/bin/Release/
```

## 说明

默认按键注册为 Godot input action：`relic_bar_toggle`。当前版本内置默认按键为 `T`，暂未提供游戏内设置界面。

## 许可证

MIT
