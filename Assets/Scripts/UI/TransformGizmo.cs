using UnityEngine;
using UnityEngine.InputSystem;

namespace RadiationSim.Visualization
{
    public class TransformGizmo : MonoBehaviour
    {
        public Camera Cam;
        public float ArrowLength = 2.5f;
        public float ArrowThickness = 0.2f;
        public float RingRadius = 1.5f;
        public float RingThickness = 0.08f;

        public Color XColor = new Color(0.9f, 0.2f, 0.2f);
        public Color YColor = new Color(0.2f, 0.9f, 0.2f);
        public Color ZColor = new Color(0.2f, 0.4f, 0.9f);

        private Transform _target;
        private Material _matX, _matY, _matZ;
        private GameObject _root;
        private GameObject _arrowsRoot;
        private GameObject _ringsRoot;

        private bool _allowRotation = true;

        private enum DragMode { None, MoveX, MoveY, MoveZ, RotX, RotY, RotZ }
        private DragMode _mode = DragMode.None;

        private Vector2 _dragStartMouse;
        private Vector3 _dragStartPos;
        private Quaternion _dragStartRot;
        private Plane _dragPlane;
        private Vector3 _dragAxis;

        private int _gizmoLayer;

// Добавь это поле в самое начало класса TransformGizmo:
public Material GizmoMaterial;

// Замени метод CreateMat на этот:
Material CreateMat(Color c)
{
    // Если материал задан в инспекторе — клонируем его
    if (GizmoMaterial != null)
    {
        var m = new Material(GizmoMaterial);
        m.color = c;
        m.renderQueue = 3000; // Рисуем поверх всего
        return m;
    }
    
    // Если забыл назначить в инспекторе — фолбэк (но так лучше не делать)
    var sh = Shader.Find("Unlit/Color");
    var fallback = new Material(sh) { color = c };
    fallback.renderQueue = 3000;
    return fallback;
}


        void Awake()
        {
            _gizmoLayer = LayerMask.NameToLayer("Gizmo");
            if (_gizmoLayer < 0)
            {
                Debug.LogWarning("[TransformGizmo] Слой 'Gizmo' не найден — создай его в Project Settings → Tags and Layers");
                _gizmoLayer = 0;
            }

            _matX = CreateMat(XColor);
            _matY = CreateMat(YColor);
            _matZ = CreateMat(ZColor);

            _root = new GameObject("GizmoRoot");
            _root.transform.SetParent(transform);
            _root.SetActive(false);

            _arrowsRoot = new GameObject("Arrows");
            _arrowsRoot.transform.SetParent(_root.transform, false);

            _ringsRoot = new GameObject("Rings");
            _ringsRoot.transform.SetParent(_root.transform, false);

            CreateArrow("ArrowX", Vector3.right,   _matX);
            CreateArrow("ArrowY", Vector3.up,      _matY);
            CreateArrow("ArrowZ", Vector3.forward, _matZ);

            CreateRing("RingX", Vector3.right,   _matX);
            CreateRing("RingY", Vector3.up,      _matY);
            CreateRing("RingZ", Vector3.forward, _matZ);
        }

        public void AttachTo(Transform target, bool allowRotation = true)
        {
            _target = target;
            _allowRotation = allowRotation;
            _root.SetActive(target != null);
            _ringsRoot.SetActive(allowRotation);

            if (target != null)
                _root.transform.position = target.position;
        }

        public bool IsPointerOverGizmo(Ray ray)
        {
            if (_target == null || _root == null || !_root.activeSelf) return false;
            return Physics.Raycast(ray, 100f, 1 << _gizmoLayer);
        }

        void Update()
        {
            if (_target == null) return;

            _root.transform.position = _target.position;
            _root.transform.rotation = Quaternion.identity;

            HandleInput();
        }

        void HandleInput()
        {
            var mouse = Mouse.current;
            if (mouse == null || Cam == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
            {
                _dragStartMouse = mouse.position.ReadValue();
                _dragStartPos = _target.position;
                _dragStartRot = _target.rotation;

                var ray = Cam.ScreenPointToRay(_dragStartMouse);
                if (Physics.Raycast(ray, out var hit, 100f, 1 << _gizmoLayer))
                {
                    _mode = ClassifyPart(hit.collider.name);

                    // если вращение запрещено — игнорируем клики по кольцам
                    if (!_allowRotation && IsRotateMode(_mode))
                        _mode = DragMode.None;

                    if (_mode != DragMode.None)
                    {
                        _dragAxis = GetAxis(_mode);
                        _dragPlane = new Plane(-Cam.transform.forward, hit.point);
                    }
                }
            }

            if (mouse.leftButton.wasReleasedThisFrame)
                _mode = DragMode.None;

            if (_mode == DragMode.None) return;

            if (IsMoveMode(_mode)) DoMove(mouse);
            else DoRotate(mouse);
        }

        void DoMove(Mouse mouse)
        {
            var ray = Cam.ScreenPointToRay(mouse.position.ReadValue());
            if (!_dragPlane.Raycast(ray, out float dist)) return;
            Vector3 currentPoint = ray.GetPoint(dist);

            var startRay = Cam.ScreenPointToRay(_dragStartMouse);
            if (!_dragPlane.Raycast(startRay, out float startDist)) return;
            Vector3 startPoint = startRay.GetPoint(startDist);

            Vector3 delta = currentPoint - startPoint;
            float alongAxis = Vector3.Dot(delta, _dragAxis);

            _target.position = _dragStartPos + _dragAxis * alongAxis;
        }

        void DoRotate(Mouse mouse)
        {
            float dx = mouse.position.ReadValue().x - _dragStartMouse.x;
            float angle = dx * 0.5f;
            _target.rotation = Quaternion.AngleAxis(angle, _dragAxis) * _dragStartRot;
        }

        // ---------- создание частей ----------

        void CreateArrow(string name, Vector3 dir, Material mat)
        {
            var shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shaft.name = name + "_shaft";
            shaft.transform.SetParent(_arrowsRoot.transform, false);
            shaft.transform.localScale = new Vector3(ArrowThickness, ArrowLength * 0.5f, ArrowThickness);
            shaft.transform.localRotation = Quaternion.FromToRotation(Vector3.up, dir);
            shaft.transform.localPosition = dir * (ArrowLength * 0.5f);
            shaft.GetComponent<Renderer>().sharedMaterial = mat;
            shaft.layer = _gizmoLayer;

            var tip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tip.name = name;
            tip.transform.SetParent(_arrowsRoot.transform, false);
            tip.transform.localScale = Vector3.one * (ArrowThickness * 2);
            tip.transform.localPosition = dir * ArrowLength;
            tip.GetComponent<Renderer>().sharedMaterial = mat;
            tip.layer = _gizmoLayer;
        }

        void CreateRing(string name, Vector3 axis, Material mat)
        {
            var ring = new GameObject(name);
            ring.transform.SetParent(_ringsRoot.transform, false);
            ring.layer = _gizmoLayer;

            int segments = 24;
            for (int i = 0; i < segments; i++)
            {
                var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                seg.name = name;
                seg.transform.SetParent(ring.transform, false);
                seg.GetComponent<Renderer>().sharedMaterial = mat;
                seg.layer = _gizmoLayer;

                float a1 = i * Mathf.PI * 2f / segments;
                float a2 = (i + 1) * Mathf.PI * 2f / segments;
                Vector3 p1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0) * RingRadius;
                Vector3 p2 = new Vector3(Mathf.Cos(a2), Mathf.Sin(a2), 0) * RingRadius;
                Vector3 mid = (p1 + p2) * 0.5f;
                Vector3 dir = (p2 - p1).normalized;

                seg.transform.localPosition = mid;
                seg.transform.localRotation = Quaternion.LookRotation(Vector3.forward, dir);
                seg.transform.localScale = new Vector3(RingThickness, (p2 - p1).magnitude, RingThickness);
            }

            ring.transform.localRotation = Quaternion.FromToRotation(Vector3.forward, axis);
        }



        DragMode ClassifyPart(string n)
        {
            if (n.StartsWith("ArrowX")) return DragMode.MoveX;
            if (n.StartsWith("ArrowY")) return DragMode.MoveY;
            if (n.StartsWith("ArrowZ")) return DragMode.MoveZ;
            if (n.StartsWith("RingX"))  return DragMode.RotX;
            if (n.StartsWith("RingY"))  return DragMode.RotY;
            if (n.StartsWith("RingZ"))  return DragMode.RotZ;
            return DragMode.None;
        }

        Vector3 GetAxis(DragMode m)
        {
            switch (m)
            {
                case DragMode.MoveX: return Vector3.right;
                case DragMode.MoveY: return Vector3.up;
                case DragMode.MoveZ: return Vector3.forward;
                case DragMode.RotX:  return Vector3.right;
                case DragMode.RotY:  return Vector3.up;
                case DragMode.RotZ:  return Vector3.forward;
            }
            return Vector3.up;
        }

        bool IsMoveMode(DragMode m) =>
            m == DragMode.MoveX || m == DragMode.MoveY || m == DragMode.MoveZ;

        bool IsRotateMode(DragMode m) =>
            m == DragMode.RotX || m == DragMode.RotY || m == DragMode.RotZ;
    }
}