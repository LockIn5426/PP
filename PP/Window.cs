using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using PP.Graphics;
using PP.Modes;
using PP.UI;

namespace PP
{
    public class Window : GameWindow
    {
        private Renderer2D _renderer;
        private MenuBar _menuBar;

        // State Management
        private IMode _currentMode;
        private DrawingMode _drawingMode;
        // private LayerMode _layerMode; (For later)

        public Window() : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = new Vector2i(800, 600), Title = "C# Voxel Editor" })
        { }

        protected override void OnLoad()
        {
            base.OnLoad();
            GL.ClearColor(0.1f, 0.1f, 0.1f, 1.0f);

            _renderer = new Renderer2D();
            _menuBar = new MenuBar();

            // Initialize Modes
            _drawingMode = new DrawingMode();

            // Start in Drawing Mode
            SwitchMode(_drawingMode);
        }

        public void SwitchMode(IMode newMode)
        {
            if (_currentMode != null) _currentMode.OnExit();
            _currentMode = newMode;
            _currentMode.OnEnter();
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            float mx = MousePosition.X;
            float my = MousePosition.Y;

            // 1. Check UI First (Blocks painting if clicked)
            bool handledByUI = _menuBar.HandleClick(mx, my);

            // 2. If UI didn't catch it, pass to Mode
            if (!handledByUI && e.Button == OpenTK.Windowing.GraphicsLibraryFramework.MouseButton.Left)
            {
                // We pass "True" for isMouseDown
                _currentMode.Update(mx, my, true);
            }
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            // Handle dragging (Mouse held down)
            if (MouseState.IsButtonDown(OpenTK.Windowing.GraphicsLibraryFramework.MouseButton.Left))
            {
                // We don't want to re-trigger UI clicks on drag, just canvas
                if (MousePosition.Y > 30) // Hardcoded menu height check for drag safety
                {
                    _currentMode.Update(MousePosition.X, MousePosition.Y, true);
                }
            }
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit); // Clear Depth too

            _renderer.Begin();

            // DISABLE DEPTH TEST FOR 2D DRAWING
            GL.Disable(EnableCap.DepthTest);

            _currentMode.Render(_renderer);
            _menuBar.Render(_renderer, ClientSize.X);

            _renderer.End(ClientSize.X, ClientSize.Y);

            // Re-enable for 3D later
            GL.Enable(EnableCap.DepthTest);

            SwapBuffers();
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            // Use ClientSize, not Size, to ensure 1:1 mapping
            GL.Viewport(0, 0, ClientSize.X, ClientSize.Y);
        }
    }
}