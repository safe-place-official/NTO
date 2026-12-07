using UnityEngine;

namespace RadiationSim.Core
{
    public class Mirror : PhysicsObject
    {
        [Header("Геометрия (половина размера по каждой оси)")]
        public Vector3 HalfExtents = new Vector3(1.5f, 0.05f, 1f);

        [Header("Свойства")]
        public float ReflectEfficiency = 0.95f;

        [Header("Нормаль")]
        [Tooltip("Локальная нормаль в осях зеркала (обычно Vector3.up)")]
        public Vector3 LocalNormal = Vector3.up;

        [Tooltip("Перевернуть нормаль (отражать с другой стороны)")]
        public bool FlipNormal = false;

        [Header("Фильтр типов")]
        [Tooltip("Если пусто — отражаются ВСЕ типы частиц. Иначе — только перечисленные.")]
        public ParticleType[] ReflectableTypes = new ParticleType[0];

        /// <summary>Мировая нормаль с учётом поворота и FlipNormal.</summary>
        public Vector3 WorldNormal
        {
            get
            {
                Vector3 n = Rotation * LocalNormal.normalized;
                return FlipNormal ? -n : n;
            }
        }

        public override bool Process(Particle p, float dt)
        {
            if (!Enabled) return true;

            // 1) Фильтр по типу: пустой массив = отражаем всё
            if (ReflectableTypes != null && ReflectableTypes.Length > 0)
            {
                bool canReflect = false;
                for (int i = 0; i < ReflectableTypes.Length; i++)
                    if (ReflectableTypes[i] == p.Type) { canReflect = true; break; }
                if (!canReflect) return true;
            }

            // 2) Нормаль в мировых осях
            Vector3 N = WorldNormal;

            // 3) Пересечение плоскости за тик
            float dPrev = Vector3.Dot(p.PrevPosition - Position, N);
            float dCur  = Vector3.Dot(p.Position     - Position, N);
            if (dPrev * dCur > 0f) return true;

            float t = dPrev / (dPrev - dCur);
            Vector3 hit = Vector3.Lerp(p.PrevPosition, p.Position, t);

            // 4) Попадание в объём (в локальных осях зеркала)
            Vector3 local = Quaternion.Inverse(Rotation) * (hit - Position);
            if (Mathf.Abs(local.x) > HalfExtents.x) return true;
            if (Mathf.Abs(local.y) > HalfExtents.y) return true;
            if (Mathf.Abs(local.z) > HalfExtents.z) return true;

            // 5) Рулетка
            if (Random.value > ReflectEfficiency) return false;

            // 6) Отражение
            Vector3 I = p.Velocity.normalized;
            Vector3 R = I - 2f * Vector3.Dot(I, N) * N;
            p.Velocity = R * p.Speed;
            p.Position = hit + N * 0.01f;
            return true;
        }
    }
}