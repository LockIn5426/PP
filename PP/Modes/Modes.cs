using PP.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace PP.Modes
{
    public interface IMode
    {
        void Update(float mouseX, float mouseY, bool isMouseDown);
        void Render(Renderer2D renderer);
        void OnEnter(); // Called when switching TO this mode
        void OnExit();  // Called when switching FROM this mode
    }
}
