namespace ArkanoidGame.Classes
{
    /// <summary>
    /// Блок
    /// </summary>
    public class Block
    {
        /// <summary>
        /// Ширина блока
        /// </summary>
        public static readonly int Width = 80;

        /// <summary>
        /// Высота блока
        /// </summary>
        public static readonly int Height = 30;

        /// <summary>
        /// Позиция блока по оси X
        /// </summary>
        public int X;

        /// <summary>
        /// Позиция блока по оси Y
        /// </summary>
        public int Y;

        /// <summary>
        /// Текущее количество здоровья блока
        /// </summary>
        public int Health;

        private Color[] levelColors = {
            Color.Green,      // health = 1
            Color.Yellow,     // health = 2
            Color.Orange,     // health = 3
            Color.Red,        // health = 4
            Color.SaddleBrown // health = 5
        };

        private static readonly Brush[] brushes = {
            new SolidBrush(Color.Green),
            new SolidBrush(Color.Yellow),
            new SolidBrush(Color.Orange),
            new SolidBrush(Color.Red),
            new SolidBrush(Color.SaddleBrown)
        };

        private static readonly Pen borderPen = new Pen(Color.White, 1);

        /// <summary>
        /// Конструктор блока
        /// </summary>
        /// <param name="x">Позиция по оси X</param>
        /// <param name="y">Позиция по оси Y</param>
        /// <param name="healthLevel">Количество здоровья (1-5)</param>
        public Block(int x, int y, int healthLevel)
        {
            X = x;
            Y = y;
            Health = healthLevel;
        }

        /// <summary>
        /// Возвращает кисть, соответствующую текущему уровню здоровья
        /// </summary>
        public Brush CurrentBrush => Health > 0 && Health <= 5 ? brushes[Health - 1] : brushes[0];

        /// <summary>
        /// Наносит урон блоку
        /// </summary>
        /// <param name="damage">Количество урона</param>
        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0)
            {
                Health = 0;
            }
        }

        /// <summary>
        /// Возвращает true, если блок уничтожен
        /// </summary>
        public bool IsDestroyed => Health <= 0;

        /// <summary>
        /// Отрисовывает блок на графике
        /// </summary>
        /// <param name="g">Graphics</param>
        public void Draw(Graphics g)
        {
            g.FillRectangle(CurrentBrush, X, Y, Width, Height);
            g.DrawRectangle(borderPen, X, Y, Width, Height);
        }
    }
}
