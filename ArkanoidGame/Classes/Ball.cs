using System.Drawing;

namespace ArkanoidGame.Classes
{
    /// <summary>
    /// Мячик
    /// </summary>
    public class Ball
    {
        /// <summary>
        /// Радиус мяча
        /// </summary>
        public static readonly int Radius = 10;

        /// <summary>
        /// Множитель угла отскока от платформы
        /// </summary>
        private const float BounceAngleMultiplier = 6f;

        /// <summary>
        /// Константа для деления ширины платформы (половина)
        /// </summary>
        private const float HalfMultiplier = 2f;

        /// <summary>
        /// Позиция мяча по оси X
        /// </summary>
        public float X;

        /// <summary>
        /// Позиция мяча по оси Y
        /// </summary>
        public float Y;

        /// <summary>
        /// Скорость по оси X
        /// </summary>
        public float Dx = 4f;

        /// <summary>
        /// Скорость по оси Y
        /// </summary>
        public float Dy = -4f;

        /// <summary>
        /// Урон, наносимый мячом
        /// </summary>
        public int Damage = 1;

        private static readonly Brush brush = new SolidBrush(Color.White);

        /// <summary>
        /// Конструктор мяча
        /// </summary>
        /// <param name="x">Позиция по оси X</param>
        /// <param name="y">Позиция по оси Y</param>
        public Ball(float x, float y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Обновляет позицию мяча
        /// </summary>
        public void Move()
        {
            X += Dx;
            Y += Dy;
        }

        /// <summary>
        /// Отрисовывает мяч на графике
        /// </summary>
        /// <param name="g">Graphics</param>
        public void Draw(Graphics g)
        {
            g.FillEllipse(brush, X - Radius, Y - Radius, Radius * 2, Radius * 2);
        }

        /// <summary>
        /// Проверяет столкновение с платформой
        /// </summary>
        /// <param name="paddle">Платформа</param>
        /// <returns>true, если произошло столкновение, иначе false</returns>
        public bool IsCollidingWith(Paddle paddle)
        {
            return Y + Radius >= paddle.Y &&
                   Y - Radius <= paddle.Y + Paddle.Height &&
                   X >= paddle.X &&
                   X <= paddle.X + Paddle.Width &&
                   Dy > 0;
        }

        /// <summary>
        /// Проверяет столкновение с блоком
        /// </summary>
        /// <param name="block">Блок</param>
        /// <returns>true, если произошло столкновение, иначе false</returns>
        public bool IsCollidingWith(Block block)
        {
            return X + Radius >= block.X &&
                   X - Radius <= block.X + Block.Width &&
                   Y + Radius >= block.Y &&
                   Y - Radius <= block.Y + Block.Height;
        }

        /// <summary>
        /// Отскакивает от платформы
        /// </summary>
        /// <param name="paddle">Платформа</param>
        public void BounceOff(Paddle paddle)
        {
            Dy = -Dy;
            float hitPos = (X - (paddle.X + Paddle.Width / HalfMultiplier)) / (Paddle.Width / HalfMultiplier);
            Dx = hitPos * BounceAngleMultiplier;
        }

        /// <summary>
        /// Отскакивает от блока
        /// </summary>
        /// <param name="block">Блок</param>
        public void BounceOff(Block block)
        {
            // Простой отскок по нормали
            if (Y < block.Y + Block.Height / HalfMultiplier)
            {
                Dy = -Math.Abs(Dy);
            }
            else if (Y > block.Y + Block.Height / HalfMultiplier)
            {
                Dy = Math.Abs(Dy);
            }
            if (X < block.X + Block.Width / HalfMultiplier)
            {
                Dx = -Math.Abs(Dx);
            }
            else
            {
                Dx = Math.Abs(Dx);
            }
        }
    }
}
