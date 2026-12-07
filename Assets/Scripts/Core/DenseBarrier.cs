using UnityEngine;

namespace RadiationSim.Core
{
    public class DenseBarrier : PhysicsObject
    {
        public Vector3 HalfExtents = new Vector3(1f, 1f, 0.5f);

        public override bool Process(Particle p, float dt)
        {
            if (!Enabled) return true;
            if (!SegmentHitsBox(p.PrevPosition, p.Position)) return true;
            return false;  // поглотили
        }

        bool SegmentHitsBox(Vector3 from, Vector3 to)
        {
            Vector3 a = from - Position;
            Vector3 b = to   - Position;
            Vector3 dir = b - a;

            float tmin = 0f, tmax = 1f;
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
                tmin = Mathf.Max(tmin, t1);
                tmax = Mathf.Min(tmax, t2);
                if (tmin > tmax) return false;
            }
            return true;
        }
    }
}