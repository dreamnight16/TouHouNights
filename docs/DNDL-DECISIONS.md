# DNDL 3.0 迁移记录

基线：dreamnight-design `dndl-3.0.0-rc.1`（commit 2af9962），固定层 `tokens.css`。
Unity 不能加载 CSS，因此 `Assets/Scripts/UI/DndlTokens.cs` 把 3.0 的 terminal token 固定为 C# 常量，
由 `tools/Check-DndlTokens.ps1` 直接解析 `tokens.css` 逐项重算（版本戳取 `tokens.json` 的 `$meta.version`）。
`BattleUiTheme` / `TdTheme` 只做语义映射，不新增颜色、字阶或控件高度。

## token 层已对齐

- 20 个 paper 颜色角色与 20 个 terminal 颜色角色，terminal 另有 accent-1..8。
- 14 个 system 语义角色（bg / surface / surface-2 / ink / muted / line / line-strong / primary / on-primary / secondary / success / warning / danger / focus）映射到 terminal。
- 5 项 content 取 terminal accent-1..5。
- type 7 步、space 9 步、geometry 8 步、control 9 步、layout 7 步、motion 6 步与 terminal `shadow-1` 的 elevation 均按 `tokens.css` 重算。
- 版本断言为 `3.0.0-rc.1`；density 不启用（3.0 comfortable 的 44/52 违反 CTRL-01 的 28/32/40/48）。

## 偏移与未完成项

| 条款 | 偏移 | 原因 | 影响 |
| --- | --- | --- | --- |
| TYPE-01 / TYPE-02 | 四字体角色尚未接入，运行时仍为 Noto Sans CJK SC 单一字族 | 本次只改 token 常量与检查脚本；UGUI/TMP 字体资产与排版属于视觉层，Play Mode 不可验证 | 宋体标题、窄体数字、等宽技术信息的视觉角色未建立；token 层没有字体 API |
| CTRL-01 / GEO-05 | 控件高 28/32/40/48 已作为 `Control` 常量存在，但既有 UGUI 布局常量（TopBarH 64、CardH 86 等）未重建 | 重排布局超出 token 对齐范围，且无许可证无法做 Play Mode 视觉验收 | 现有界面仍沿用 2.0 时期的像素布局，不能声称已按 3.0 控件高完成组件迁移 |
| MAT-03 / PRI-05 | elevation 只固定 `shadow-1` 的 1px 偏移与颜色，shadow-2/3 的模糊半径无法表达 | UGUI 没有 CSS 模糊；3.0 `shadow-1` 为 `0 1px 0 rgba(0,0,0,.5)`，可降级为偏移+纯色 | 浮层阴影语义只剩单层 1px 效果，深阴影不可用 |
| 动效曲线 | 只固定 dur-1..5 与 stagger 秒数，`cubic-bezier` 不参与 | UGUI 补间不使用 CSS 缓动曲线 | 动效时长对齐，曲线仍是运行时默认插值 |
| LAYOUT | `Layout` 暴露 container 1440 / rail 56 / topbar 56 / gutter 24，但外壳仍是 TopBarH 64 / BottomBarH 112 | 外壳几何由 UGUI 代码常量控制，本次不改布局 | 外壳未按 3.0 几何重排 |
| 视觉验收 | 没有 Unity Play Mode、Windows 构建或界面截图 | 本机 `No valid Unity Editor license found`；只有 Mono csc 静态编译可用 | 颜色、字号、间距、焦点、溢出、对比度均未在运行时验证 |

## 验证

- `powershell -NoProfile -ExecutionPolicy Bypass -File tools/Check-DndlTokens.ps1`：exit 0，20/20 颜色、14 system、5 content、7 type、9 space、8 geometry、9 control、7 layout、6 motion、2 elevation 与 tokens.css 一致。
- 漂移注入（`Type.Body` 14→15、`System.Focus` 指向 `Info`）：脚本逐条 `TOKEN CHECK FAIL` 并 exit 1。
- `powershell -NoProfile -ExecutionPolicy Bypass -File tools/Compile-Check.ps1`：50 个 C# 文件编译通过，exit 0。
- 未执行：Unity Play Mode、Windows 构建、界面截图、运行时对比度与焦点验收。
