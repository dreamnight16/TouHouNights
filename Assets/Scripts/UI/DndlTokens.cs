using UnityEngine;

namespace TowerDefense.UI
{
    /// <summary>
    /// DNDL 3.0.0-rc.1 runtime tokens pinned from dreamnight-design tokens.css.
    /// The game runs in the terminal theme; values are copied from the fixed
    /// layer and verified against tokens.css by tools/Check-DndlTokens.ps1.
    /// Never hand-adjust a value here for taste: update the upstream revision
    /// and re-pin both the CSS and this file together.
    /// </summary>
    public static class DndlTokens
    {
        public const string Version = "3.0.0-rc.1";
        public const string Theme = "terminal";

        /// <summary>Twenty colour roles per theme, named after tokens.css.</summary>
        public static class Palette
        {
            public static class Paper
            {
                public static readonly Color Canvas = Hex("#ecece6");
                public static readonly Color Surface = Hex("#f5f5ef");
                public static readonly Color SurfaceRaised = Hex("#fbfbf6");
                public static readonly Color SurfaceSunken = Hex("#e1e1d9");
                public static readonly Color Ink = Hex("#12140f");
                public static readonly Color Ink2 = Hex("#44473f");
                public static readonly Color Ink3 = Hex("#5f6259");
                public static readonly Color Line = Hex("#c2c4bc");
                public static readonly Color LineStrong = Hex("#8a8d84");
                public static readonly Color LineSoft = Hex("#d6d8d0");
                public static readonly Color Signal = Hex("#0e7c80");
                public static readonly Color SignalInk = Hex("#075457");
                public static readonly Color Brand = Hex("#2d7a75");
                public static readonly Color Success = Hex("#2e6f4a");
                public static readonly Color Warning = Hex("#8a5e0e");
                public static readonly Color Danger = Hex("#a32f3c");
                public static readonly Color Info = Hex("#0a6266");
                public static readonly Color Focus = Hex("#0a6266");
                public static readonly Color OnInk = Hex("#fbfbf6");
                public static readonly Color OnSignal = Hex("#fbfbf6");
            }

            /// <summary>Terminal is the theme the runtime consumes.</summary>
            public static class Terminal
            {
                public static readonly Color Canvas = Hex("#0b0d0e");
                public static readonly Color Surface = Hex("#111416");
                public static readonly Color SurfaceRaised = Hex("#171b1e");
                public static readonly Color SurfaceSunken = Hex("#070809");
                public static readonly Color Ink = Hex("#edefe9");
                public static readonly Color Ink2 = Hex("#b4bab3");
                public static readonly Color Ink3 = Hex("#858c85");
                public static readonly Color Line = Hex("#2d3438");
                public static readonly Color LineStrong = Hex("#4a5358");
                public static readonly Color LineSoft = Hex("#1e2427");
                public static readonly Color Signal = Hex("#35d5d9");
                public static readonly Color SignalInk = Hex("#8ff6f7");
                public static readonly Color Brand = Hex("#4fb3ac");
                public static readonly Color Success = Hex("#5bcb8b");
                public static readonly Color Warning = Hex("#e0b35c");
                public static readonly Color Danger = Hex("#f07a85");
                public static readonly Color Info = Hex("#5bd6da");
                public static readonly Color Focus = Hex("#6ff0f2");
                public static readonly Color OnInk = Hex("#0b0d0e");
                public static readonly Color OnSignal = Hex("#071314");

                // accent-1..8; 1..5 feed Content, 4 is the V-grade marker.
                public static readonly Color Accent1 = Hex("#4fb3ac");
                public static readonly Color Accent2 = Hex("#6fb2d1");
                public static readonly Color Accent3 = Hex("#72c295");
                public static readonly Color Accent4 = Hex("#ab93d6");
                public static readonly Color Accent5 = Hex("#d4ac65");
                public static readonly Color Accent6 = Hex("#d78e74");
                public static readonly Color Accent7 = Hex("#8fa9b7");
                public static readonly Color Accent8 = Hex("#d98da0");
            }
        }

        /// <summary>
        /// Fourteen semantic roles mapped onto the terminal palette. DNDL 3.0
        /// has no separate secondary role; danger carries the old coral accent.
        /// </summary>
        public static class System
        {
            public static readonly Color Bg = Palette.Terminal.Canvas;
            public static readonly Color Surface = Palette.Terminal.Surface;
            public static readonly Color Surface2 = Palette.Terminal.SurfaceRaised;
            public static readonly Color Ink = Palette.Terminal.Ink;
            public static readonly Color Muted = Palette.Terminal.Ink3;
            public static readonly Color Line = Palette.Terminal.Line;
            public static readonly Color LineStrong = Palette.Terminal.LineStrong;
            public static readonly Color Primary = Palette.Terminal.Signal;
            public static readonly Color OnPrimary = Palette.Terminal.OnSignal;
            public static readonly Color Secondary = Palette.Terminal.Danger;
            public static readonly Color Success = Palette.Terminal.Success;
            public static readonly Color Warning = Palette.Terminal.Warning;
            public static readonly Color Danger = Palette.Terminal.Danger;
            public static readonly Color Focus = Palette.Terminal.Focus;
        }

        /// <summary>Five content markers, accent-1..5 of the terminal theme.</summary>
        public static class Content
        {
            public static readonly Color[] Entries =
            {
                Palette.Terminal.Accent1,
                Palette.Terminal.Accent2,
                Palette.Terminal.Accent3,
                Palette.Terminal.Accent4,
                Palette.Terminal.Accent5
            };
        }

        /// <summary>
        /// Fixed pixel picks from the 3.0 type scale. UGUI cannot evaluate the
        /// reported responsive expressions, so each role takes the nearest
        /// fixed step: display 64 (fs-5xl), title 46 (fs-4xl), section 34
        /// (fs-3xl), heading 26 (fs-2xl), body 14 (fs-base), label 11 (fs-xs),
        /// meta 10 (fs-2xs).
        /// </summary>
        public static class Type
        {
            public const int Display = 64;
            public const int Title = 46;
            public const int Section = 34;
            public const int Heading = 26;
            public const int Body = 14;
            public const int Label = 11;
            public const int Meta = 10;
        }

        /// <summary>Space steps in pixels; only 4-multiples, as the fixed layer requires.</summary>
        public static class Space
        {
            public const int Unit = 4;
            public const int Xs = 4;
            public const int Sm = 8;
            public const int Md = 12;
            public const int Lg = 16;
            public const int Xl = 24;
            public const int Xxl = 32;
            public const int Xxxl = 48;
            public const int Huge = 64;
        }

        /// <summary>
        /// Geometry in pixels. Sharp is the only radius; cut steps name the
        /// chamfer size drawn by UiCorner, not a rounded corner.
        /// </summary>
        public static class Shape
        {
            public const float Sharp = 0f;
            public const float Edge = 1f;
            public const float EdgeStrong = 2f;
            public const float EdgeSignal = 4f;
            public const float CutSm = 6f;
            public const float CutMd = 10f;
            public const float CutLg = 16f;
            public const float CutXl = 24f;
        }

        /// <summary>Control heights and icons; UGUI uses these as layout heights.</summary>
        public static class Control
        {
            public const int Xs = 28;
            public const int Sm = 32;
            public const int Md = 40;
            public const int Lg = 48;
            public const int Pad = 16;
            public const int IconSm = 16;
            public const int IconMd = 20;
            public const int IconLg = 24;
            public const int TargetMin = 44;
        }

        /// <summary>Shell geometry for the 1440px reference frame.</summary>
        public static class Layout
        {
            public const int Container = 1440;
            public const int Rail = 56;
            public const int Topbar = 56;
            public const int Gutter = 24;
            public const int GutterLg = 40;
            public const int GridGap = 24;
            public const int GridGapLg = 32;
        }

        /// <summary>State-only motion durations in seconds.</summary>
        public static class Motion
        {
            public const float Dur1 = 0.09f;
            public const float Dur2 = 0.14f;
            public const float Dur3 = 0.2f;
            public const float Dur4 = 0.28f;
            public const float Dur5 = 0.42f;
            public const float Stagger = 0.036f;
        }

        /// <summary>
        /// Terminal shadow-1 is "0 1px 0 rgba(0,0,0,0.5)". UGUI has no blur, so
        /// only its 1px offset and colour are representable; CSS y-down becomes
        /// Unity y-up, hence the negative y.
        /// </summary>
        public static class Elevation
        {
            public static readonly Color Shadow = new Color(0f, 0f, 0f, 0.5f);
            public static readonly Vector2 ShadowOffset = new Vector2(0f, -1f);
        }

        public static Color Hex(string value)
        {
            if (string.IsNullOrEmpty(value)) return Color.magenta;
            string hex = value.TrimStart('#');
            if (hex.Length != 6) return Color.magenta;
            return new Color(
                global::System.Convert.ToInt32(hex.Substring(0, 2), 16) / 255f,
                global::System.Convert.ToInt32(hex.Substring(2, 2), 16) / 255f,
                global::System.Convert.ToInt32(hex.Substring(4, 2), 16) / 255f,
                1f);
        }

        public static Color Lift(Color color, float amount) => Color.Lerp(color, System.Ink, Mathf.Clamp01(amount));

        public static Color WithAlpha(Color color, float alpha)
        {
            color.a = Mathf.Clamp01(alpha);
            return color;
        }
    }
}
