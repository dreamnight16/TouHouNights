using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace TowerDefense.UI
{
    /// <summary>
    /// Runtime Canvas, event system, text and base controls. The factory no longer
    /// owns an acrylic material or a blur texture: DNDL 3.0 surfaces are solid,
    /// with a 1.5 px border and a hard elevation shadow.
    /// </summary>
    public static class UiFactory
    {
        /// <summary>Prefer TextMeshPro; UiText falls back to legacy Text when the asset is unavailable.</summary>
        public static bool UseTextMeshPro = true;

        private static Font _font;
        private static TMP_FontAsset _tmpFont;

        public static Font Font
        {
            get
            {
                if (_font == null) _font = UiFont.Cjk;
                return _font;
            }
        }

        /// <summary>No serif asset is shipped; UiText keeps its current font when this is null.</summary>
        public static TMP_FontAsset SerifTmpFont => null;

        /// <summary>Dynamic TMP CJK asset; null falls back to legacy Text.</summary>
        public static TMP_FontAsset TmpFont
        {
            get
            {
                if (_tmpFont == null) _tmpFont = UiFont.TmpCjk;
                return _tmpFont;
            }
        }

        public static Canvas CreateCanvas()
        {
            var go = new GameObject("Canvas");
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = TdTheme.ReferenceResolution;
            scaler.matchWidthOrHeight = 0f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;

            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        public static Image CreateImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            return image;
        }

        /// <summary>
        /// Sharp rectangular panel with a single border. <paramref name="radius"/>
        /// is kept only for call-site compatibility; DNDL 3.0 does not round it.
        /// </summary>
        public static RoundedRectImage CreateVectorPanel(Transform parent, string name, float radius, Color bg, Color border, float borderWidth)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var panel = go.AddComponent<RoundedRectImage>();
            panel.cornerRadius = 0f;
            panel.color = bg;
            panel.borderWidth = borderWidth;
            panel.borderColor = border;

            if (borderWidth > 0f)
            {
                var shadow = go.AddComponent<Shadow>();
                shadow.effectColor = TdTheme.ShadowColor;
                shadow.effectDistance = TdTheme.ShadowDistance;
            }

            return panel;
        }

        /// <summary>
        /// TextMeshPro (SDF) preferred; legacy Text when TMP is unavailable. UiText
        /// exposes content/color/fontSize so callers do not branch on the backend.
        /// </summary>
        public static UiText CreateText(Transform parent, string name, string content, int fontSize, Color color,
            TextAnchor alignment = TextAnchor.MiddleCenter, bool shadow = false)
        {
            var text = (UseTextMeshPro && UiFont.TmpReady)
                ? UiText.CreateTmp(parent, name)
                : UiText.CreateLegacy(parent, name);
            text.content = content;
            text.fontSize = fontSize;
            text.color = color;
            text.SetAlignment(alignment);

            if (shadow)
            {
                text.AddLegacyShadow(new Vector2(1.5f, -1.5f), new Color(0f, 0f, 0f, 0.55f));
            }
            return text;
        }

        public static Button CreateButton(Transform parent, string name, string label, Color bgColor, int fontSize, Action onClick)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<RoundedRectImage>();
            image.color = bgColor;
            image.cornerRadius = 0f;
            image.borderWidth = BattleUiTheme.Border;
            image.borderColor = BattleUiTheme.EdgeStrong;

            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = TdTheme.ShadowColor;
            shadow.effectDistance = TdTheme.ShadowDistance;

            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.colors = new ColorBlock
            {
                normalColor = bgColor,
                highlightedColor = BattleUiTheme.Lift(bgColor, .18f),
                pressedColor = BattleUiTheme.Deepen(bgColor, .22f),
                selectedColor = bgColor,
                disabledColor = BattleUiTheme.WithAlpha(BattleUiTheme.Muted, .40f),
                colorMultiplier = 1f,
                fadeDuration = BattleUiTheme.Motion.Fast,
            };

            if (onClick != null) button.onClick.AddListener(() => onClick());

            if (!string.IsNullOrEmpty(label))
            {
                var labelRect = CreateText(go.transform, "Label", label, fontSize, BattleUiTheme.Bone, TextAnchor.MiddleCenter, true).rectTransform;
                Stretch(labelRect);
            }

            UiButtonFx.Attach(button);
            return button;
        }

        /// <summary>Vector progress bar: bordered background plus Progress-clipped fill.</summary>
        public static (Image background, RoundedRectImage fill) CreateProgressBar(Transform parent, string name, Color fillColor, Color bgColor)
        {
            var background = CreateVectorPanel(parent, name, 0f, bgColor, BattleUiTheme.Edge, BattleUiTheme.Border);

            var fill = CreateVectorPanel(background.transform, "Fill", 0f, fillColor, fillColor, 0f);
            fill.Progress = 0f;
            Stretch(fill.rectTransform);

            return (background, fill);
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static void SetRect(RectTransform rect, Vector2 anchor, Vector2 anchoredPosition, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }

        public static void SetStretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}