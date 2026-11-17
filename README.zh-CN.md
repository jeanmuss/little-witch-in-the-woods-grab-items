# 林中小女巫 · WitchGrab 取物面板

[English](README.md) · [下载最新版](https://github.com/jeanmuss/little-witch-in-the-woods-grab-items/releases/latest)

适用于 Windows Steam **构建 26607892**（App ID 1594940）。载入存档后按 **F10** 开关面板。左键取 1 件，右键取 10 件，整批放不下时不添加。面板支持当前任务物品、NPC 最爱的礼物和猫咪喜爱的鱼。角色移速有 1×、1.5×、2× 三档，游戏时间另有独立的 2× 开关。

## 安装

1. 退出游戏，确认游戏是上述构建的原版文件。已装旧版 WitchGrab 时，先用旧备份恢复。
2. 从 Releases 解压 **WitchGrab-v0.1.8-Steam-26607892.zip**。从 [NuGet](https://www.nuget.org/packages/Mono.Cecil/0.11.4) 下载 **Mono.Cecil 0.11.4**，解出其中的 `lib/netstandard2.0/Mono.Cecil.dll`。
3. 在 PowerShell 7 执行下方命令，把两个路径换成实际位置。游戏装在 Program Files 时，请使用有写入权限的终端。

```powershell
./install.ps1 -GameDir 'D:/SteamLibrary/steamapps/common/Little Witch in the Woods' -CecilPath 'D:/Tools/Mono.Cecil.dll'
```

安装器会校验原文件并输出备份位置。卸载时先退出游戏，用同一脚本指定 `-GameDir` 和 `-RestoreBackup '<备份目录>'`。Steam 更新可能覆盖补丁。取独一无二或剧情物品前请备份存档。

请下载 Release 中的安装包，GitHub 自动生成的源码包不含已编译 MOD。
