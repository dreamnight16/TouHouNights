# 东方阵符录（TouHouNights）

SAST 游戏开发与设计组免试题 · 程序方向 · **选项二 选项 B：自动塔防与子弹追踪系统**。

以东方 Project 为主题的即时部署塔防。敌人从三条路线进攻基地，玩家用灵力部署五种塔，配合撤退、符卡技能和弹幕防守。攻击自动进行，建造与战斗同时推进；标题页提供战役、单关练习、音乐盒和设置。

## 架构与对象

下图由当前 `Assets/Scripts` 的类型与 `tools/Build-Windows.ps1` 的构建路径绘制，是结构图，不是运行截图。实线表示代码引用，虚线表示 token 的依赖方向；底部构建与截图验收未在本机执行，原因见「验证范围」。

![运行时结构：启动、模拟、界面对象与构建验收链](docs/architecture.svg)

### 对象表

| 场景 | 对象与组成 | 数据 / 动作 |
| --- | --- | --- |
| 标题页 | `FrontEndUi.BuildHome`：MoonHalo、Moon、MoonCarve、Kicker、Title、EnglishTitle、HomeMeta、ColumnRule，以及 5 个 MenuRow | 读取标题、最高分与设置；开始游戏、练习模式、音乐盒、设置、退出 |
| 练习 / 音乐盒 / 设置 | `BuildPractice`、`BuildMusicBox`、`BuildSettings`：5 关进度行；5 首曲目行和播放器面板；音量滑条、镜头开关、全屏按钮 | `GameConfig` 的关卡数据、`BattleMusic` 的曲目状态、`GameSettings` 的持久设置；选关、切歌、调音量、开关镜头、切换全屏 |
| 战斗 HUD | `BattleUiRoot.Build` 与 `.Views`：TopBand、MissionTag、Readout（击破 / 出现 / 结界耐久）、TimeControls、Barrage、Hand（5 张 DeployCard）、EnemyIntel、Alert | 按帧读取 `GameManager`、`WaveSpawner`、`TowerPlacer`；切倍速、暂停、切换索敌、发动弹幕、部署塔、悬停查看敌人 |
| 塔详情 | `BuildDossier`：标题、耐久、属性、符卡状态；符卡发动与撤退按钮 | 选中 `Tower` 后显示；攻击塔可发动 BOOM，任意塔可撤退并返还灵力 |
| 暂停 | `BuildPause`：全屏遮罩、Cut 面板、PAUSED 水印、继续 / 重新开始 / 音乐 / 返回标题 | 由 `GameManager.IsPaused` 驱动；恢复、重开、静音、返回标题 |
| 结算 | `BuildResult`：遮罩、RESULT / 作战结果、标题、色带、评级、统计、记录标记、再来一次 / 返回标题 | 读取 `GameResult`；重开当前战役或练习、返回标题 |

### 视觉与 token

战斗 HUD、前端页、塔详情和暂停/结算的调色、字号、间距、描边与动效通过 `BattleUiTheme` / `TdTheme` 读取 `DndlTokens`。后者逐项固定 DNDL 3.0.0-rc.1 `tokens.css` 的 terminal 主题：paper 与 terminal 各 20 个颜色角色、terminal 的 accent-1..8、14 个 system 语义角色（bg / surface / surface-2 / ink / muted / line / line-strong / primary / on-primary / secondary / success / warning / danger / focus）和 5 项 content（terminal accent-1..5）。背景 `#0b0d0e`、surface `#111416`、ink `#edefe9`、signal `#35d5d9`、focus `#6ff0f2`；没有复制网页 CSS，也没有为对比度手改上游值。3.0 固定层不提供响应式字号，UGUI 直接取固定像素：display 64 / title 46 / section 34 / heading 26 / body 14 / label 11 / meta 10。几何零圆角、描边 1px，控件高只用 28 / 32 / 40 / 48；运行时 UI 不使用渐变、玻璃、模糊或内高光；`UiCorner.Diagonal` 只用于切角卡片，不是圆角。字体仍是原有的 Noto Sans CJK SC 单一字族，DNDL 的宋体标题 / 窄体数字 / 等宽技术信息角色尚未接入，属于未完成项。世界空间血条按血量在绿 / 黄 / 红间插值，用方形轨道，属于战斗读数而非 token 语义色。

## 运行

### Windows 发布包

[下载 Windows x64 发布包](https://github.com/dreamnight16/TouHouNights/releases/download/v1.0.0-submission/TouHouNights-Windows-x64.zip)。

1. 下载 ZIP，并将**整个压缩包**解压到一个文件夹。
2. 运行 `TouHouNights.exe`。
3. 保留 `UnityPlayer.dll`、`TouHouNights_Data`、`MonoBleedingEdge` 等随包文件，与 EXE 放在同一目录；不要只复制 EXE。

### Unity 工程

1. 安装 **Unity 6000.5.9f1**，通过 Unity Hub 打开本项目根目录。
2. 等待资源导入，打开 `Assets/Scenes/Bootstrap.unity`。
3. 点击 Play，进入标题页后选择「开始游戏」或「练习模式」。

场景启动由 [GameBootstrap.cs](Assets/Scripts/Core/GameBootstrap.cs) 完成，相机、地图、单位和界面在运行时创建。Windows 构建使用 Bootstrap 场景。

### 从源码重新构建

安装同版本 Unity 的 Windows Build Support（Mono），在项目根目录执行 `powershell -ExecutionPolicy Bypass -File tools/Build-Windows.ps1`，输出为 `Builds/Windows/`。脚本在独立构建副本中使用编辑器自带的 UGUI/TMP 源码，绕过本机已复现的包管理器解析错误；不会将缓存或临时 Vendor 源码加入提交工程。正常包解析环境也可使用 Unity 菜单 `Tools > Tower Defense > Build Windows Submission`。

本机 Unity 许可证不可用，上述构建流程未执行；构建结果与发布包均未复验。

## 操作

| 操作 | 作用 |
| --- | --- |
| 点击部署卡 / 数字键 `1–5` | 依次选择速射、狙击、导弹、减速、治疗塔 |
| 左键点击可部署空格 | 放置当前塔类型；道路、基地和已占用格不可部署，需有足够灵力和部署位 |
| 左键点击已有塔 | 查看耐久、属性、符卡状态和撤退返还 |
| 鼠标悬停敌人 | 查看敌人耐久、速度、灵力奖励和距离等信息 |
| 塔详情中的「撤退」按钮 | 撤回选中塔，返还造价的 50% 灵力 |
| 塔详情中的「符卡发动」按钮（BOOM） | 攻击塔累计造成伤害后，释放一次范围爆炸；减速和治疗塔没有该技能 |
| `E` / 弹幕「发动」按钮 | 威力充满后释放全局弹幕；使用后清空威力 |
| 「目标」按钮 | 循环切换最近、残血、突进三种索敌策略 |
| `Space` / `Ⅱ` 按钮 | 暂停或继续 |
| `X` / 倍速按钮 | 切换 `0.5× / 1× / 2× / 4×`；`X` 切换时会继续游戏 |
| `R` | 重开当前战役或所选练习关 |
| `Esc` | 战斗中取消已选塔；暂停时继续；前端子页返回标题页 |

撤退与 BOOM 通过塔详情按钮操作，没有独立键盘快捷键。暂停菜单可切换音乐、重新开始或返回标题；设置页可调整音量、镜头效果及全屏状态。

暂停或结算期间，敌人、塔和弹体的战斗更新停止；暂停菜单和界面仍可操作。

## 五种塔

| 键位 | 塔名 | 职能 |
| --- | --- | --- |
| 1 | 博丽御札 | 单体速射 |
| 2 | 银刃飞刀 | 单体高伤 |
| 3 | 七曜追星 | 追踪弹与范围伤害 |
| 4 | 冰霜结界 | 持续范围减速，不发射子弹 |
| 5 | 祈愿之阵 | 持续修复范围内友方塔，不发射子弹 |

塔与敌人均有耐久，敌人可攻击塔；被击毁的塔返还 20% 造价。单位数值、刷怪时间和关卡倍率集中在 [GameConfig.cs](Assets/Scripts/Core/GameConfig.cs)。

## 战役、评分与练习

战役连续进行五关，每关刷怪完毕且场上敌人清空后计为通过，再发放补给并进入下一关。评级依据**本局实际通过关数**，失败不会抹掉已经通过的关卡。

| 已通过关数 | 评级 | 综合评分区间 |
| --- | --- | --- |
| 0 | C | 0–59 |
| 1 | B | 60–69 |
| 2 | A | 70–79 |
| 3 | S | 80–89 |
| 4 | V | 90–94 |
| 5 | V | 95–99 |

同档评分由击破比例、剩余生命和最高连击决定；击破、连击比例以本局实际刷出的敌人数为分母。仅在**战役五关胜利、全部敌人击破且无漏怪**时获得 **100 分、Φ**。累计通过第 1–5 关的设计目标为 `80% / 60% / 40% / 20% / 5%`，这些是难度目标，尚非真人统计结果。

练习模式只进行所选一关，实际清场数最多为 1；评分按该局表现计算，不授予战役 Φ，也不更新战役最高得分。结算中的「得分」是击破奖励累计值，与 0–100 的综合评分分别显示。

## 题目要求与进阶挑战

门槛功能包括敌人沿路线移动、受伤死亡、抵达基地扣除生命，防御塔范围索敌与发射子弹，以及子弹命中扣血后回收。

| 级别 | 实现 | 对应源码 |
| --- | --- | --- |
| ★ | 追踪弹持续转向，速度向目标方向收敛 | [Projectile.cs](Assets/Scripts/Actors/Projectile.cs)：`Update` |
| ★★ | 目标失效后，追踪弹尝试就近重锁；无法重锁的弹体逐渐缩小、淡出 | [Projectile.cs](Assets/Scripts/Actors/Projectile.cs)：`TryRetarget`、`BeginFade`、`UpdateFade` |
| ★★★ | 导弹命中后产生 AOE 范围伤害 | [Projectile.cs](Assets/Scripts/Actors/Projectile.cs)：`Impact`；[GameManager.cs](Assets/Scripts/Core/GameManager.cs)：`DamageEnemiesInRadius` |
| ★★★★ | 五种塔覆盖速射、高伤、AOE、减速与治疗 | [Tower.cs](Assets/Scripts/Actors/Tower.cs)、[GameConfig.cs](Assets/Scripts/Core/GameConfig.cs) |
| ★★★★★ | 三种索敌策略可切换：距离最近、血量比例最低、距基地最近 | [Definitions.cs](Assets/Scripts/Data/Definitions.cs)：`TargetingPriority`；[GameManager.cs](Assets/Scripts/Core/GameManager.cs)：`SelectTarget` |

## 技术实现

- **Unity / C#**：使用 SpriteRenderer 绘制战场，UGUI 创建界面；TextMeshPro 优先显示文字，字体不可用时回退到 legacy Text。
- **路径与推进**：[MapSystem.cs](Assets/Scripts/Systems/MapSystem.cs) 将道路格构成四邻接图，从基地 BFS 生成距离场；[WaveSpawner.cs](Assets/Scripts/Systems/WaveSpawner.cs) 通过协程安排刷怪与清场推进。
- **空间查询**：[SpatialGrid.cs](Assets/Scripts/Systems/SpatialGrid.cs) 按网格分桶，筛选范围内候选；[MinHeap.cs](Assets/Scripts/Util/MinHeap.cs) 为最低血量比例、最短剩余距离维护索敌堆，索引每帧重建。
- **对象池与命中**：[ObjectPool.cs](Assets/Scripts/Util/ObjectPool.cs) 复用敌人、子弹及部分特效；子弹命中和 AOE 使用代码距离判断。
- **界面与资源**：[BattleUiRoot.cs](Assets/Scripts/UI/BattleUiRoot.cs) 装配战斗 HUD，[FrontEndUi.cs](Assets/Scripts/UI/FrontEndUi.cs) 管理前端页面；[UiKit.cs](Assets/Scripts/UI/UiKit.cs) 提供面板、按钮、文字与切角图元，[DndlTokens.cs](Assets/Scripts/UI/DndlTokens.cs) 固定 DNDL 3.0.0-rc.1 `tokens.css` 的 terminal token，`BattleUiTheme` / `TdTheme` 只做映射；[SpriteFactory.cs](Assets/Scripts/Util/SpriteFactory.cs) 生成基础图元，[BattleMusic.cs](Assets/Scripts/Effects/BattleMusic.cs) 加载本地音乐并处理切曲淡入淡出。

## 字体与音乐

中文字体为随工程提供的 **Noto Sans CJK SC**，位于 `Assets/Resources/Fonts/NotoSansCJKsc-Regular.otf`，采用 **SIL Open Font License 1.1**；来源与许可见 [字体说明](Assets/Resources/Fonts/README.txt) 和 [LICENSE.txt](Assets/Resources/Fonts/LICENSE.txt)。

五关背景音乐采用东方 Project 原声曲目，音频位于 `Assets/Resources/Audio/stage1.mp3` 至 `stage5.mp3`，运行时本地加载。曲目的 archive.org 下载地址、文件名、字节数和 SHA-256 见 [music-sources.json](Assets/Resources/Audio/music-sources.json)；当前五个文件与记录逐项核对一致。曲目版权归原作者，本仓库不转授音频权利，再分发或商用前需向权利人确认授权。

除字体采用 OFL 1.1、音频附来源记录外，仓库根目录没有 `LICENSE` 文件；代码未在 README 中重新授权。素材清单与限制见 [ATTRIBUTION.md](ATTRIBUTION.md)。

## 验证范围

当前验证到代码级编译，没有执行 Unity Play Mode、Windows 构建或发布包启动。

- 已执行：`git diff --check`；逐行核对 UI 改动；核对字体文件与五首音乐的字节数、SHA-256。
- 已执行：`powershell -NoProfile -ExecutionPolicy Bypass -File tools/Compile-Check.ps1`。脚本使用 Unity 6000.5.9f1 自带的 Mono `csc`、netstandard 2.1 兼容引用与编辑器模板中的 UGUI/TMP 程序集，编译 `Assets/Scripts` 下全部 50 个 C# 文件；退出码 0，生成 180,736 字节程序集。脚本屏蔽既有的 CS0618 过时警告（`FindFirstObjectByType`），其他错误与警告为 0。这不是 Unity 构建。
- 已执行：`powershell -NoProfile -ExecutionPolicy Bypass -File tools/Check-DndlTokens.ps1`。脚本读取上游 `dreamnight-design/tokens.css` 与 `tokens.json`（只取版本戳），逐项重算：paper / terminal 各 20 个颜色角色、terminal accent-1..8、14 个 system 角色映射、5 项 content 顺序，以及 type / space / geometry / control / layout / motion 常量与 `shadow-1` 的 elevation（rem、px、ms 换算后比对），并断言 C# `Version` 等于 `tokens.json` 的 `$meta.version`；退出码 0，输出 `TOKEN CHECK PASS: 20 paper colours, 20 terminal colours, 14 system roles, 5 content entries, 7 type steps, 9 space steps, 8 geometry steps, 9 control steps, 7 layout steps, 6 motion steps, 2 elevation entries match tokens.css`。上游路径不是本机默认布局时用 `-TokensPath` 指定。
- 已执行：向上述检查注入两处漂移（`Type.Body` 14→15、`System.Focus` 改指 `Info`）后重跑，脚本逐条报 `TOKEN CHECK FAIL` 并返回 1，确认不是空跑放行。
- 已修复：首次运行上述编译发现 `BattleUiRoot.cs` 三处引用不存在的 `BattleUiTheme.Motion.Normal`（`Motion` 只定义 `Fast/Base/Slow`），改为 `Motion.Base` 后编译通过。
- 已执行：用 Edge 无头模式将 `docs/architecture.svg` 渲染为 1200×900 PNG 并检查版式；该图是源码结构图，不是运行截图。
- 未执行：Unity Play Mode、Windows 构建、发布包启动、性能与兼容性测试、界面截图。本机启动 Unity 批处理构建时报告 `No valid Unity Editor license found`，`Builds/Logs/windows-submission-build.log` 记录返回码 198；没有生成 `Builds/Windows/`，也没有 `.reports/` 截图。
- 未验证：对象表与架构图不能替代实际交互、键盘、窄屏、暂停与结算状态的运行验收。

暂停/结算冻结和阶段计时的运行时行为仍需在有有效 Unity 许可证的机器上复验。

## 文档语言

当前只维护中文 README。英文、繁体中文和日文版本尚未经过真实翻译与技术核对，本次任务也未授权新增语种，因此不生成机翻占位版本；新增语种时应以本文件为技术事实源逐项对齐。代码、命令与验证记录优先于文档描述。
