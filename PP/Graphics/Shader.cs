using OpenTK.Graphics.OpenGL4;
using System;

namespace PP.Graphics
{
    public class Shader
    {
        public int Handle;

        // Modified to take the CODE string, not the file path
        public Shader(string vertexShaderSource, string fragmentShaderSource)
        {
            // 1. Compile Vertex Shader
            int vertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShader, vertexShaderSource);
            GL.CompileShader(vertexShader);
            CheckShaderCompile(vertexShader);

            // 2. Compile Fragment Shader
            int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShader, fragmentShaderSource);
            GL.CompileShader(fragmentShader);
            CheckShaderCompile(fragmentShader);

            // 3. Link Program
            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, vertexShader);
            GL.AttachShader(Handle, fragmentShader);
            GL.LinkProgram(Handle);

            // 4. Cleanup (Shaders are linked now, individual objects not needed)
            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);
        }

        public void Use()
        {
            GL.UseProgram(Handle);
        }

        // Helper to set Uniforms (Variables sent from C# to GPU)
        public void SetMatrix4(string name, OpenTK.Mathematics.Matrix4 data)
        {
            int location = GL.GetUniformLocation(Handle, name);
            if (location != -1)
            {
                // CHANGED 'true' to 'false'
                GL.UniformMatrix4(location, false, ref data);
            }
        }

        // Error checking helper
        private void CheckShaderCompile(int shader)
        {
            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shader);
                Console.WriteLine($"ERROR::SHADER::COMPILATION_FAILED\n{infoLog}");
            }
        }
    }
}