using UnityEngine;

namespace TowerDefense.UI
{
    /// <summary>
    /// Compatibility facade for world floating text and the handful of layout
    /// constants that predate DndlTokens. Visible colours, type sizes, gaps,
    /// edges and motion resolve to DndlTokens; this type must not grow a second
    /// palette. Radius is zero because DNDL 2.0 uses sharp or cut rectangles here.
    /// </summary>
    public static class TdTheme
    {
        public static readonly Vector2 ReferenceResolution = new Vector2(1280f, 720f);

        public const float TopBarH = 64f;
        public const float BottomBarH = 112f;
        public const float CardW = 118f;
        public const float CardH = 86f;
        public const float CardGap = 14f;
        public const float BottomAxisY = 64f;

        public static readonly Color Void = DndlTokens.System.Bg;
        public static readonly Color Panel = DndlTokens.System.Surface;
        public static readonly Color PanelEdge = DndlTokens.System.LineStrong;
        public static readonly Color Rail = DndlTokens.System.Line;
        public static readonly Color Divider = DndlTokens.System.Line;
        public static readonly Color Edge = DndlTokens.System.Line;
        public static readonly Color EdgeStrong = DndlTokens.System.LineStrong;

        public static readonly Color CardBg = DndlTokens.System.Surface;
        public static readonly Color CardSel = DndlTokens.System.Surface2;
        public static readonly Color CardOff = DndlTokens.System.Bg;
        public static readonly Color SlotEdge = DndlTokens.System.Line;
        public static readonly Color Chip = DndlTokens.System.Surface;
        public static readonly Color BtnBg = DndlTokens.System.Surface;
        public static readonly Color BtnActive = DndlTokens.System.Surface2;

        public static readonly Color Star = DndlTokens.System.Primary;
        public static readonly Color StarSoft = DndlTokens.WithAlpha(DndlTokens.System.Primary, .45f);
        public static readonly Color Spirit = DndlTokens.System.Warning;
        public static readonly Color Barrier = DndlTokens.System.Secondary;

        public static readonly Color Accent = DndlTokens.System.Primary;
        public static readonly Color AccentBright = DndlTokens.Lift(DndlTokens.System.Primary, .30f);
        public static readonly Color AccentDeep = DndlTokens.Reference.BlueDeep;
        public static readonly Color Surface0 = DndlTokens.System.Bg;
        public static readonly Color Surface1 = DndlTokens.System.Surface;
        public static readonly Color Surface2 = DndlTokens.System.Surface2;
        public static readonly Color Surface3 = DndlTokens.System.Surface2;
        public static readonly Color Hairline = DndlTokens.System.Line;
        public static readonly Color HairlineStrong = DndlTokens.System.LineStrong;

        public static readonly Color Ink = DndlTokens.System.Ink;
        public static readonly Color InkDim = DndlTokens.System.Muted;
        public static readonly Color InkFaint = DndlTokens.WithAlpha(DndlTokens.System.Muted, .70f);
        public static readonly Color OnStar = DndlTokens.System.OnPrimary;

        public static readonly Color DamageText = DndlTokens.System.Ink;
        public static readonly Color DamageSplash = DndlTokens.System.Secondary;
        public static readonly Color GoldText = DndlTokens.System.Warning;
        public static readonly Color LifeLossText = DndlTokens.System.Danger;

        public static readonly Color GradePhi = DndlTokens.System.Primary;
        public static readonly Color GradeV = DndlTokens.Reference.Lilac;
        public static readonly Color GradeS = DndlTokens.System.Success;
        public static readonly Color GradeA = DndlTokens.System.Ink;
        public static readonly Color GradeB = DndlTokens.System.Secondary;
        public static readonly Color GradeC = DndlTokens.System.Muted;

        public const int Tiny = DndlTokens.Type.Meta;
        public const int Small = DndlTokens.Type.Label;
        public const int Body = DndlTokens.Type.Body;
        public const int Big = DndlTokens.Type.SectionMin;
        public const int Huge = DndlTokens.Type.SectionMax;
        public const int GradeSize = DndlTokens.Type.DisplayMin;

        public static class Sem
        {
            public static readonly Color Info = DndlTokens.System.Ink;
            public static readonly Color Disabled = DndlTokens.WithAlpha(DndlTokens.System.Muted, .45f);
            public static readonly Color Action = DndlTokens.System.Primary;
            public static readonly Color Caution = DndlTokens.System.Warning;
            public static readonly Color Danger = DndlTokens.System.Danger;
            public static readonly Color Success = DndlTokens.System.Success;
            public static readonly Color Neutral = DndlTokens.System.Primary;
        }

        public static class Space
        {
            public const float Xs = DndlTokens.Space.Xs;
            public const float Sm = DndlTokens.Space.Sm;
            public const float Md = DndlTokens.Space.Md;
            public const float Lg = DndlTokens.Space.Lg;
            public const float Xl = DndlTokens.Space.Xl;
            public const float Xxl = DndlTokens.Space.Xxl;
        }

        public static class Motion
        {
            public const float Fast = DndlTokens.Motion.EffectsFast;
            public const float Base = DndlTokens.Motion.Effects;
            public const float Slow = DndlTokens.Motion.EffectsSlow;
            public const float Hold = DndlTokens.Motion.SpatialSlow;
        }

        public static class Radius
        {
            public const float None = 0f;
            public const float Sm = 0f;
            public const float Card = 0f;
            public const float Panel = 0f;
        }

        public const float GridUnit = DndlTokens.Space.Unit;

        public static readonly Color ShadowColor = DndlTokens.Elevation.Shadow;
        public static readonly Vector2 ShadowDistance = DndlTokens.Elevation.ShadowOffset;

        public const float SafeTop = TopBarH + Space.Sm;
        public const float SafeBottom = BottomBarH + Space.Sm;
    }
}