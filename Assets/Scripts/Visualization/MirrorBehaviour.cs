using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    public class MirrorBehaviour : SceneObjectBehaviour
    {
        [Header("Геометрия (половина размера по каждой оси)")]
        public Vector3 HalfExtents = new Vector3(1.5f, 0.05f, 1f);

        [Header("Свойства")]
        public float ReflectEfficiency = 0.95f;

        [Header("Нормаль")]
        [Tooltip("Локальная нормаль. Обычно Vector3.up (плоскость XZ).")]
        public Vector3 LocalNormal = Vector3.up;

        [Tooltip("Перевернуть нормаль — отражать с другой стороны")]
        public bool FlipNormal = false;

        [Header("Визуализация")]
        public bool ShowGeometryGizmo = true;
        public Color MirrorRectColor = new Color(0.2f, 0.6f, 1f, 0.8f);
        public Color NormalColor = new Color(1f, 0.9f, 0.1f, 1f);
        public Color FlippedNormalColor = new Color(1f, 0.3f, 0.3f, 1f);
        public float NormalLength = 2f;

        protected override PhysicsObject CreateCore()
        {
            return new Mirror
            {
                HalfExtents = HalfExtents,
                ReflectEfficiency = ReflectEfficiency,
                LocalNormal = LocalNormal,
                FlipNormal = FlipNormal
            };
        }

        protected override void Update()
        {
            base.Update();   // синхронизирует Position и Rotation

            if (_core is Mirror m)
            {
                m.HalfExtents = HalfExtents;
                m.ReflectEfficiency = ReflectEfficiency;
                m.LocalNormal = LocalNormal;
                m.FlipNormal = FlipNormal;
            }
        }

        void OnDrawGizmos()
        {
            if (!ShowGeometryGizmo) return;

            // каркас объёма — в локальных осях зеркала
            Gizmos.color = MirrorRectColor;
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, HalfExtents * 2f);

            // нормаль — в мировых осях
            Gizmos.matrix = Matrix4x4.identity;

            Vector3 n = transform.rotation * LocalNormal.normalized;
            if (FlipNormal) n = -n;

            Gizmos.color = FlipNormal ? FlippedNormalColor : NormalColor;
            Gizmos.DrawLine(transform.position, transform.position + n * NormalLength);
            Gizmos.DrawSphere(transform.position + n * NormalLength, 0.08f);

#if UNITY_EDITOR
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * (HalfExtents.y + 0.5f),
                $"Зеркало {HalfExtents.x * 2f:0.00} × {HalfExtents.y * 2f:0.00} × {HalfExtents.z * 2f:0.00}\n" +
                $"Нормаль: {(FlipNormal ? "инвертирована" : "обычная")}\n" +
                $"Отражает: {string.Join(", ", ReflectableTypesToList())}"
            );
#endif
        }

#if UNITY_EDITOR
        private string[] ReflectableTypesToList()
        {
            if (_core is Mirror m)
            {
                var names = new string[m.ReflectableTypes.Length];
                for (int i = 0; i < m.ReflectableTypes.Length; i++)
                    names[i] = m.ReflectableTypes[i].ToString();
                return names;
            }
            return new[] { "?" };
        }
#endif
    }
}