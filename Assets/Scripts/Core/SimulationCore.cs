using System;
using System.Collections.Generic;

namespace RadiationSim.Core
{
    /// <summary>
    /// Ядро симуляции. Ничего не знает про рендер, UI, MonoBehaviours.
    /// Визуализация и UI общаются с ним через публичные свойства и события.
    /// </summary>
    public class SimulationCore
    {
        public readonly List<Particle> Particles = new List<Particle>();
        public readonly List<PhysicsObject> Objects = new List<PhysicsObject>();
        public readonly List<ParticleEmitter> Emitters = new List<ParticleEmitter>();
        public readonly List<GraphiteRod> GraphiteRods = new List<GraphiteRod>();

        public bool Paused;
        public float TimeScale = 1f;
        public int MaxParticles = 5000;

        public int ActiveParticles => Particles.Count;
        public int ActiveObjects   => Objects.Count;

        public event Action OnReset;

        public void Tick(float realDt)
{
    if (Paused) return;
    float dt = realDt * TimeScale;

    // 1. рожаем новых
    for (int e = 0; e < Emitters.Count; e++)
    {
        if (Particles.Count >= MaxParticles) break;
        Emitters[e].Spawn(dt, Particles);
    }

    // 2. обновляем существующих
    for (int i = Particles.Count - 1; i >= 0; i--)
    {
        var p = Particles[i];
        if (!p.Alive) { Particles.RemoveAt(i); continue; }

        p.Integrate(dt);

        // взаимодействия со сценой
        for (int j = 0; j < Objects.Count; j++)
        {
            if (!Objects[j].Enabled) continue;
            if (!Objects[j].Process(p, dt)) { p.Alive = false; break; }
        }

        if (!p.Alive) Particles.RemoveAt(i);
    }
}

        public void Reset()
        {
            Particles.Clear();
            foreach (var e in Emitters) e.Reset();
            foreach (var r in GraphiteRods) r.Reset();
            foreach (var o in Objects) (o as Dosimeter)?.ResetDose();
            OnReset?.Invoke();
        }
    }
}