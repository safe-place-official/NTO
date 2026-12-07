using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    public class EmitterBehaviour : SceneObjectBehaviour
    {
        [Header("Режим")]
        public EmitterMode Mode = EmitterMode.Omnidirectional;
        public ParticleType ParticleType = ParticleType.Neutron;
        public float ParticlesPerSecond = 80f;
        public float ParticleSpeed = 12f;
        public float ParticleEnergy = 1f;
        public float ConeAngle = 25f;

        [Header("Направление (локальное)")]
        [Tooltip("Направление в локальных осях эмиттера. При повороте объекта направление вращается вместе с ним.")]
        public Vector3 LocalDirection = Vector3.forward;

        private ParticleEmitter _emitterCore;

        // Ядро — это ParticleEmitter, а не PhysicsObject.
        // Но SceneObjectBehaviour требует PhysicsObject.
        // Решение: создаём фиктивный PhysicsObject-обёртку, а сам эмиттер храним отдельно.
        private EmitterProxy _proxy;

        protected override PhysicsObject CreateCore()
        {
            // эмиттер регистрируется отдельно через RegisterEmitter
            _emitterCore = new ParticleEmitter
            {
                Position = transform.position,
                Mode = Mode,
                ParticleType = ParticleType,
                ParticlesPerSecond = ParticlesPerSecond,
                ParticleSpeed = ParticleSpeed,
                ParticleEnergy = ParticleEnergy,
                Direction = transform.rotation * LocalDirection,
                ConeAngle = ConeAngle
            };
            Runner.RegisterEmitter(_emitterCore);

            // прокси — нужен только для того, чтобы SceneObjectBehaviour мог зарегистрировать объект
            // и чтобы клик по нему работал
            _proxy = new EmitterProxy { Position = transform.position };
            return _proxy;
        }

        protected override void Update()
        {
            base.Update();   // синхронизирует Position и Rotation прокси

            if (_emitterCore == null) return;

            _emitterCore.Position            = transform.position;
            _emitterCore.Mode                = Mode;
            _emitterCore.ParticleType        = ParticleType;
            _emitterCore.ParticlesPerSecond  = ParticlesPerSecond;
            _emitterCore.ParticleSpeed       = ParticleSpeed;
            _emitterCore.ParticleEnergy      = ParticleEnergy;
            _emitterCore.ConeAngle           = ConeAngle;

            // направление вращается вместе с объектом
            _emitterCore.Direction = transform.rotation * LocalDirection;
        }

        void OnDrawGizmosSelected()
        {
            // показываем направление эмиттера в редакторе
            Gizmos.color = Color.yellow;
            Vector3 dir = transform.rotation * LocalDirection.normalized;
            Gizmos.DrawRay(transform.position, dir * 3f);

            if (Mode == EmitterMode.Cone)
            {
                Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
                Gizmos.DrawWireSphere(transform.position + dir * 2f, Mathf.Tan(ConeAngle * Mathf.Deg2Rad) * 2f);
            }
        }
    }

    /// <summary>
    /// Пустая обёртка над PhysicsObject — нужна только чтобы SceneObjectBehaviour
    /// мог зарегистрировать эмиттер в списке Objects и синхронизировать позицию.
    /// Взаимодействий с частицами не делает.
    /// </summary>
    public class EmitterProxy : PhysicsObject
    {
        public override bool Process(Particle p, float dt) => true;
    }
}