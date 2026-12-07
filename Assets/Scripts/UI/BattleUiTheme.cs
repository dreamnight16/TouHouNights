using UnityEngine;

namespace TowerDefense.UI
{
    /// <summary>
    /// Compatibility palette for the runtime UI. Every visible colour, type size,
    /// gap, edge and motion duration comes from DndlTokens; old gradients, glass,
    /// glow and rounded-corner values are intentionally gone.
    /// </summary>
    public static class BattleUiTheme
    {
        public static readonly Color Ink = DndlTokens.System.Bg;
        public static readonly Color Char = DndlTokens.System.Surface;
        public static readonly Color Slate = DndlTokens.System.Surface2;
        public static readonly Color Stone = DndlTokens.System.Surface2;
        public static readonly Color Scarlet = DndlTokens.System.Secondary;
        public static readonly Color Cyan = DndlTokens.System.Success;
        public static readonly Color Gold = DndlTokens.System.Warning;
        public static readonly Color Bone = DndlTokens.System.Ink;
        public static readonly Color Ash = DndlTokens.System.Muted;

        public static readonly Color Grid = DndlTokens.System.Line;
        public static readonly Color Edge = DndlTokens.System.Line;
        public static readonly Color EdgeStrong = DndlTokens.System.LineStrong;
        public static readonly Color Shadow = DndlTokens.Elevation.Shadow;
        public static readonly Color Disabled = WithAlpha(Ash, .45f);
        public static readonly Color Veil = WithAlpha(Ink, .92f);

        public static readonly Color SurfaceDeep = Char;
        public static readonly Color Surface = Slate;
        public static readonly Color Paper = Bone;
        public static readonly Color Text = Bone;
        public static readonly Color Muted = Ash;
        public static readonly Color Action = DndlTokens.System.Primary;
        public static readonly Color Ready = Scarlet;
        public static readonly Color Danger = DndlTokens.System.Danger;

        public const int Safe = DndlTokens.Space.Xxl;
        public const float Hairline = 1f;
        public const float Border = DndlTokens.Shape.Edge;

        public static class Type
        {
            public const int Display = DndlTokens.Type.Display;
            public const int Hero = 56;
            public const int Big = DndlTokens.Type.Title;
            public const int Title = DndlTokens.Type.SectionTight;
            public const int Heading = DndlTokens.Type.SectionTight;
            public const int Body = DndlTokens.Type.Body;
            public const int Small = DndlTokens.Type.Label;
            public const int Micro = DndlTokens.Type.Meta;
        }

        public static class Gap
        {
            public const int Xs = DndlTokens.Space.Xs;
            public const int Sm = DndlTokens.Space.Sm;
            public const int Md = DndlTokens.Space.Md;
            public const int Lg = DndlTokens.Space.Lg;
            public const int Xl = DndlTokens.Space.Xl;
            public const int Xxl = DndlTokens.Space.Xxl;
        }

        public static class Motion
        {
            public const float Fast = DndlTokens.Motion.EffectsFast;
            public const float Base = DndlTokens.Motion.Effects;
            public const float Slow = DndlTokens.Motion.EffectsSlow;
        }

        public static Color WithAlpha(Color color, float alpha)
        {
            color.a = Mathf.Clamp01(alpha);
            return color;
        }

        public static Color Alpha(Color color, float alpha) => WithAlpha(color, alpha);

        /// <summary>Pull a colour toward the night field; used for alert backdrops.</summary>
        public static Color Deepen(Color color, float amount) =>
            Color.Lerp(color, Ink, Mathf.Clamp01(amount));

        /// <summary>Pull a colour toward the ink field; used for hover borders.</summary>
        public static Color Lift(Color color, float amount) =>
            Color.Lerp(color, Bone, Mathf.Clamp01(amount));

        public static Color Hex(string value) => DndlTokens.Hex(value);
    }
}