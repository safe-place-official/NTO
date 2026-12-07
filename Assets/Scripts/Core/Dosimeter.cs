using System;
using UnityEngine;

namespace RadiationSim.Core
{
    public class Dosimeter : PhysicsObject
    {
        public float Radius = 1f;
        public float AccumulatedDose;
        public float DoseRate = 20f;
        public float NormalizedDose => Mathf.Clamp01(AccumulatedDose / 100f);

        // UI подписывается на это событие
        public event Action<Dosimeter> OnDoseChanged;

        public override bool Process(Particle p, float dt)
        {
            if (!Enabled) return true;
            if ((p.Position - Position).sqrMagnitude > Radius * Radius) return true;

            // доза накапливается за время нахождения частицы внутри сферы
            AccumulatedDose += p.Energy * DoseRate * dt;
            OnDoseChanged?.Invoke(this);
            return true;
        }

        public void ResetDose()
        {
            AccumulatedDose = 0f;
            OnDoseChanged?.Invoke(this);
        }
    }
}