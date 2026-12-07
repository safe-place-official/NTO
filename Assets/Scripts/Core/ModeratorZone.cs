using UnityEngine;

namespace RadiationSim.Core
{
    /// <summary>
    /// Замедлитель (газовая зона). Прямоугольная призма.
    /// Тормозит частицы экспоненциально, пока они внутри объёма.
    /// </summary>
    public class ModeratorZone : PhysicsObject
    {
        [Header("Геометрия (половина размера по каждой оси)")]
        public Vector3 HalfExtents = new Vector3(3f, 1.5f, 1.5f);

        [Header("Свойства")]
        public float DragCoeff = 2f;

        public override bool Process(Particle p, float dt)
        {
            if (!Enabled) return true;

            // переводим позицию частицы в локальные оси призмы
            Vector3 local = Quaternion.Inverse(Rotation) * (p.Position - Position);

            // проверка AABB
            if (Mathf.Abs(local.x) > HalfExtents.x) return true;
            if (Mathf.Abs(local.y) > HalfExtents.y) return true;
            if (Mathf.Abs(local.z) > HalfExtents.z) return true;

            // внутри зоны — тормозим экспоненциально
            p.Velocity *= Mathf.Exp(-DragCoeff * dt);
            return true;
        }
    }
}