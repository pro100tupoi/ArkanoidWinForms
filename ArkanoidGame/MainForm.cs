using System;
using System.Drawing;
using System.Windows.Forms;
using ArkanoidGame.Classes;

namespace ArkanoidGame
{
    /// <summary>
    /// Главная форма игры "Арканоид"
    /// </summary>
    public partial class MainForm : Form
    {
        private const int BlockRows = 5;
        private const int BlockCols = 10;
        private const int BlockWidth = 80;
        private const int BlockHeight = 30;
        private const int PaddleY = 550;

        // Константы для размеров окна
        private const int WindowWidth = 800;
        private const int WindowHeight = 600;

        // Константы для начальной позиции мяча
        private const int InitialBallX = 400;
        private const int InitialBallY = 300;

        // Константа для начальной позиции платформы
        private const int InitialPaddleX = 400;

        // Константа для интервала таймера
        private const int GameTimerInterval = 16;

        private Ball ball;
        private Paddle paddle;
        private Block[,] blocks;
        private System.Collections.Generic.List<Bonus> activeBonuses;
        private Random random = new Random();

        private bool gameOver = false;
        private bool win = false;

        // Для ручной отрисовки
        private PictureBox pictureBox;
        private Bitmap backBuffer;
        private Graphics gfx;

        // Кэшированные ресурсы
        private Font gameFont = new Font("Arial", 24, FontStyle.Bold);
        private Brush redBrush = new SolidBrush(Color.Red);
        private Brush limeGreenBrush = new SolidBrush(Color.LimeGreen);

        /// <summary>
        /// Конструктор формы
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // Настройка PictureBox
            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black
            };
            Controls.Add(pictureBox);

            // Создаём буфер для рисования
            backBuffer = new Bitmap(WindowWidth, WindowHeight);
            gfx = Graphics.FromImage(backBuffer);

            ClientSize = new Size(WindowWidth, WindowHeight);

            pictureBox.MouseMove += OnMouseMove;
            KeyDown += OnKeyDown;

            gameTimer.Interval = GameTimerInterval;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            InitializeGame();
        }

        /// <summary>
        /// Инициализирует игру: мяч, платформу, блоки
        /// </summary>
        private void InitializeGame()
        {
            paddle = new Paddle(InitialPaddleX - Paddle.Width / 2, PaddleY);
            ball = new Ball(InitialBallX, InitialBallY);

            blocks = new Block[BlockRows, BlockCols];
            for (var row = 0; row < BlockRows; row++)
            {
                for (var col = 0; col < BlockCols; col++)
                {
                    var x = col * BlockWidth;
                    var y = row * BlockHeight + 50;
                    var health = 5 - row;
                    blocks[row, col] = new Block(x, y, health);
                }
            }

            activeBonuses = new System.Collections.Generic.List<Bonus>();
            gameOver = false;
            win = false;
        }

        /// <summary>
        /// Обработчик перемещения мыши
        /// </summary>
        /// <param name="sender">Отправитель события</param>
        /// <param name="e">Аргументы события</param>
        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!gameOver && !win)
            {
                // Получаем координаты мыши относительно PictureBox
                var mouseX = e.X;

                // Платформа двигается по X мыши
                paddle.X = mouseX - Paddle.Width / 2;
                paddle.X = Math.Max(0, Math.Min(paddle.X, ClientSize.Width - Paddle.Width));
            }
        }

        /// <summary>
        /// Основной игровой цикл
        /// </summary>
        /// <param name="sender">Отправитель события</param>
        /// <param name="e">Аргументы события</param>
        private void GameLoop(object sender, EventArgs e)
        {
            if (gameOver || win)
            {
                return;
            }

            ball.Move();

            // Стены
            if (ball.X <= Ball.Radius || ball.X >= ClientSize.Width - Ball.Radius)
            {
                ball.Dx = -ball.Dx;
            }
            if (ball.Y <= Ball.Radius)
            {
                ball.Dy = -ball.Dy;
            }

            // Платформа
            if (ball.IsCollidingWith(paddle))
            {
                ball.BounceOff(paddle);
            }

            // Блоки
            var hit = false;
            for (var row = 0; row < BlockRows && !hit; row++)
            {
                for (var col = 0; col < BlockCols && !hit; col++)
                {
                    Block block = blocks[row, col];
                    if (block != null && !block.IsDestroyed && ball.IsCollidingWith(block))
                    {
                        ball.BounceOff(block);
                        var oldHealth = block.Health;
                        block.TakeDamage(ball.Damage);

                        if (oldHealth > 0 && block.IsDestroyed)
                        {
                            if (random.NextDouble() < 0.1)
                            {
                                activeBonuses.Add(new Bonus(block.X + Block.Width / 2, block.Y + Block.Height / 2));
                            }
                            blocks[row, col] = null;
                        }
                        hit = true;
                    }
                }
            }

            // Бонусы
            for (var i = activeBonuses.Count - 1; i >= 0; i--)
            {
                Bonus b = activeBonuses[i];
                b.Move();

                if (b.IsCollectedBy(paddle))
                {
                    ball.Damage++;
                    activeBonuses.RemoveAt(i);
                }
                else if (b.Y > ClientSize.Height)
                {
                    activeBonuses.RemoveAt(i);
                }
            }

            // Проверки
            if (ball.Y > ClientSize.Height)
            {
                gameOver = true;
            }
            win = IsWin();

            gfx.Clear(Color.Black);

            if (!gameOver && !win)
            {
                paddle.Draw(gfx);
                ball.Draw(gfx);
                for (var r = 0; r < BlockRows; r++)
                {
                    for (var c = 0; c < BlockCols; c++)
                    {
                        blocks[r, c]?.Draw(gfx);
                    }
                }
                foreach (var bonus in activeBonuses)
                {
                    bonus.Draw(gfx);
                }
            }

            if (gameOver)
            {
                DrawText(gfx, "Game Over! Press R to restart", Color.Red);
            }
            else if (win)
            {
                DrawText(gfx, $"You Win! Damage: {ball.Damage}. Press R to restart", Color.LimeGreen);
            }

            pictureBox.Image = backBuffer;
        }

        /// <summary>
        /// Проверяет, выиграл ли игрок
        /// </summary>
        /// <returns>true, если все блоки уничтожены, иначе false</returns>
        private bool IsWin()
        {
            for (var r = 0; r < BlockRows; r++)
            {
                for (var c = 0; c < BlockCols; c++)
                {
                    if (blocks[r, c] != null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Отрисовывает текст на графике
        /// </summary>
        /// <param name="g">Graphics</param>
        /// <param name="text">Текст для отображения</param>
        /// <param name="color">Цвет текста</param>
        private void DrawText(Graphics g, string text, Color color)
        {
            // Выбираем нужную кисть по цвету
            Brush brush = color == Color.Red ? redBrush : limeGreenBrush;

            SizeF size = g.MeasureString(text, gameFont);
            g.DrawString(text, gameFont, brush, (ClientSize.Width - size.Width) / 2, (ClientSize.Height - size.Height) / 2);
        }

        /// <summary>
        /// Обработчик нажатия клавиш
        /// </summary>
        /// <param name="sender">Отправитель события</param>
        /// <param name="e">Аргументы события</param>
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if ((gameOver || win) && e.KeyCode == Keys.R)
            {
                InitializeGame();
            }
        }
    }
}
