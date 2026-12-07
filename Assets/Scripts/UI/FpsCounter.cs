using UnityEngine;
using UnityEngine.UI;

namespace RadiationSim.UI
{
    /// <summary>
    /// Считает FPS и выводит его в Legacy Text.
    /// Обновляется раз в UpdateInterval секунд.
    /// </summary>
    public class FpsCounter : MonoBehaviour
    {
        public Text FpsLabel;

        [Tooltip("Как часто обновлять текст (в секундах)")]
        public float UpdateInterval = 0.5f;

        [Tooltip("Формат вывода. {0} — число FPS")]
        public string Format = "FPS: {0:0}";

        private float _timer;
        private int _frames;
        private float _fps;

        void Update()
        {
            _frames++;
            _timer += Time.unscaledDeltaTime;

            if (_timer < UpdateInterval) return;

            _fps = _frames / _timer;
            _frames = 0;
            _timer = 0f;

            if (FpsLabel != null)
                FpsLabel.text = string.Format(Format, _fps);
        }
    }
}