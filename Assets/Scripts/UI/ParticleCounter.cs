using UnityEngine;
using UnityEngine.UI;
using RadiationSim.Visualization;

namespace RadiationSim.UI
{
    /// <summary>
    /// Выводит количество активных частиц в Legacy Text.
    /// Обновляется раз в UpdateInterval секунд (по умолчанию 0.1), чтобы не дёргать UI каждый кадр.
    /// </summary>
    public class ParticleCounter : MonoBehaviour
    {
        public SimulationRunner Runner;
        public Text CountLabel;

        [Tooltip("Как часто обновлять текст (в секундах). 0 = каждый кадр.")]
        public float UpdateInterval = 0.1f;

        private float _timer;
        private int _lastCount = -1;

        void Update()
        {
            if (Runner == null || Runner.Core == null || CountLabel == null) return;

            _timer += Time.unscaledDeltaTime;
            if (_timer < UpdateInterval) return;
            _timer = 0f;

            int count = Runner.Core.ActiveParticles;

            // не трогаем Text, если число не изменилось — меньше аллокаций
            if (count == _lastCount) return;
            _lastCount = count;

            CountLabel.text = count.ToString();
        }
    }
}