# Minion Humanizer（宠物拟人）

把**你自己召唤的宠物（minion）**与**陆行鸟搭档**改成人类骨骼模型，让 Glamourer / Penumbra 的人形换装链路对它们生效，并且全程跟着你跑。

这就是以前 Glamourer 的 "Turn Human" 按钮做的事——它被作者在 1.6.0.0 版本里删掉了。本插件是它的独立重写版，只做这一件事，并处理掉了当初被删的三个理由。

> 当前版本：**v1.30.0.0** —— 移除了早期版本中的召唤物支持，只保留**宠物（minion / 跟宠坐骑）**与**陆行鸟搭档**。

> ⚠️ 第三方插件，处于游戏 ToS 的灰色地带。仅对你自己的随从生效，是纯客户端视觉改动。使用风险自负。

---

## 安装

### 插件库安装（推荐）

1. 启动游戏，输入 `/xlsettings` 打开 Dalamud 设置。
2. 切到 **「实验性 / Experimental」** 页，在 **「自定义插件仓库 / Custom Plugin Repositories」** 里加入下面这一行：

   ```
   https://raw.githubusercontent.com/MISAEKU/DalamudPlugins/main/pluginmaster.json
   ```

3. 保存并关闭设置。
4. 输入 `/xlplugins`，在插件列表里找到 **Minion Humanizer**，点安装并启用。
5. 游戏里召唤一只宠物，然后输入：

   ```
   /mhuman
   ```

   宠物应该会变成人形；再输入一次 `/mhuman` 即可还原。

想更新时，在 `/xlplugins` 里点更新或重新加载即可。

> 首次使用建议：**先在安全区、宠物处于跟随状态时**打开开关，观察 10 秒；没有异常再离开安全区、再进副本。有异常就输入 `/mhuman revert`，或者在 `/xlplugins` 里禁用插件（禁用时会自动把宠物写回原样）。

---

## 功能概览

- **宠物（minion）与跟宠坐骑**：变成人形，支持 Glamourer 设计、独立待机动作、贴地补偿、体型缩放、表情 / 动作。
- **陆行鸟搭档**：独立一页配置，按名字关键字 / 数据 ID + 距离识别，可单独使用与宠物不同的设计、待机与视觉修正。
- **Glamourer 设计**：下拉选择设计，支持监视设计文件实时同步；不依赖 Glamourer IPC。
- **视觉修正**：贴地补偿（飞行类宠物防浮空）与体型缩放，仅作用于渲染层，可随时归零。
- **骑乘隔离**：骑乘期间临时停用并还原，落骑后自动恢复。
- **安全**：只处理自己的宠物（`Companion.Owner == 本地玩家`）与特征匹配的陆行鸟，结构上不触碰玩家和其他玩家；不注册 IPC，不进同步工具的状态系统。
- **还原**：关闭开关 / 还原命令 / 禁用或卸载插件时都会把模型、位置与缩放写回原样。

---

## 命令

```
/minionhuman                    切换开 / 关（简写 /mhuman）
/minionhuman on | off           明确开关
/minionhuman status             看当前状态、Glamourer 设计、当前动作、短路是否生效
/minionhuman diag               自检报告（每只目标的 ModelCharaId / DrawOffset 等）
/minionhuman apply              强制重新施加一次
/minionhuman revert             立刻还原
/minionhuman emote <名|ID>      在目标身上播放表情 / 动作（如 /mhuman emote 挥手）
/minionhuman stop               停止表情、恢复正常
/minionhuman config             打开设置窗口
```

设置窗口页签：**总览 / 宠物 / 陆行鸟搭档 / 高级**。

- **总览**：总开关、正在处理的目标、立即施加 / 还原 / 输出自检报告。
- **宠物**：外观（Glamourer 设计 / 回退来源）、视觉修正、待机动作、表情列表。
- **陆行鸟搭档**：启用与识别（关键字 / 数据 ID / 最大距离）、外观、视觉修正、待机动作、候选探测。
- **高级**：类型限制短路范围、坐骑 / 跟宠开关、强制跟随、自动重施、巡检间隔、失败上限、聊天 / 日志输出。

---

## 使用注意 / 已知限制

1. 当前对应 **Dalamud API Level 15 / .NET 10（FFXIV 7.5）**。其他 API Level 请修改 `MinionHumanizer.csproj` 里的 `Dalamud.NET.Sdk` 版本号。
2. **陆行鸟搭档**在对象表里是 NPC 类 actor，没有可硬校验的归属字段，只能靠名字 / 数据 ID + 距离识别——这是已知且接受的取舍。
3. **人形宠物不会有人的行为**：它还是宠物 AI，走路 / 待机动画用的是宠物那套；想播放人的表情或动作请用表情列表。
4. **Glamourer 设计是快照式的**：施加时会读取当时的设计内容；开启实时同步后，在 Glamourer 里保存设计会自动应用。
5. 不要对别人的宠物动手——功能上做不到（`Owner` 校验）。
6. 插件禁用 / 卸载时会自动还原；如果游戏崩溃没来得及还原，宠物的外观本来就会在下次召唤时从零重建。

---

## 从源码构建

```bat
build.cmd                 :: Release 构建，产物在 dist/MinionHumanizer/
build.cmd Debug           :: Debug 构建
build.cmd Release -Zip    :: 额外打包 dist/MinionHumanizer.zip
```

`build.cmd` 会自动解析 .NET 10 SDK 与 Dalamud 程序集目录（`%APPDATA%\XIVLauncherCN\addon\Hooks\dev\`、`%APPDATA%\XIVLauncher\addon\Hooks\dev\` 或环境变量 `DALAMUD_HOME`）。产物为 `MinionHumanizer.dll` 与 `MinionHumanizer.json`。

> Windows 默认 PowerShell 执行策略为 `Restricted`，请通过 `build.cmd` 入口构建（内部使用 `-ExecutionPolicy Bypass` 调用 `build.ps1`），不要直接运行 `.ps1`。

---

## 出处与许可

本插件为独立重写，未复制 Glamourer 或 Brio 的代码；实现思路与关键常量来自它们的公开源码，详见 `NOTICE`：

- **Glamourer**（Apache-2.0, Ottermandias）
- **Brio**（GPL-3.0, Etheirys 等）
- **FFXIVClientStructs**、**Dalamud**

本插件以 **MIT** 授权发布，见 `LICENSE`。
