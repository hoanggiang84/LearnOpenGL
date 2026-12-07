using OpenTK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenGLUtilities
{
    public class Camera
    {
        private Vector3 _position;
        public Vector3 Position
        {
            get { return _position; }
            set {
                _position = value;
                Reset();
            }
        }

        /// <summary>
        /// Always look at worldspace origin
        /// </summary>
        public Vector3 Target { get
            {
                return new Vector3();
            }
        } 

        public float MoveSpeed = 0.1f;
        public float MouseSensitivity = 0.0025f;
        public readonly Vector3 presetPosition;
        private Vector3 up;
        private Vector3 right;
        private Vector3 front;

        public Camera()
        {
            presetPosition = Vector3.Zero;
            Position = presetPosition;
        }

        public Camera(Vector3 position)
        {
            presetPosition = position;
            Position = presetPosition;
        }

        public Matrix4 GetViewMatrix()
        {
            if ((Position - Target).LengthSquared < 1e-12f)
            {
                return Matrix4.Identity;
            }
            return Matrix4.LookAt(Position, Target, up);
        }

        public void Reset()
        {
            var direction = Position - Target;
            if (direction.LengthSquared < 1e-12f)
            {
                front = Vector3.UnitZ;
                right = Vector3.UnitX;
                up = Vector3.UnitY;
                return;
            }

            front = Vector3.Normalize(direction);
            var worldUp = Vector3.UnitY;
            var cross = Vector3.Cross(worldUp, front);
            if (cross.LengthSquared < 1e-12f)
            {
                worldUp = Vector3.UnitZ;
                cross = Vector3.Cross(worldUp, front);
            }

            right = Vector3.Normalize(cross);
            up = Vector3.Normalize(Vector3.Cross(front, right));
        }
    }
}
