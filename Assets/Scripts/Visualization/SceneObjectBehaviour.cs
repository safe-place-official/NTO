using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    public abstract class SceneObjectBehaviour : MonoBehaviour
    {
        public SimulationRunner Runner;

        protected PhysicsObject _core;
        protected Renderer _renderer;
        protected Color _baseColor;

        [Header("Выделение")]
        public Color OutlineColor = new Color(1f, 0.9f, 0.2f);

        public bool Selected { get; set; }
        public PhysicsObject Core => _core;

        /// <summary>
        /// Разрешать ли вращение этого объекта через гизмо.
        /// Переопредели в наследнике, если вращение не нужно.
        /// </summary>
        public virtual bool AllowGizmoRotation => true;

        protected virtual void Start()
        {
            if (Runner == null) Runner = FindObjectOfType<SimulationRunner>();

            _core = CreateCore();
            _core.Position = transform.position;
            _core.Rotation = transform.rotation;

            _renderer = GetComponentInChildren<Renderer>();
            if (_renderer != null) _baseColor = _renderer.material.color;

            Runner.Register(_core);
        }

        protected virtual void Update()
        {
            if (_core == null) return;

            _core.Position = transform.position;
            _core.Rotation = transform.rotation;

            if (_renderer != null)
            {
                if (Selected) _renderer.material.color = OutlineColor;
                else _renderer.material.color = _baseColor;
            }
        }

        protected virtual void OnDestroy()
        {
            if (Runner != null && _core != null) Runner.Unregister(_core);
        }

        protected abstract PhysicsObject CreateCore();
    }
}