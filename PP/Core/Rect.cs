using System;
using System.Collections.Generic;
using System.Text;

namespace PP.Core
{
    public struct Rect
    {
        public float X, Y, W, H;

        public Rect(float x, float y, float w, float h)
        {
            X = x; Y = y; W = w; H = h;
        }

        public bool Contains(float mouseX, float mouseY)
        {
            return mouseX >= X && mouseX <= X + W && mouseY >= Y && mouseY <= Y + H;
        }
    }
}
