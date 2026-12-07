using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    [RequireComponent(typeof(DosimeterBehaviour))]
    public class DosimeterColorizer : MonoBehaviour
    {
        public Gradient DoseGradient;

        private DosimeterBehaviour _beh;
        private Dosimeter _core;
        private Renderer _renderer;
        private MaterialPropertyBlock _block;

        private int _colorPropId;
        private bool _useBaseColor;
        private float _lastDose = -1f;

        void Start()
        {
            _beh = GetComponent<DosimeterBehaviour>();
            _renderer = GetComponentInChildren<Renderer>();
            _block = new MaterialPropertyBlock();

            if (_renderer == null)
            {
                Debug.LogError($"[DosimeterColorizer] На {name} нет Renderer'а", this);
                enabled = false;
                return;
            }

            var shader = _renderer.sharedMaterial.shader;
            _useBaseColor = shader.name.Contains("Universal Render Pipeline") ||
                            shader.name.Contains("URP");
            _colorPropId = Shader.PropertyToID(_useBaseColor ? "_BaseColor" : "_Color");

            if (DoseGradient == null || DoseGradient.colorKeys.Length == 0)
            {
                DoseGradient = new Gradient();
                DoseGradient.SetKeys(
                    new[]
                    {
                        new GradientColorKey(new Color(0.1f, 0.8f, 0.1f), 0f),
                        new GradientColorKey(new Color(1f, 0.9f, 0.1f), 0.5f),
                        new GradientColorKey(new Color(0.9f, 0.1f, 0.1f), 1f)
                    },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            }
        }

        void Update()
        {
            // ленивая инициализация — ждём, пока DosimeterBehaviour создаст Core
            if (_core == null)
            {
                if (_beh == null) _beh = GetComponent<DosimeterBehaviour>();
                if (_beh == null) return;

                _core = _beh.Core as Dosimeter;
                if (_core == null) return;   // ещё не создан — попробуем в следующем кадре
            }

            if (Mathf.Approximately(_core.AccumulatedDose, _lastDose)) return;

            ApplyColor();
        }

        private void ApplyColor()
        {
            _lastDose = _core.AccumulatedDose;

            float t = Mathf.Clamp01(_core.AccumulatedDose / 100f);
            Color c = DoseGradient.Evaluate(t);

            _block.SetColor(_colorPropId, c);
            _renderer.SetPropertyBlock(_block);
        }

        public void ResetVisual()
        {
            _lastDose = -1f;
        }
    }
}