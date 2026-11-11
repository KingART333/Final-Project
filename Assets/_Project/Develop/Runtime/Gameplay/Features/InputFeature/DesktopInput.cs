using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class DesktopInput : IInputService
    {
        private const string HorizontalAxisName = "Horizontal";
        private const string VerticalAxisName = "Vertical";

        private const int ClickMouseButton = 0;

        private static readonly Plane GroundPlane = new Plane(Vector3.up, Vector3.zero);

        public bool IsEnabled { get; set; } = true;

        public Vector3 Direction
        {
            get
            {
                if (IsEnabled == false)
                    return Vector3.zero;

                return new Vector3(Input.GetAxisRaw(HorizontalAxisName), 0, Input.GetAxisRaw(VerticalAxisName));
            }
        }

        public bool IsClickDown
        {
            get
            {
                if (IsEnabled == false)
                    return false;

                return Input.GetMouseButtonDown(ClickMouseButton);
            }
        }

        public Vector3 ClickWorldPosition
        {
            get
            {
                Camera camera = Camera.main;

                if (camera == null)
                    return Vector3.zero;

                Ray ray = camera.ScreenPointToRay(Input.mousePosition);

                if (GroundPlane.Raycast(ray, out float distance))
                    return ray.GetPoint(distance);

                return Vector3.zero;
            }
        }
    }
}
