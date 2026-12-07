using UnityEngine;
using UnityEngine.UI;
using RadiationSim.Visualization;

namespace RadiationSim.UI
{
    /// <summary>
    /// Управление скоростью симуляции кнопками + и -.
    /// Шаг 0.2, диапазон 0.2..4.0. Обновляет Text в формате "1.0x".
    /// </summary>
    public class SpeedControl : MonoBehaviour
    {
        public SimulationRunner Runner;

        [Header("UI")]
        public Button PlusButton;
        public Button MinusButton;
        public Text SpeedLabel;

        [Header("Параметры")]
        public float Step = 0.2f;
        public float Min = 0.2f;
        public float Max = 4f;

        void Start()
        {
            if (PlusButton != null)  PlusButton.onClick.AddListener(Increase);
            if (MinusButton != null) MinusButton.onClick.AddListener(Decrease);

            UpdateLabel();
        }

        void OnDestroy()
        {
            if (PlusButton != null)  PlusButton.onClick.RemoveListener(Increase);
            if (MinusButton != null) MinusButton.onClick.RemoveListener(Decrease);
        }

        public void Increase()
        {
            SetSpeed(Runner.TimeScale + Step);
        }

        public void Decrease()
        {
            SetSpeed(Runner.TimeScale - Step);
        }

        private void SetSpeed(float value)
        {
            // округляем до шага, чтобы не было 1.0000001
            float rounded = Mathf.Round(value / Step) * Step;
            Runner.TimeScale = Mathf.Clamp(rounded, Min, Max);
            UpdateLabel();
        }

        private void UpdateLabel()
        {
            if (SpeedLabel != null)
                SpeedLabel.text = $"{Runner.TimeScale:0.0}x";
        }

        // на случай, если TimeScale меняют из другого места (DebugPanel)
        void Update()
        {
            UpdateLabel();
        }
    }
}