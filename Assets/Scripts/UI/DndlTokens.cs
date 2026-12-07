using UnityEngine;

namespace TowerDefense.UI
{
    /// <summary>
    /// DNDL 2.0.0 runtime tokens pinned from dreamnight-design tokens.json.
    /// Values are copied verbatim from the upstream reference and system maps;
    /// they are not a second design system. Update this file only by copying a
    /// new upstream token revision, never by hand-adjusting a value for taste.
    /// </summary>
    public static class DndlTokens
    {
        public const string Version = "2.0.0";
        public const string Theme = "system-dark";

        public static class Reference
        {
            public static readonly Color Cream = Hex("#F6EEDB");
            public static readonly Color Paper = Hex("#FFF8E7");
            public static readonly Color Ink = Hex("#12101F");
            public static readonly Color Night = Hex("#0B0918");
            public static readonly Color MoeSakura = Hex("#FFB8D2");
            public static readonly Color MoeLilac = Hex("#C8B7FF");
            public static readonly Color MoeSky = Hex("#9EE8FF");
            public static readonly Color MoeCream = Hex("#FFF3D8");
            public static readonly Color MoeInk = Hex("#1B1530");
            public static readonly Color Blue = Hex("#4238FF");
            public static readonly Color BlueDeep = Hex("#251CB6");
            public static readonly Color Coral = Hex("#FF5B7C");
            public static readonly Color CoralDeep = Hex("#BD2947");
            public static readonly Color Mint = Hex("#55E3B8");
            public static readonly Color MintDeep = Hex("#1B9D7B");
            public static readonly Color Acid = Hex("#E4FF4F");
            public static readonly Color AcidDeep = Hex("#99B41C");
            public static readonly Color Sakura = Hex("#FFB7D1");
            public static readonly Color Lilac = Hex("#C4B2FF");
            public static readonly Color Slate = Hex("#6F6A82");
        }

        public static class System
        {
            public static readonly Color Bg = Reference.Night;
            public static readonly Color Surface = Hex("#171327");
            public static readonly Color Surface2 = Hex("#211A37");
            public static readonly Color Ink = Reference.Cream;
            public static readonly Color Muted = Hex("#9690AA");

            // tokens.json stores the line roles as rgba(244,238,220,.17/.38);
            // the RGB is #F4EEDC and is deliberately not rounded to cream.
            public static readonly Color Line = Rgba(244, 238, 220, 0.17f);
            public static readonly Color LineStrong = Rgba(244, 238, 220, 0.38f);

            public static readonly Color Primary = Reference.Blue;
            public static readonly Color OnPrimary = Reference.Cream;
            public static readonly Color Secondary = Reference.Coral;
            public static readonly Color Success = Reference.Mint;
            public static readonly Color Warning = Reference.Acid;
            public static readonly Color Danger = Reference.Coral;
            public static readonly Color Focus = Reference.Acid;

            public static readonly Color[] Content =
            {
                Reference.Blue,
                Reference.Coral,
                Reference.Mint,
                Reference.Acid,
                Reference.Lilac
            };
        }

        public static class Type
        {
            // UGUI cannot evaluate CSS clamp(). These are fixed pixel picks from
            // type.scale, not the token's responsive expression:
            // display clamp(70px,12vw,172px) -> minimum 70
            // title   clamp(40px,6vw,86px)  -> minimum 40
            // section clamp(24px,3vw,38px)  -> maximum 38 / minimum 24
            public const int DisplayMin = 70;
            public const int TitleMin = 40;
            public const int SectionMax = 38;
            public const int SectionMin = 24;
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
            public static readonly Color Shadow = System.Ink;
            public static readonly Vector2 ShadowOffset = new Vector2(4f, -4f);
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

        private static Color Rgba(int r, int g, int b, float alpha) =>
            new Color(r / 255f, g / 255f, b / 255f, alpha);
    }
}
