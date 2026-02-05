using OpenTK.Mathematics;
using PP.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using PP.Core;
using PP.Graphics;

namespace PP.Modes
{
    public class DrawingMode : IMode
    {
        // The 2D Canvas (X, Y) -> Color
        public Dictionary<Vector2i, Color4> PixelData = new Dictionary<Vector2i, Color4>();

        private int _gridSize = 25;
        private Color4 _currentColor = Color4.White;

        public void OnEnter()
        {
            Console.WriteLine("Entered Drawing Mode (2D)");
        }

        public void OnExit()
        {
            // THIS is where we will eventually convert pixels to 3D Voxels
            Console.WriteLine("Exiting Drawing Mode -> Generating Voxels...");
        }

        public void Update(float mouseX, float mouseY, bool isMouseDown)
        {
            // Calculate grid coordinate
            int gx = (int)(mouseX / _gridSize) * _gridSize;
            int gy = (int)(mouseY / _gridSize) * _gridSize;

            if (isMouseDown)
            {
                var key = new Vector2i(gx, gy);
                if (!PixelData.ContainsKey(key))
                {
                    PixelData[key] = _currentColor;
                }
            }
        }

        public void Render(Renderer2D renderer)
        {
            // Draw all painted pixels
            foreach (var pixel in PixelData)
            {
                renderer.DrawRect(pixel.Key.X, pixel.Key.Y, _gridSize, _gridSize, pixel.Value);
            }

            // Draw a ghost cursor (optional)
            // renderer.DrawRect(mouseX, mouseY, _gridSize, _gridSize, new Color4(1f, 1f, 1f, 0.2f));
        }
    }
}
