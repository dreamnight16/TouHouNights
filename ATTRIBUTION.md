# 素材与第三方来源

本文件记录随仓库分发的第三方素材的来源与许可边界。未列出的内容不表示已获授权。

## 字体

- 文件：`Assets/Resources/Fonts/NotoSansCJKsc-Regular.otf`
- 大小：16,437,364 字节
- 来源：<https://github.com/notofonts/noto-cjk/tree/main/Sans/OTF/SimplifiedChinese>
- 许可：SIL Open Font License 1.1；许可证文本见 `Assets/Resources/Fonts/LICENSE.txt`。

## 音频

五关背景音乐位于 `Assets/Resources/Audio/stage1.mp3` 至 `stage5.mp3`。下载地址、文件名、字节数和 SHA-256 由 [music-sources.json](Assets/Resources/Audio/music-sources.json) 记录，当前文件已逐项核对：

| 关卡 | 曲目 | 字节 | SHA-256 |
| --- | --- | ---: | --- |
| 1 | A God That Misses People ~ Romantic Fall | 6,894,423 | `da24288681715b779aa309c8f40a232f705f89446824ec571e09533845a3511a` |
| 2 | The Gensokyo the Gods Loved | 9,285,452 | `e6e2d1517ad3d06defb7c6d3f96cc831c7c79718a63435bab30b17a76df4c648` |
| 3 | Shanghai Scarlet Teahouse ~ Chinese Tea | 6,196,043 | `d53cefde89a23cdb42108c081f9f72a2183e003e5f0fa5810ee932ce059b2b75` |
| 4 | The Maid and the Pocket Watch of Blood | 7,911,882 | `d3d06681e5efb8543dd97b05ed79d9f5754c4f3c4dac456548ff412b83089a85` |
| 5 | The Venerable Ancient Battlefield ~ Suwa Foughten Field | 7,450,398 | `de622655c942f7130580985d8001ddb72d7d532f182ae5567565be55119bd5d7` |

曲目为东方 Project 原声，版权归原作者。仓库没有附音频许可证，也不转授音频权利；再分发或商用前需向权利人确认。

## 代码许可

仓库根目录没有 `LICENSE` 文件。README 和本文件不授予代码再分发许可；如需使用代码，请另行取得授权。

## Unity 包

`Packages/manifest.json` 引用 `com.unity.ugui` 等 Unity 包。这些包由 Unity 提供并适用其自身条款，本仓库不复制或重新授权这些包。
