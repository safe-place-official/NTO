using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    public class BarrierBehaviour : SceneObjectBehaviour
    {
        [Header("Геометрия")]
        public Vector3 HalfExtents = new Vector3(1f, 1f, 0.5f);

        [Header("Материал")]
        [Range(0f, 1f)]
        public float Gluhoст = 0.5f;
        public float Density = 2.3f;
        public float MuCoeff = 0.05f;

        [Header("Отображение")]
        public bool ShowSizeGizmo = true;
        public Color GizmoColor = new Color(1f, 0.6f, 0.1f, 0.8f);

        protected override PhysicsObject CreateCore()
        {
            return new Barrier
            {
                HalfExtents = HalfExtents,
                Gluhoст = Gluhoст,
                Density = Density,
                MuCoeff = MuCoeff
            };
        }

        protected override void Update()
        {
            base.Update();

            if (_core is Barrier b)
            {
                b.HalfExtents = HalfExtents;
                b.Gluhoст = Gluhoст;
                b.Density = Density;
                b.MuCoeff = MuCoeff;
            }
        }

        // Рисуется в редакторе и в рантайме (если включён Gizmos)
        void OnDrawGizmos()
        {
            if (!ShowSizeGizmo) return;

            Gizmos.color = GizmoColor;
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, HalfExtents * 2f);

            // подпись с размерами
#if UNITY_EDITOR
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * (HalfExtents.y + 0.3f),
                $"Size: {HalfExtents.x * 2f:0.0} × {HalfExtents.y * 2f:0.0} × {HalfExtents.z * 2f:0.0}"
            );
#endif
        }
    }
}