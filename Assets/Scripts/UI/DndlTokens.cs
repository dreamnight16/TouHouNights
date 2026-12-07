using UnityEngine;

namespace TowerDefense.UI
{
    /// <summary>
    /// DNDL 2.0.0 runtime tokens pinned from dreamnight-design tokens.json.
    /// The game uses the system-dark mapping; values are duplicated here because
    /// Unity cannot consume the web CSS and the token source must stay untouched.
    /// </summary>
    public static class DndlTokens
    {
        public const string Version = "2.0.0";
        public const string Theme = "system-dark";

        public static class Reference
        {
            public static readonly Color Night = Hex("#08080F");
            public static readonly Color Paper = Hex("#FFF4E1");
            public static readonly Color Blue = Hex("#3B2BFF");
            public static readonly Color Coral = Hex("#FF5B7C");
            public static readonly Color Mint = Hex("#55E3B8");
            public static readonly Color Acid = Hex("#E4FF4F");
            public static readonly Color Lilac = Hex("#B79CFF");
            public static readonly Color BlueDeep = Hex("#2117C9");
        }

        public static class System
        {
            public static readonly Color Bg = Reference.Night;
            public static readonly Color Surface = Hex("#0F0D1C");
            public static readonly Color Surface2 = Hex("#1B1730");
            public static readonly Color Ink = Hex("#F6EEDB");
            public static readonly Color Muted = Hex("#9690AA");
            public static readonly Color Primary = Reference.Blue;
            public static readonly Color OnPrimary = Reference.Paper;
            public static readonly Color Secondary = Reference.Coral;
            public static readonly Color OnSecondary = Reference.Night;
            public static readonly Color Success = Reference.Mint;
            public static readonly Color OnSuccess = Reference.Night;
            public static readonly Color Warning = Reference.Acid;
            public static readonly Color OnWarning = Reference.Night;
            public static readonly Color Danger = Hex("#D83C57");
            public static readonly Color OnDanger = Reference.Paper;
            public static readonly Color Line = WithAlpha(Ink, 0.17f);
            public static readonly Color LineStrong = WithAlpha(Ink, 0.38f);
        }

        public static class Type
        {
            public const int Display = 70;
            public const int Title = 40;
            public const int Section = 38;
            public const int SectionTight = 24;
            public const int Body = 14;
            public const int Label = 11;
            public const int Meta = 10;
        }

        public static class Space
        {
            public const int Unit = 4;
            public const int Xs = 4;
            public const int Sm = 8;
            public const int Md = 12;
            public const int Lg = 18;
            public const int Xl = 26;
            public const int Xxl = 38;
            public const int Xxxl = 56;
            public const int Huge = 84;
            public const int Control = 40;
            public const int Row = 52;
        }

        public static class Shape
        {
            public const float Sharp = 0f;
            public const float Block = 4f;
            public const float Chip = 10f;
            public const float Plate = 18f;
            public const float Band = 28f;
            public const float Cut = 28f;
            public const float Edge = 1.5f;
        }

        public static class Motion
        {
            public const float EffectsFast = 0.15f;
            public const float Effects = 0.20f;
            public const float EffectsSlow = 0.30f;
            public const float SpatialFast = 0.35f;
            public const float Spatial = 0.50f;
            public const float SpatialSlow = 0.65f;
        }

        public static class Elevation
        {
            public static readonly Color Shadow = WithAlpha(Reference.Night, 0.55f);
            public static readonly Vector2 ShadowOffset = new Vector2(6f, -6f);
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
            color.a = alpha;
            return color;
        }
    }
}