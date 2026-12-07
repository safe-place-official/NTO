using UnityEngine;
using RadiationSim.Visualization;

namespace RadiationSim.UI
{
    /// <summary>
    /// Дебаг-панель. Ничего не знает о физике — только читает свойства через Runner.
    /// Если этот компонент удалить, симуляция продолжит работать.
    /// </summary>
    public class DebugPanel : MonoBehaviour
    {
        public SimulationRunner Runner;

        float _fpsTimer;
        int _fpsFrames;
        float _fps;

        void Update()
        {
            _fpsFrames++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.5f)
            {
                _fps = _fpsFrames / _fpsTimer;
                _fpsFrames = 0;
                _fpsTimer = 0f;
            }
        }

        void OnGUI()
        {
            if (Runner == null || Runner.Core == null) return;

            GUILayout.BeginArea(new Rect(10, 10, 260, 260), GUI.skin.box);

            GUILayout.Label($"FPS: {_fps:0.0}");
            GUILayout.Label($"CPU: {SystemInfo.processorCount} ядер");     // Unity не даёт прямой загрузки CPU
            GUILayout.Label($"GPU: {SystemInfo.graphicsDeviceName}");
            GUILayout.Label($"Частиц: {Runner.Core.ActiveParticles}");
            GUILayout.Label($"Объектов: {Runner.Core.ActiveObjects}");

            GUILayout.Space(8);
            Runner.Paused = GUILayout.Toggle(Runner.Paused, "Пауза");

            GUILayout.Label($"Скорость: {Runner.TimeScale:0.0}x");
            Runner.TimeScale = GUILayout.HorizontalSlider(Runner.TimeScale, 0.1f, 4f);

            if (GUILayout.Button("Сброс")) Runner.ResetSimulation();

            GUILayout.EndArea();
        }
    }
}