using UnityEngine;

namespace RadiationSim.Core
{
    public class Magnet : PhysicsObject
    {
        public float Strength = 50f;
        public float Radius = 5f;
        public Vector3 FieldDirection = Vector3.up;

        public override bool Process(Particle p, float dt)
        {
            if (!Enabled) return true;
            if (p.IsMassless || Mathf.Approximately(p.Charge, 0f)) return true;

            Vector3 delta = p.Position - Position;
            if (delta.sqrMagnitude > Radius * Radius) return true;

            // поле слабеет к краю радиуса, чтобы не было резкой границы
            float falloff = 1f - Mathf.Clamp01(delta.magnitude / Radius);
            Vector3 B = (Rotation * FieldDirection.normalized) * Strength * falloff;

            // F = q(v × B), a = F/m
            Vector3 force = p.Charge * Vector3.Cross(p.Velocity, B);
            p.AddAcceleration(force / p.Mass, dt);
            return true;
        }
    }
}