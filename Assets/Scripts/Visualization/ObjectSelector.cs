using UnityEngine;
using UnityEngine.InputSystem;

namespace RadiationSim.Visualization
{
    public class ObjectSelector : MonoBehaviour
    {
        public Camera Cam;
        public LayerMask SelectableLayer;
        public TransformGizmo Gizmo;

        public SceneObjectBehaviour Selected => _selected;
        private SceneObjectBehaviour _selected;

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || Cam == null) return;
            if (!mouse.leftButton.wasPressedThisFrame) return;

            if (Gizmo != null && Gizmo.IsPointerOverGizmo(Cam.ScreenPointToRay(mouse.position.ReadValue())))
                return;

            var ray = Cam.ScreenPointToRay(mouse.position.ReadValue());

            if (!Physics.Raycast(ray, out var hit, 1000f, SelectableLayer))
            {
                if (_selected != null) _selected.Selected = false;
                _selected = null;
                if (Gizmo != null) Gizmo.AttachTo(null);
                return;
            }

            var obj = hit.collider.GetComponentInParent<SceneObjectBehaviour>();
            if (obj == null) return;

            if (_selected != null) _selected.Selected = false;
            _selected = obj;
            _selected.Selected = true;

            if (Gizmo != null) Gizmo.AttachTo(obj.transform, obj.AllowGizmoRotation);
        }
    }
}