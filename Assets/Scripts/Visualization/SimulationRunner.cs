using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    /// <summary>
    /// Единственный MonoBehaviour, который держит SimulationCore.
    /// Вся сцена синхронизируется через него.
    /// </summary>
    public class SimulationRunner : MonoBehaviour
    {
        public SimulationCore Core { get; private set; }

        [Header("Управление")]
        public bool Paused;
        public float TimeScale = 1f;

        void Awake()
        {
            Core = new SimulationCore();
        }

        void Update()
        {
            Core.Paused = Paused;
            Core.TimeScale = TimeScale;
            Core.Tick(Time.deltaTime);
        }

        public void Register(PhysicsObject obj)      => Core.Objects.Add(obj);
        public void Unregister(PhysicsObject obj)    => Core.Objects.Remove(obj);
        public void RegisterEmitter(ParticleEmitter e)   => Core.Emitters.Add(e);
        public void RegisterRod(GraphiteRod r)
        {
            Core.Objects.Add(r);
            Core.GraphiteRods.Add(r);
        }

        public void ResetSimulation() => Core.Reset();
    }
}