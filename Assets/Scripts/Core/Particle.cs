using UnityEngine;

namespace RadiationSim.Core
{
    /// <summary>
    /// Одна частица. Живёт независимо: своя скорость, масса, заряд, время жизни.
    /// Никакой ParticleSystem движка не используется.
    /// </summary>
    public class Particle
    {
        public ParticleType Type { get; private set; }
        public float Mass { get; private set; }
        public float Charge { get; private set; }
        public float Energy { get; set; }

        public Vector3 Position;
        public Vector3 Velocity;
        public Vector3 PrevPosition;   // нужно для проверки пересечений за тик

        public float Lifetime { get; private set; }
        public float Age;
        public bool Alive = true;

        // гамма-квант безмассовый — для неё силу Лоренца не считаем
        public bool IsMassless => Mass <= 1e-4f;
        public float Speed => Velocity.magnitude;

        public Particle(ParticleType type, Vector3 pos, Vector3 vel, float energy)
        {
            Type = type;
            Position = pos;
            PrevPosition = pos;
            Velocity = vel;
            Energy = energy;

            switch (type)
            {
                case ParticleType.Alpha:    Mass = 4f;      Charge = 2f;   break;
                case ParticleType.Beta:     Mass = 0.001f;  Charge = -1f;  break;
                case ParticleType.Gamma:    Mass = 0f;      Charge = 0f;   break;
                case ParticleType.Neutron:  Mass = 1f;      Charge = 0f;   break;
                case ParticleType.Secondary:Mass = 1f;      Charge = 0f;   break;
            }

            // ТЗ: время жизни не должно быть статичным
            float baseLifetime = type == ParticleType.Gamma ? 2.5f : 3f;
            Lifetime = baseLifetime * Random.Range(0.65f, 1.35f);
        }

        public void Integrate(float dt)
        {
            PrevPosition = Position;
            Position += Velocity * dt;
            Age += dt;
            if (Age >= Lifetime) Alive = false;
        }

        public void AddAcceleration(Vector3 accel, float dt)
        {
            Velocity += accel * dt;
        }
    }
}