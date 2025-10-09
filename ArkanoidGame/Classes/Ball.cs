using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkanoidGame.Classes
{
    /// <summary>
    /// Мячик
    /// </summary>
    public class Ball
    {
        public static readonly int Radius = 10;
        public float X, Y;
        public float Dx = 4f, Dy = -4f;
        public int Damage = 1;

        public Ball(float x, float y)
        {
            X = x;
            Y = y;
        }

        public void Move()
        {
            X += Dx;
            Y += Dy;
        }

        public void Draw(Graphics g)
        {
            using (Brush brush = new SolidBrush(Color.White))
            {
                g.FillEllipse(brush, X - Radius, Y - Radius, Radius * 2, Radius * 2);
            }
        }

        public bool IsCollidingWith(Paddle paddle)
        {
            return Y + Radius >= paddle.Y &&
                   Y - Radius <= paddle.Y + Paddle.Height &&
                   X >= paddle.X &&
                   X <= paddle.X + Paddle.Width &&
                   Dy > 0;
        }

        public bool IsCollidingWith(Block block)
        {
            return X + Radius >= block.X &&
                   X - Radius <= block.X + Block.Width &&
                   Y + Radius >= block.Y &&
                   Y - Radius <= block.Y + Block.Height;
        }

        public void BounceOff(Paddle paddle)
        {
            Dy = -Dy;
            float hitPos = (X - (paddle.X + Paddle.Width / 2f)) / (Paddle.Width / 2f);
            Dx = hitPos * 6f;
        }

        public void BounceOff(Block block)
        {
            // Простой отскок по нормали
            if (Y < block.Y + Block.Height / 2)
            {
                Dy = -System.Math.Abs(Dy);
            }
            else if (Y > block.Y + Block.Height / 2)
            {
                Dy = System.Math.Abs(Dy);
            }
            if (X < block.X + Block.Width / 2)
            {
                Dx = -System.Math.Abs(Dx);
            }
            else
            {
                Dx = System.Math.Abs(Dx);
            }

        }
    }
}
