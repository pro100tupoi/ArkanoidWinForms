namespace ArkanoidGame.Classes
{
    /// <summary>
    /// Бонус игры
    /// </summary>
    public class Bonus
    {
        /// <summary>
        /// Позиция по оси X
        /// </summary>
        public float X;

        /// <summary>
        /// Позиция по оси Y
        /// </summary>
        public float Y;

        /// <summary>
        /// Скорость падения бонуса
        /// </summary>
        public readonly float Speed = 3f;

        /// <summary>
        /// Радиус бонуса
        /// </summary>
        public readonly int Radius = 8;

        private static readonly Brush brush = new SolidBrush(Color.Yellow);

        /// <summary>
        /// Конструктор бонуса
        /// </summary>
        /// <param name="x">Позиция по оси X</param>
        /// <param name="y">Позиция по оси Y</param>
        public Bonus(float x, float y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Обновляет позицию бонуса
        /// </summary>
        public void Move()
        {
            Y += Speed;
        }

        /// <summary>
        /// Проверяет, собран ли бонус платформой
        /// </summary>
        /// <param name="paddle">Платформа</param>
        /// <returns>true, если бонус собран, иначе false</returns>
        public bool IsCollectedBy(Paddle paddle)
        {
            return X >= paddle.X && X <= paddle.X + Paddle.Width &&
                   Y >= paddle.Y && Y <= paddle.Y + Paddle.Height;
        }

        /// <summary>
        /// Отрисовывает бонус на графике
        /// </summary>
        /// <param name="g">Graphics</param>
        public void Draw(Graphics g)
        {
            g.FillEllipse(brush, X - Radius, Y - Radius, Radius * 2, Radius * 2);
        }
    }
}
