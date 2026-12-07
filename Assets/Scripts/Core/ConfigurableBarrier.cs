using UnityEngine;

namespace RadiationSim.Core
{
    /// <summary>
    /// Затухание по закону Бугера-Ламберта-Бера: I/I0 = exp(-mu * rho * x).
    /// x — эффективная толщина вдоль направления частицы (учитывает угол).
    /// </summary>
    public class ConfigurableBarrier : PhysicsObject
    {
        public Vector3 HalfExtents = new Vector3(1f, 1f, 0.5f);
        public float Density = 2.3f;    // г/см^3, бетон ~2.3
        public float MuCoeff = 0.05f;

        public override bool Process(Particle p, float dt)
        {
            if (!Enabled) return true;

            if (!TryGetEffectiveThickness(p.PrevPosition, p.Position, out float x))
                return true;

            float survival = Mathf.Exp(-MuCoeff * Density * x);

            // рулетка: прошла или поглотилась
            return Random.value <= survival;
        }

        bool TryGetEffectiveThickness(Vector3 from, Vector3 to, out float thickness)
        {
            thickness = 0f;
            Vector3 a = from - Position;
            Vector3 dir = (to - Position) - a;

            float tEnter = 0f, tExit = 1f;
            for (int i = 0; i < 3; i++)
            {
                if (Mathf.Abs(dir[i]) < 1e-6f)
                {
                    if (a[i] < -HalfExtents[i] || a[i] > HalfExtents[i]) return false;
                    continue;
                }
                float invD = 1f / dir[i];
                float t1 = (-HalfExtents[i] - a[i]) * invD;
                float t2 = ( HalfExtents[i] - a[i]) * invD;
                if (t1 > t2) { float tmp = t1; t1 = t2; t2 = tmp; }
                tEnter = Mathf.Max(tEnter, t1);
                tExit  = Mathf.Min(tExit,  t2);
                if (tEnter > tExit) return false;
            }

            thickness = (tExit - tEnter) * dir.magnitude;  // эффективная толщина
            return thickness > 1e-4f;
        }
    }
}