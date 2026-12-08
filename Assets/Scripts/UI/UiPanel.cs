using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefense.UI
{
    /// <summary>面板四角的几何处理。</summary>
    public enum UiCorner
    {
        /// <summary>直角。</summary>
        Sharp = 0,

        /// <summary>四角一致斜切。</summary>
        Chamfer = 1,

        /// <summary>右下与左上斜切，另外两角保持直角。</summary>
        Diagonal = 2,
    }

    /// <summary>
    /// Flat fill plus a single border ring drawn in one Graphic mesh. DNDL 3.0
    /// forbids gradients, glass and glow rims here: the mesh only understands a
    /// solid body, a 1.5 px border and sharp or cut corners. Corner geometry is
    /// rebuilt with the same inset for the border so the outline stays parallel.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class UiPanel : MaskableGraphic
    {
        [SerializeField] private UiCorner _corner = UiCorner.Sharp;
        [SerializeField] private float _cornerSize;
        [SerializeField] private Color _bodyColor = BattleUiTheme.Char;
        [SerializeField] private Color _borderColor = BattleUiTheme.Edge;
        [SerializeField] private float _borderWidth = BattleUiTheme.Border;

        private static readonly List<Vector2> RingOuter = new List<Vector2>(16);
        private static readonly List<Vector2> RingInner = new List<Vector2>(16);
        private static readonly List<Vector2> BodyPoints = new List<Vector2>(16);

        public UiCorner CornerMode => _corner;
        public float CornerSize => _cornerSize;

        /// <summary>Set the corner treatment. The size is the cut length, not a radius.</summary>
        public UiPanel Corners(UiCorner corner, float size)
        {
            _corner = corner;
            _cornerSize = Mathf.Max(0f, size);
            SetVerticesDirty();
            return this;
        }

        /// <summary>Set the solid body colour.</summary>
        public UiPanel Flat(Color color)
        {
            _bodyColor = color;
            SetVerticesDirty();
            return this;
        }

        /// <summary>Set the border colour and width. Width 0 removes the ring.</summary>
        public UiPanel Border(Color color, float width)
        {
            _borderColor = color;
            _borderWidth = Mathf.Max(0f, width);
            SetVerticesDirty();
            return this;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var rect = GetPixelAdjustedRect();
            if (rect.width < 1f || rect.height < 1f) return;

            float limit = Mathf.Min(rect.width, rect.height) * .5f;
            float corner = Mathf.Clamp(_cornerSize, 0f, limit);
            float border = Mathf.Clamp(_borderWidth, 0f, Mathf.Max(0f, limit - corner));

            if (border > .01f && _borderColor.a > 0f)
            {
                Outline(rect, 0f, corner, _corner, RingOuter);
                Outline(rect, border, corner, _corner, RingInner);
                Ring(vh, RingOuter, _borderColor, RingInner, _borderColor);
            }

            Outline(rect, border, corner, _corner, BodyPoints);
            Fan(vh, BodyPoints, _bodyColor);
        }

        /// <summary>
        /// Closed counter-clockwise outline around the rect. Corners are either
        /// square or cut by one diagonal segment; no arc sampling is needed.
        /// </summary>
        private static void Outline(Rect r, float inset, float corner, UiCorner mode, List<Vector2> points)
        {
            points.Clear();

            float hw = Mathf.Max(.01f, r.width * .5f - inset);
            float hh = Mathf.Max(.01f, r.height * .5f - inset);
            float c = Mathf.Clamp(corner, 0f, Mathf.Min(hw, hh));
            Vector2 center = r.center;

            bool cutBL = mode == UiCorner.Chamfer;
            bool cutBR = mode != UiCorner.Sharp;
            bool cutTR = mode == UiCorner.Chamfer;
            bool cutTL = mode != UiCorner.Sharp;

            // BL -> BR -> TR -> TL, counter-clockwise.
            if (cutBL) points.Add(center + new Vector2(-hw + c, -hh));
            else points.Add(center + new Vector2(-hw, -hh));

            if (cutBR)
            {
                points.Add(center + new Vector2(hw - c, -hh));
                points.Add(center + new Vector2(hw, -hh + c));
            }
            else points.Add(center + new Vector2(hw, -hh));

            if (cutTR)
            {
                points.Add(center + new Vector2(hw, hh - c));
                points.Add(center + new Vector2(hw - c, hh));
            }
            else points.Add(center + new Vector2(hw, hh));

            if (cutTL)
            {
                points.Add(center + new Vector2(-hw + c, hh));
                points.Add(center + new Vector2(-hw, hh - c));
            }
            else points.Add(center + new Vector2(-hw, hh));

            if (cutBL) points.Add(center + new Vector2(-hw, -hh + c));
        }

        /// <summary>Fill the convex outline with a flat colour fan.</summary>
        private static void Fan(VertexHelper vh, List<Vector2> points, Color color)
        {
            int n = points.Count;
            if (n < 3) return;

            var centroid = Vector2.zero;
            for (int i = 0; i < n; i++) centroid += points[i];
            centroid /= n;

            int b = vh.currentVertCount;
            vh.AddVert(centroid, color, Vector2.zero);
            for (int i = 0; i < n; i++) vh.AddVert(points[i], color, Vector2.zero);
            for (int i = 0; i < n; i++)
            {
                vh.AddTriangle(b, b + 1 + i, b + 1 + (i + 1) % n);
            }
        }

        /// <summary>Connect two equal-length outlines into a flat border ring.</summary>
        private static void Ring(VertexHelper vh, List<Vector2> outer, Color outerColor,
            List<Vector2> inner, Color innerColor)
        {
            int n = outer.Count;
            if (n < 3 || inner.Count != n) return;

            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                int b = vh.currentVertCount;
                vh.AddVert(outer[i], outerColor, Vector2.zero);
                vh.AddVert(inner[i], innerColor, Vector2.zero);
                vh.AddVert(inner[j], innerColor, Vector2.zero);
                vh.AddVert(outer[j], outerColor, Vector2.zero);
                vh.AddTriangle(b, b + 1, b + 2);
                vh.AddTriangle(b, b + 2, b + 3);
            }
        }
    }
}