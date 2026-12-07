using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    public class DosimeterBehaviour : SceneObjectBehaviour
    {
        [Header("Параметры дозиметра")]
        public float Radius = 1f;
        public float DoseRate = 20f;
        public float MaxDose = 100f;

        [Header("Визуализация")]
        public bool ShowGeometryGizmo = true;
        public Color SphereColor = new Color(0.2f, 0.8f, 1f, 0.3f); // голубой полупрозрачный
        public Color WireColor = new Color(0.2f, 0.8f, 1f, 0.9f);

        protected override PhysicsObject CreateCore()
        {
            return new Dosimeter
            {
                Radius = Radius,
                DoseRate = DoseRate
            };
        }

        protected override void Update()
        {
            base.Update();
            if (_core is Dosimeter d)
            {
                d.Radius = Radius;
                d.DoseRate = DoseRate;
            }
        }

        public void ResetDose()
        {
            if (_core is Dosimeter d) d.ResetDose();
        }

        // Отрисовка геометрии в редакторе
        void OnDrawGizmos()
        {
            if (!ShowGeometryGizmo) return;

            // Рисуем каркас сферы
            Gizmos.color = WireColor;
            Gizmos.DrawWireSphere(transform.position, Radius);

            // Рисуем полупрозрачную заливку
            Gizmos.color = SphereColor;
            Gizmos.DrawSphere(transform.position, Radius);

#if UNITY_EDITOR
            // Подпись с параметрами
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * (Radius + 0.3f),
                $"Дозиметр\nРадиус: {Radius:0.00}\nЧувствительность: {DoseRate:0.0}"
            );
#endif
        }
    }
}