using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenGLUtilities
{
    public static class ExtensionGL
    {
        public static string LoadShader(string filename, ShaderType type, int program, out int id)
        {
            id = GL.CreateShader(type);
            using (StreamReader sr = new StreamReader(filename))
                GL.ShaderSource(id, sr.ReadToEnd());
            GL.CompileShader(id);

            int compileStatus;
            GL.GetShader(id, ShaderParameter.CompileStatus, out compileStatus);
            string infoLog = GL.GetShaderInfoLog(id);

            if (compileStatus == 0)
            {
                GL.DeleteShader(id);
                id = 0;
                return string.IsNullOrWhiteSpace(infoLog)
                    ? $"Failed to compile {type} shader '{filename}'."
                    : infoLog;
            }

            GL.AttachShader(program, id);
            return infoLog;
        }


        public static float Radians(float deg)
        {
            return (float)((deg / 180) * Math.PI);
        }

        public static float Degree(float rad)
        {
            return (float)((rad / Math.PI) * 180);
        }
    }
}
