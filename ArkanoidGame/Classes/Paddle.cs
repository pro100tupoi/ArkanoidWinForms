namespace ArkanoidGame.Classes
{
    /// <summary>
    /// Платформа
    /// </summary>
    public class Paddle
    {
        /// <summary>
        /// Ширина платформы
        /// </summary>
        public static readonly int Width = 100;

        /// <summary>
        /// Высота платформы
        /// </summary>
        public static readonly int Height = 15;

        /// <summary>
        /// Позиция платформы по оси X
        /// </summary>
        public int X;

        /// <summary>
        /// Позиция платформы по оси Y
        /// </summary>
        public int Y;

        private static readonly Brush brush = new SolidBrush(Color.Cyan);

        /// <summary>
        /// Конструктор платформы
        /// </summary>
        /// <param name="x">Позиция по оси X</param>
        /// <param name="y">Позиция по оси Y</param>
        public Paddle(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Отрисовывает платформу на графике
        /// </summary>
        /// <param name="g">Graphics</param>
        public void Draw(Graphics g)
        {
            g.FillRectangle(brush, X, Y, Width, Height);
        }
    }
}
