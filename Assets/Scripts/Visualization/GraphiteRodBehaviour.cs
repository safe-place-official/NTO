using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    public class GraphiteRodBehaviour : SceneObjectBehaviour
    {
        [Header("Геометрия (половина размера по каждой оси)")]
        public Vector3 HalfExtents = new Vector3(0.3f, 1.5f, 0.3f);

        [Header("Порог активации")]
        public float CriticalDose = 40f;

        [Header("Вторичная эмиссия")]
        [Tooltip("Эмиттер, который включится при критической дозе")]
        public ParticleEmitter SecondaryEmitter;

        [Tooltip("Сколько частиц в секунду испускает стержень после активации")]
        public float EmissionRate = 30f;
        public float EmissionSpeed = 6f;
        public float EmissionEnergy = 0.8f;

        [Header("Визуализация")]
        public bool ShowGeometryGizmo = true;
        public Color ColdColor = new Color(0.3f, 0.3f, 0.35f, 0.8f);
        public Color HotColor  = new Color(1f, 0.4f, 0.1f, 0.9f);
        public Color WireColor = new Color(0.6f, 0.6f, 0.7f, 0.9f);

        private bool _emitterActive;

        protected override PhysicsObject CreateCore()
        {
            return new GraphiteRod
            {
                HalfExtents = HalfExtents,
                CriticalDose = CriticalDose
            };
        }

        protected override void Start()
        {
            base.Start();

            if (SecondaryEmitter == null)
            {
                SecondaryEmitter = new ParticleEmitter
                {
                    Position = transform.position,
                    Mode = EmitterMode.Omnidirectional,
                    ParticleType = ParticleType.Secondary,
                    ParticlesPerSecond = 0f,
                    ParticleSpeed = EmissionSpeed,
                    ParticleEnergy = EmissionEnergy
                };
            }

            if (!Runner.Core.Emitters.Contains(SecondaryEmitter))
                Runner.RegisterEmitter(SecondaryEmitter);

            var rod = (GraphiteRod)_core;
            rod.OnCriticalReached += OnRodCritical;
        }

        protected override void Update()
        {
            base.Update();   // синхронизирует Position и Rotation

            if (_core is GraphiteRod r)
            {
                r.HalfExtents = HalfExtents;
                r.CriticalDose = CriticalDose;
            }

            if (SecondaryEmitter != null)
                SecondaryEmitter.Position = transform.position;
        }

        private void OnRodCritical(GraphiteRod rod)
        {
            if (_emitterActive) return;
            _emitterActive = true;

            if (SecondaryEmitter == null) return;

            SecondaryEmitter.ParticlesPerSecond = EmissionRate;
            SecondaryEmitter.ParticleSpeed = EmissionSpeed;
            SecondaryEmitter.ParticleEnergy = EmissionEnergy;

            Debug.Log($"[GraphiteRod] {name} — вторичная эмиссия включена ({EmissionRate} ч/с)");
        }

        void OnDrawGizmos()
        {
            if (!ShowGeometryGizmo) return;

            // цвет каркаса зависит от состояния: холодный / горячий (активирован)
            Color fillColor = ColdColor;
            Color wire = WireColor;
            float fillAlpha = 0.25f;

            if (Application.isPlaying && _core is GraphiteRod rod)
            {
                float t = Mathf.Clamp01(rod.AccumulatedDose / rod.CriticalDose);
                fillColor = Color.Lerp(ColdColor, HotColor, t);
                wire = Color.Lerp(WireColor, HotColor, t);
                fillAlpha = Mathf.Lerp(0.15f, 0.5f, t);
            }

            // каркас в локальных осях
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);

            Gizmos.color = wire;
            Gizmos.DrawWireCube(Vector3.zero, HalfExtents * 2f);

            Gizmos.color = new Color(fillColor.r, fillColor.g, fillColor.b, fillAlpha);
            Gizmos.DrawCube(Vector3.zero, HalfExtents * 2f);

            Gizmos.matrix = Matrix4x4.identity;

#if UNITY_EDITOR
            string status = "пассивный";
            string dose = "";
            if (Application.isPlaying && _core is GraphiteRod r)
            {
                status = r.IsEmitting ? "АКТИВЕН" : "накопление";
                dose = $"\nДоза: {r.AccumulatedDose:0.0} / {r.CriticalDose:0.0}";
            }

            UnityEditor.Handles.Label(
                transform.position + Vector3.up * (HalfExtents.y + 0.5f),
                $"Стержень {HalfExtents.x * 2f:0.00} × {HalfExtents.y * 2f:0.00} × {HalfExtents.z * 2f:0.00}\n" +
                $"Статус: {status}{dose}"
            );
#endif
        }
    }
}