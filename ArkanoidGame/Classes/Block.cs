using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkanoidGame.Classes
{
    /// <summary>
    /// Блок
    /// </summary>
    public class Block
    {
        public static readonly int Width = 80;
        public static readonly int Height = 30;

        public int X, Y;
        public int Health;
        private Color[] levelColors = {
            Color.Green,      // health = 1
            Color.Yellow,     // health = 2
            Color.Orange,     // health = 3
            Color.Red,        // health = 4
            Color.SaddleBrown // health = 5
        };

        public Block(int x, int y, int healthLevel)
        {
            X = x;
            Y = y;
            Health = healthLevel;
        }

        public Color CurrentColor => Health > 0 && Health <= 5 ? levelColors[Health - 1] : Color.Black;

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0)
            {
                Health = 0;
            }
        }

        public bool IsDestroyed => Health <= 0;

        public void Draw(Graphics g)
        {
            using (Brush brush = new SolidBrush(CurrentColor))
            {
                g.FillRectangle(brush, X, Y, Width, Height);
            }
            using (Pen pen = new Pen(Color.White, 1))
            {
                g.DrawRectangle(pen, X, Y, Width, Height);
            }
        }
    }
}
