using UnityEngine;

namespace TowerDefense.UI
{
    /// <summary>
    /// Static emphasis border for a UiPanel. The layer copies the panel corners
    /// and fades a 1.5 px border in/out through CanvasRenderer alpha; there is no
    /// glow ring, no breathing loop and no mesh rebuild per frame.
    /// </summary>
    public sealed class UiHalo : MonoBehaviour
    {
        private const float RiseSpeed = 13f;
        private const float FallSpeed = 7f;

        private CanvasRenderer _renderer;
        private float _current;
        private float _target;
        private float _flash;

        /// <summary>Add the emphasis layer; the border uses the target colour.</summary>
        public static UiHalo Attach(UiPanel target, Color color)
        {
            var halo = UiKit.Surface(target.transform, "Halo", UiSurfaceKind.Veil);
            halo.Corners(target.CornerMode, target.CornerSize);
            halo.Flat(Color.clear).Border(color, BattleUiTheme.Border);

            UiKit.Stretch(halo.rectTransform);
            halo.raycastTarget = false;

            var component = halo.gameObject.AddComponent<UiHalo>();
            component._renderer = halo.canvasRenderer;
            component._renderer.SetAlpha(0f);
            halo.transform.SetSiblingIndex(0);
            return component;
        }

        /// <summary>Turn the border on or off; instant applies the target alpha directly.</summary>
        public UiHalo Set(bool on, bool instant = false)
        {
            _target = on ? 1f : 0f;
            if (instant)
            {
                _current = _target;
                if (_renderer != null) _renderer.SetAlpha(_current);
            }
            return this;
        }

        /// <summary>One short flash for a value change or a ready state.</summary>
        public void Flash(float amount = .85f)
        {
            _flash = Mathf.Max(_flash, Mathf.Clamp01(amount));
        }

        private void Update()
        {
            if (_renderer == null) return;

            float speed = _target > _current ? RiseSpeed : FallSpeed;
            _current = Mathf.Lerp(_current, _target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));

            float value = _current;
            if (_flash > 0f)
            {
                _flash = Mathf.Max(0f, _flash - Time.unscaledDeltaTime * 2.6f);
                value = Mathf.Min(1f, value + _flash * _flash);
            }

            _renderer.SetAlpha(Mathf.Clamp01(value));
        }

        private void OnDisable()
        {
            _current = _target = 0f;
            _flash = 0f;
            if (_renderer != null) _renderer.SetAlpha(0f);
        }
    }
}