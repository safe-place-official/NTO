using UnityEngine;

namespace RadiationSim.Core
{
    /// <summary>
    /// Универсальная преграда.
    /// Gluhoст = 0 — прозрачная (пропускает всё).
    /// Gluhoст = 1 — глухая (полностью блокирует).
    /// Между 0 и 1 — экспоненциальное затухание по толщине и плотности.
    /// Учитывает поворот объекта: все проверки идут в локальных осях.
    /// </summary>
    public class Barrier : PhysicsObject
    {
        [Header("Геометрия (половина размера по каждой оси)")]
        public Vector3 HalfExtents = new Vector3(1f, 1f, 0.5f);

        [Header("Материал")]
        [Range(0f, 1f)]
        public float Gluhoст = 0.5f;      // 0 = прозрачная, 1 = глухая
        public float Density = 2.3f;       // г/см^3 (бетон ~2.3)
        public float MuCoeff = 0.05f;      // базовый коэффициент ослабления

        public override bool Process(Particle p, float dt)
        {
            if (!Enabled) return true;

            // 1) Переводим позиции частицы в локальную систему преграды.
            //    Теперь HalfExtents применимы напрямую, как будто преграда не повёрнута.
            Vector3 fromLocal = ToLocal(p.PrevPosition);
            Vector3 toLocal   = ToLocal(p.Position);

            // 2) Пересекает ли частица объём преграды за этот тик
            if (!TryGetEffectiveThicknessLocal(fromLocal, toLocal, out float x))
                return true;   // мимо — летит дальше

            // 3) Глухая преграда — полная блокировка без рулетки
            if (Gluhoст >= 0.999f)
                return false;  // поглотили

            // 4) Прозрачная — пропускаем без потерь
            if (Gluhoст <= 0.001f)
                return true;

            // 5) Экспоненциальное затухание
            //    survival = exp(-mu * gluhoст * density * x)
            float effectiveMu = MuCoeff * Gluhoст * 20f;
            float survival = Mathf.Exp(-effectiveMu * Density * x);

            // 6) Рулетка
            return Random.value <= survival;
        }

        /// <summary>
        /// Эффективная толщина преграды вдоль направления частицы.
        /// Входные и выходные данные — в ЛОКАЛЬНЫХ осях преграды.
        /// Учитывает угол: при косом падении путь длиннее геометрической толщины.
        /// </summary>
        private bool TryGetEffectiveThicknessLocal(Vector3 fromLocal, Vector3 toLocal, out float thickness)
        {
            thickness = 0f;

            Vector3 a = fromLocal;
            Vector3 dir = toLocal - fromLocal;   // смещение за тик в локальных осях

            float tEnter = 0f;
            float tExit  = 1f;

            for (int i = 0; i < 3; i++)
            {
                if (Mathf.Abs(dir[i]) < 1e-6f)
                {
                    // частица не движется по этой оси — проверяем, внутри ли она полосы
                    if (a[i] < -HalfExtents[i] || a[i] > HalfExtents[i])
                        return false;
                    continue;
                }

                float invD = 1f / dir[i];
                float t1 = (-HalfExtents[i] - a[i]) * invD;
                float t2 = ( HalfExtents[i] - a[i]) * invD;
                if (t1 > t2) { float tmp = t1; t1 = t2; t2 = tmp; }

                tEnter = Mathf.Max(tEnter, t1);
                tExit  = Mathf.Min(tExit,  t2);

                if (tEnter > tExit) return false;   // не пересекает
            }

            thickness = (tExit - tEnter) * dir.magnitude;
            return thickness > 1e-4f;
        }
    }
}