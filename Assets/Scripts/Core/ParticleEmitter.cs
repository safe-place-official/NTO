using System.Collections.Generic;
using UnityEngine;

namespace RadiationSim.Core
{
    public enum EmitterMode { Omnidirectional, Cone, Beam }

    public class ParticleEmitter
    {
        public Vector3 Position;
        public EmitterMode Mode = EmitterMode.Omnidirectional;
        public ParticleType ParticleType = ParticleType.Neutron;
        public float ParticleSpeed  = 12f;
        public float ParticleEnergy = 1f;

        // для Cone и Beam
        public Vector3 Direction = Vector3.forward;
        public float ConeAngle = 30f;   // градусы

        public float ParticlesPerSecond = 100f;
        public int   MaxPerFrame = 25;

        private float _accumulator;

        public void Spawn(float dt, List<Particle> outList)
        {
            _accumulator += ParticlesPerSecond * dt;
            int count = Mathf.Min((int)_accumulator, MaxPerFrame);
            _accumulator -= count;

            for (int i = 0; i < count; i++)
            {
                var dir = RandomDirection();
                outList.Add(new Particle(ParticleType, Position, dir * ParticleSpeed, ParticleEnergy));
            }
        }

        Vector3 RandomDirection()
        {
            switch (Mode)
            {
                case EmitterMode.Omnidirectional:
                    return Random.onUnitSphere;

                case EmitterMode.Cone:
                {
                    Vector3 axis = Direction.normalized;
                    float cosMax = Mathf.Cos(ConeAngle * Mathf.Deg2Rad);
                    float cosTheta = Mathf.Lerp(cosMax, 1f, Random.value);
                    float sinTheta = Mathf.Sqrt(1f - cosTheta * cosTheta);
                    float phi = Random.value * Mathf.PI * 2f;

                    Vector3 u = Vector3.Cross(axis, Vector3.up);
                    if (u.sqrMagnitude < 0.01f) u = Vector3.right;
                    u.Normalize();
                    Vector3 v = Vector3.Cross(axis, u);

                    return (axis * cosTheta + (u * Mathf.Cos(phi) + v * Mathf.Sin(phi)) * sinTheta).normalized;
                }

                case EmitterMode.Beam:
                    return Direction.normalized;
            }
            return Vector3.forward;
        }

        public void Reset() { _accumulator = 0f; }
    }
}