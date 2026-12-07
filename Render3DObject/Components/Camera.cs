using System;
using OpenTK;

namespace Render3DObject.Components
{
    public class Camera
    {
        public Vector3 Position = new Vector3(0, 0, 3.0f);
        public EulerAngles Orientation = new EulerAngles(0, (float)Math.PI, 0);
        public float MoveSpeed = 0.01f;
        public float MouseSensitivity = 0.001f;

        public Matrix4 GetViewMatrix()
        {
            var lookat = Orientation.UnityDirection();
            return Matrix4.LookAt(Position, Position + lookat, Vector3.UnitY);
        }

        public void Move(float x, float y, float z, float deltaTime = 1.0f / 60.0f)
        {
            var offset = Vector3.Zero;
            var forward = Orientation.UnityDirection();
            var right = Vector3.Cross(forward, Vector3.UnitY);
            if (right.LengthSquared > 1e-12f)
                right.Normalize();

            offset += x * right;
            offset += y * forward;
            offset.Y += z;

            if (offset.LengthSquared > 1e-12f)
            {
                offset.Normalize();
                Position += offset * MoveSpeed * (deltaTime * 60.0f);
            }
        }

        public void AddRotation(float x = 0, float y = 0)
        {
            var yaw  = x * MouseSensitivity;
            var pitch = y * MouseSensitivity;

            Orientation.Yaw = (Orientation.Yaw + yaw) % ((float)Math.PI * 2.0f);
            Orientation.Pitch = Math.Max(
                Math.Min(Orientation.Pitch + pitch, 
                         (float)Math.PI / 2.0f - 0.1f),
                (float)-Math.PI / 2.0f + 0.1f);
        }

        public void ResetPosition()
        {
            Position = new Vector3(0, 0, 3.0f);
            Orientation = new EulerAngles(0, (float)Math.PI, 0);
        }

        static float radians(float deg)
        {
            return (float)((deg/180) * Math.PI);
        }
    }
}
