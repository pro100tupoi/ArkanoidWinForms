using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkanoidGame.Classes
{
    /// <summary>
    /// Платформа
    /// </summary>
    public class Paddle
    {
        public static readonly int Width = 100;
        public static readonly int Height = 15;
        public int X, Y;

        public Paddle(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Draw(Graphics g)
        {
            using (Brush brush = new SolidBrush(Color.Cyan))
            {
                g.FillRectangle(brush, X, Y, Width, Height);
            }
        }
    }
}
