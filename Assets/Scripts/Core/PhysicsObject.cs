using UnityEngine;

namespace RadiationSim.Core
{
    /// <summary>
    /// База для любого объекта, с которым взаимодействует частица.
    /// Чтобы добавить новый тип преграды — наследуйся и переопредели Process().
    /// </summary>
    public abstract class PhysicsObject
    {
        public bool Enabled = true;
        public Vector3 Position;
        public Quaternion Rotation = Quaternion.identity;

        /// <summary>Мировая точка → локальная (с учётом поворота и позиции)</summary>
        protected Vector3 ToLocal(Vector3 world) =>
            Quaternion.Inverse(Rotation) * (world - Position);

        /// <summary>Мировое направление → локальное</summary>
        protected Vector3 DirectionToLocal(Vector3 worldDir) =>
            Quaternion.Inverse(Rotation) * worldDir;

        public abstract bool Process(Particle p, float dt);
    }
}