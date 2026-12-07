using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    public class MagnetBehaviour : SceneObjectBehaviour
    {
        [Header("Параметры магнита")]
        public float Strength = 50f;
        public float Radius = 5f;

        [Tooltip("Направление поля в ЛОКАЛЬНЫХ осях магнита. Вращается вместе с объектом.")]
        public Vector3 LocalFieldDirection = Vector3.up;

        [Header("Визуализация")]
        public bool ShowFieldGizmo = true;
        public Color FieldColor = new Color(0.2f, 0.8f, 1f, 0.25f);
        public Color FieldLineColor = new Color(0.2f, 0.8f, 1f, 0.9f);
        public int FieldLineCount = 8;

        protected override PhysicsObject CreateCore()
        {
            return new Magnet
            {
                Strength = Strength,
                Radius = Radius,
                // FieldDirection будет синхронизироваться в Update с учётом Rotation
                FieldDirection = transform.rotation * LocalFieldDirection
            };
        }

        protected override void Update()
        {
            base.Update();   // синхронизирует Position и Rotation

            if (_core is Magnet m)
            {
                m.Strength = Strength;
                m.Radius = Radius;
                // поле вращается вместе с магнитом
                m.FieldDirection = transform.rotation * LocalFieldDirection;
            }
        }

        // для UI — менять параметры в рантайме
        public void SetStrength(float v)
        {
            Strength = v;
            if (_core is Magnet m) m.Strength = v;
        }

        public void SetRadius(float v)
        {
            Radius = v;
            if (_core is Magnet m) m.Radius = v;
        }

        void OnDrawGizmos()
        {
            if (!ShowFieldGizmo) return;

            Vector3 center = transform.position;
            Vector3 fieldDir = transform.rotation * LocalFieldDirection.normalized;

            // 1) сфера радиуса действия — полупрозрачная
            Gizmos.color = FieldColor;
            Gizmos.DrawWireSphere(center, Radius);

            // 2) линии поля — стрелки, выходящие из центра в плоскости,
            //    перпендикулярной направлению поля (чтобы было видно «полюса»)
            Gizmos.color = FieldLineColor;

            // строим ортонормальный базис вокруг fieldDir
            Vector3 right = Vector3.Cross(fieldDir, Vector3.up);
            if (right.sqrMagnitude < 0.01f)
                right = Vector3.Cross(fieldDir, Vector3.right);
            right.Normalize();
            Vector3 forward = Vector3.Cross(fieldDir, right).normalized;

            for (int i = 0; i < FieldLineCount; i++)
            {
                float angle = i * Mathf.PI * 2f / FieldLineCount;
                Vector3 radial = (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * Radius;

                // линия от одного полюса к другому через центр
                Vector3 p1 = center - fieldDir * (Radius * 0.5f) + radial * 0.5f;
                Vector3 p2 = center + fieldDir * (Radius * 0.5f) + radial * 0.5f;
                Gizmos.DrawLine(p1, p2);
            }

            // 3) главная ось поля — жирная стрелка
            Gizmos.color = FieldLineColor;
            Gizmos.DrawLine(center, center + fieldDir * Radius);
            Gizmos.DrawSphere(center + fieldDir * Radius, Radius * 0.05f);

            // 4) «полюса» магнита
            Gizmos.color = Color.red;    // N
            Gizmos.DrawSphere(center + fieldDir * (Radius * 0.1f), Radius * 0.08f);
            Gizmos.color = Color.blue;   // S
            Gizmos.DrawSphere(center - fieldDir * (Radius * 0.1f), Radius * 0.08f);

#if UNITY_EDITOR
            UnityEditor.Handles.Label(
                center + Vector3.up * (Radius + 0.5f),
                $"Магнит\nСила: {Strength:0.0}\nРадиус: {Radius:0.0}\nНаправление: {LocalFieldDirection}"
            );
#endif
        }
    }
}