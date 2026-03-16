using UnityEngine;

namespace _Project.Scripts.Gameplay.World
{
    public class CameraBoundsService
    {
        private readonly Camera _camera;
        private readonly float _groundPlaneY;

        private readonly Vector3[] _corners = new Vector3[4];

        public CameraBoundsService(Camera camera, float groundPlaneY = 0f)
        {
            _camera = camera;
            _groundPlaneY = groundPlaneY;
        }

        public Bounds CurrentBounds { get; private set; }

        public Vector3 BottomLeft => _corners[0];
        public Vector3 BottomRight => _corners[1];
        public Vector3 TopRight => _corners[2];
        public Vector3 TopLeft => _corners[3];

        public void Recalculate()
        {
            var plane = new Plane(Vector3.up, new Vector3(0f, _groundPlaneY, 0f));

            TryGetViewportPlaneIntersection(new Vector3(0f, 0f, 0f), plane, out _corners[0]);
            TryGetViewportPlaneIntersection(new Vector3(1f, 0f, 0f), plane, out _corners[1]);
            TryGetViewportPlaneIntersection(new Vector3(1f, 1f, 0f), plane, out _corners[2]);
            TryGetViewportPlaneIntersection(new Vector3(0f, 1f, 0f), plane, out _corners[3]);

            var min = _corners[0];
            var max = _corners[0];

            for (int i = 1; i < _corners.Length; i++)
            {
                min = Vector3.Min(min, _corners[i]);
                max = Vector3.Max(max, _corners[i]);
            }

            var bounds = new Bounds();
            bounds.SetMinMax(min, max);
            CurrentBounds = bounds;
        }

        public bool Contains(Vector3 worldPosition)
        {
            return worldPosition.x >= CurrentBounds.min.x &&
                   worldPosition.x <= CurrentBounds.max.x &&
                   worldPosition.z >= CurrentBounds.min.z &&
                   worldPosition.z <= CurrentBounds.max.z;
        }

        public Vector3 ClampToBounds(Vector3 worldPosition)
        {
            return new Vector3(
                Mathf.Clamp(worldPosition.x, CurrentBounds.min.x, CurrentBounds.max.x),
                _groundPlaneY,
                Mathf.Clamp(worldPosition.z, CurrentBounds.min.z, CurrentBounds.max.z));
        }

        public Vector3 GetRandomPointInBounds()
        {
            return new Vector3(
                Random.Range(CurrentBounds.min.x, CurrentBounds.max.x),
                _groundPlaneY,
                Random.Range(CurrentBounds.min.z, CurrentBounds.max.z));
        }

        private bool TryGetViewportPlaneIntersection(Vector3 viewportPoint, Plane plane, out Vector3 intersection)
        {
            var ray = _camera.ViewportPointToRay(viewportPoint);

            if (plane.Raycast(ray, out var distance))
            {
                intersection = ray.GetPoint(distance);
                return true;
            }

            intersection = default;
            return false;
        }
    }
}
