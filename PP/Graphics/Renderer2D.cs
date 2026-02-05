using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using PP.Core;
using PP.Graphics;

namespace PP.Graphics
{
    public class Renderer2D
    {
        private int _vao, _vbo;
        // Optimize: Use a pre-allocated array instead of a List to prevent lag
        private float[] _vertexArray;
        private int _vertexIndex = 0;
        private int _maxVertices = 10000; // Can draw ~1600 rectangles per batch

        private Shader _shader;

        public Renderer2D()
        {
            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();

            // Pre-allocate memory (Fixes Lag)
            _vertexArray = new float[_maxVertices * 6]; // 6 floats per vertex

            // --- SHADERS ---
            string vertSource = @"
                #version 330 core
                layout (location = 0) in vec3 aPosition;
                layout (location = 1) in vec3 aColor;
                out vec3 vertexColor;
                uniform mat4 projection;
                void main() {
                    // Simple Orthographic projection
                    gl_Position = projection * vec4(aPosition, 1.0); 
                    vertexColor = aColor;
                }";

            string fragSource = @"
                #version 330 core
                out vec4 FragColor;
                in vec3 vertexColor;
                void main() {
                    FragColor = vec4(vertexColor, 1.0);
                }";

            _shader = new Shader(vertSource, fragSource);

            // Initial Buffer Setup
            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            // Reserve memory on GPU once
            GL.BufferData(BufferTarget.ArrayBuffer, _vertexArray.Length * sizeof(float), IntPtr.Zero, BufferUsageHint.DynamicDraw);

            // Attributes
            int stride = 6 * sizeof(float);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);
        }

        public void Begin()
        {
            _vertexIndex = 0; // Reset pointer (don't clear list)
        }

        public void DrawRect(Rect r, Color4 color) => DrawRect(r.X, r.Y, r.W, r.H, color);

        public void DrawRect(float x, float y, float w, float h, Color4 c)
        {
            // Safety check
            if (_vertexIndex + 36 >= _vertexArray.Length) return;

            // Add 6 vertices (2 Triangles) manually
            AddVert(x, y, c); AddVert(x + w, y, c); AddVert(x, y + h, c);
            AddVert(x + w, y, c); AddVert(x + w, y + h, c); AddVert(x, y + h, c);
        }

        private void AddVert(float x, float y, Color4 c)
        {
            _vertexArray[_vertexIndex++] = x;
            _vertexArray[_vertexIndex++] = y;
            _vertexArray[_vertexIndex++] = 0.0f;
            _vertexArray[_vertexIndex++] = c.R;
            _vertexArray[_vertexIndex++] = c.G;
            _vertexArray[_vertexIndex++] = c.B;
        }

        public void End(int windowWidth, int windowHeight)
        {
            if (_vertexIndex == 0) return;

            // 1. Disable 3D checks (Fixes Invisible UI)
            GL.Disable(EnableCap.DepthTest);
            GL.Disable(EnableCap.CullFace);

            // 2. Upload only the used data (Fixes Lag)
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, _vertexIndex * sizeof(float), _vertexArray);

            // 3. Draw
            _shader.Use();
            // Map 0,0 to Top-Left
            var projection = Matrix4.CreateOrthographicOffCenter(0, windowWidth, windowHeight, 0, -1f, 1f);
            _shader.SetMatrix4("projection", projection);

            GL.BindVertexArray(_vao);
            GL.DrawArrays(PrimitiveType.Triangles, 0, _vertexIndex / 6);

            // 4. Restore state
            GL.Enable(EnableCap.DepthTest);
        }
    }
}