using System;
using OpenTK.Graphics.OpenGL4;

namespace Render3DObject.Components
{
    public class RenderObject : IDisposable
    {
        private bool _initialized;
        private readonly int _vertexArray;
        private readonly int _buffer;
        private readonly int _verticeCount;
        public RenderObject(Vertex[] vertices)
        {
            _verticeCount = vertices.Length;
            _vertexArray = GL.GenVertexArray();
            _buffer = GL.GenBuffer();

            GL.BindVertexArray(_vertexArray);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _buffer);
            GL.BufferData(
                BufferTarget.ArrayBuffer,
                Vertex.SIZE * vertices.Length,
                vertices,
                BufferUsageHint.StaticDraw);

            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(
                0,                      // attribute index, from the shader location = 0
                4,                      // size of attribute, vec4
                VertexAttribPointerType.Float,
                false,
                Vertex.SIZE,
                0);                     // offset for position

            GL.EnableVertexAttribArray(1);
            GL.VertexAttribPointer(
                1,                      // attribute index, from the shader location = 1
                4,                      // size of attribute, vec4
                VertexAttribPointerType.Float,
                false,
                Vertex.SIZE,
                16);                    // offset for color (after vec4 position)

            GL.BindVertexArray(0);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);

            _initialized = true;
        }

        public void Render()
        {
            GL.BindVertexArray(_vertexArray);
            GL.DrawArrays(PrimitiveType.Triangles, 0, _verticeCount);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_initialized)
                {
                    GL.DeleteVertexArray(_vertexArray);
                    GL.DeleteBuffer(_buffer);
                    _initialized = false;
                }
            }
        }
    }
}
