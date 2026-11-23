# 林中小女巫 综合助手

[English](README.md) · [下载最新版](https://github.com/jeanmuss/little-witch-in-the-woods-grab-items/releases/latest)

WitchGrab 是适用于 Windows Steam **构建 26607892**（App ID 1594940）的非官方游戏助手。载入存档后按 **F10** 打开面板。

- 浏览和搜索物品，查看当前任务需求、村民最爱的礼物和猫咪最喜欢的鱼。左键取 1 件，右键取 10 件，整批放得下才添加。部分剧情道具和需要亲手调制的任务成品仅展示。目录会过滤缺失本地化的占位条目。
- 角色移速提供 **1×、1.5×、2×**，适用于步行、跑步和扫帚骑行。
- 序章完成后可选择 **1×、2×、8×** 游戏速度。对话、暂停或切换区域时会恢复正常速度。鼠标悬停在游戏加速区时可查看任务素材和剧情触发可能漏载的提示。
- 「懒人钓鱼」在成功上钩后跳过连按小游戏，由原生流程结算。
- 「成就进度」查看当前存档进度，以及稀有生物、女巫车站、糖果交付和利托的 Steam 账户累计次数。

## 游戏截图

以下实机截图展示取物与成就页面，拍摄于 1.0.0 标题更新前。

![取物目录](docs/screenshots/item-catalog.jpg)

![成就进度](docs/screenshots/achievement-progress.jpg)

![英文鱼类目录](docs/screenshots/fish-catalog-en.jpg)

## 安装或更新

1. 退出游戏。升级前用旧版备份还原游戏文件。安装器要求构建 **26607892** 的原版文件。
2. 从 Releases 下载并解压 **WitchGrab-v1.0.0-Steam-26607892.zip**。下载 [Mono.Cecil 0.11.4](https://www.nuget.org/packages/Mono.Cecil/0.11.4)，解出其中的 `lib/netstandard2.0/Mono.Cecil.dll`。
3. 在 PowerShell 7 执行以下命令，替换成实际路径。终端需要有游戏目录的写入权限。

```powershell
./install.ps1 -GameDir 'D:/SteamLibrary/steamapps/common/Little Witch in the Woods' -CecilPath 'D:/Tools/Mono.Cecil.dll'
```

安装器会校验原文件、创建备份并输出备份位置。卸载时先退出游戏，用同一脚本指定 `-GameDir` 和 `-RestoreBackup '<备份目录>'`。Steam 更新可能覆盖补丁。

请下载 Release 中指定的安装包。GitHub 自动生成的源码包提供源码和补丁脚本。
