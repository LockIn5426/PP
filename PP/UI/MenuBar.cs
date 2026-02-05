using OpenTK.Mathematics;
using PP.Core;
using PP.Graphics;

namespace PP.UI
{
    public class MenuBar
    {
        private float _height = 30;

        // Defined just like your Python code
        private Rect _importRect = new Rect(0, 0, 80, 30);
        private Rect _exportRect = new Rect(80, 0, 80, 30);
        private Rect _animRect = new Rect(160, 0, 100, 30);

        private string _activeDropdown = null;

        public bool HandleClick(float x, float y)
        {
            if (y <= _height)
            {
                if (_importRect.Contains(x, y)) { ToggleMenu("Import"); return true; }
                if (_exportRect.Contains(x, y)) { ToggleMenu("Export"); return true; }
                if (_animRect.Contains(x, y)) { ToggleMenu("Animation"); return true; }
            }

            if (_activeDropdown == "Import")
            {
                if (new Rect(0, 30, 200, 25).Contains(x, y)) { Console.WriteLine("Import Image Clicked"); _activeDropdown = null; return true; }
            }
            // ... Add logic for Export dropdown ...

            _activeDropdown = null;
            return false;
        }

        private void ToggleMenu(string name)
        {
            if (_activeDropdown == name) _activeDropdown = null;
            else _activeDropdown = name;
        }

        // --- UPDATED METHOD SIGNATURE ---
        public void Render(Renderer2D renderer, float windowWidth)
        {
            // Use windowWidth instead of 800
            renderer.DrawRect(0, 0, windowWidth, _height, new Color4((byte)45, (byte)45, (byte)45, (byte)255));

            Color4 inactiveColor = new Color4((byte)100, (byte)100, (byte)100, (byte)255);
            Color4 activeColor = new Color4((byte)140, (byte)140, (byte)180, (byte)255);

            renderer.DrawRect(_importRect, _activeDropdown == "Import" ? activeColor : inactiveColor);
            renderer.DrawRect(_exportRect, _activeDropdown == "Export" ? activeColor : inactiveColor);
            renderer.DrawRect(_animRect, _activeDropdown == "Animation" ? activeColor : inactiveColor);

            if (_activeDropdown == "Import")
            {
                renderer.DrawRect(0, 30, 200, 100, new Color4(60, 60, 60, 255));
                renderer.DrawRect(0, 30, 200, 25, new Color4(120, 120, 120, 255));
            }
        }
    }
}