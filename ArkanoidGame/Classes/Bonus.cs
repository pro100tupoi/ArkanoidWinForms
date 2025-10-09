using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkanoidGame.Classes
{
    /// <summary>
    /// Бонус игры
    /// </summary>
    public class Bonus
    {
        public float X, Y;
        public readonly float Speed = 3f;
        public readonly int Radius = 8;

        public Bonus(float x, float y)
        {
            X = x;
            Y = y;
        }

        public void Move()
        {
            Y += Speed;
        }

        public bool IsCollectedBy(Paddle paddle)
        {
            return X >= paddle.X && X <= paddle.X + Paddle.Width &&
                   Y >= paddle.Y && Y <= paddle.Y + Paddle.Height;
        }

        public void Draw(Graphics g)
        {
            using (Brush brush = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(brush, X - Radius, Y - Radius, Radius * 2, Radius * 2);
            }
        }
    }
}
