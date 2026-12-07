using System;
using UnityEngine;

namespace RadiationSim.Core
{
    /// <summary>
    /// Графитовый стержень — прямоугольная призма.
    /// Накапливает дозу, при критической становится всенаправленным источником.
    /// </summary>
    public class GraphiteRod : PhysicsObject
    {
        [Header("Геометрия (половина размера по каждой оси)")]
        public Vector3 HalfExtents = new Vector3(0.3f, 1.5f, 0.3f);

        [Header("Порог активации")]
        public float CriticalDose = 40f;
        public float AccumulatedDose;
        public bool IsEmitting { get; private set; }

        public event Action<GraphiteRod> OnDoseChanged;
        public event Action<GraphiteRod> OnCriticalReached;

        public override bool Process(Particle p, float dt)
        {
            if (!Enabled) return true;

            // переводим в локальные оси призмы
            Vector3 local = Quaternion.Inverse(Rotation) * (p.Position - Position);

            if (Mathf.Abs(local.x) > HalfExtents.x) return true;
            if (Mathf.Abs(local.y) > HalfExtents.y) return true;
            if (Mathf.Abs(local.z) > HalfExtents.z) return true;

            AccumulatedDose += p.Energy * dt * 5f;
            OnDoseChanged?.Invoke(this);

            if (!IsEmitting && AccumulatedDose >= CriticalDose)
            {
                IsEmitting = true;
                OnCriticalReached?.Invoke(this);
            }
            return true;
        }

        public void Reset()
        {
            AccumulatedDose = 0f;
            IsEmitting = false;
        }
    }
}