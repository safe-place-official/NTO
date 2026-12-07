using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    public class ModeratorBehaviour : SceneObjectBehaviour
    {
        [Header("Геометрия (половина размера по каждой оси)")]
        public Vector3 HalfExtents = new Vector3(3f, 1.5f, 1.5f);

        [Header("Свойства")]
        public float DragCoeff = 2f;

        [Header("Визуализация")]
        public bool ShowGeometryGizmo = true;
        public Color ZoneColor = new Color(0.3f, 0.9f, 0.6f, 0.25f);
        public Color ZoneWireColor = new Color(0.3f, 0.9f, 0.6f, 0.8f);

        // гизмо только перемещает, вращение запрещено
        public override bool AllowGizmoRotation => false;

        protected override PhysicsObject CreateCore()
        {
            return new ModeratorZone
            {
                HalfExtents = HalfExtents,
                DragCoeff = DragCoeff
            };
        }

        protected override void Update()
        {
            base.Update();

            if (_core is ModeratorZone m)
            {
                m.HalfExtents = HalfExtents;
                m.DragCoeff = DragCoeff;
            }
        }

        void OnDrawGizmos()
        {
            if (!ShowGeometryGizmo) return;

            Gizmos.color = ZoneWireColor;
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, HalfExtents * 2f);

            Gizmos.color = ZoneColor;
            Gizmos.DrawCube(Vector3.zero, HalfExtents * 2f);

            Gizmos.matrix = Matrix4x4.identity;

#if UNITY_EDITOR
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * (HalfExtents.y + 0.5f),
                $"Замедлитель\n{HalfExtents.x * 2f:0.0} × {HalfExtents.y * 2f:0.0} × {HalfExtents.z * 2f:0.0}\n" +
                $"Drag: {DragCoeff:0.0}"
            );
#endif
        }
    }
}