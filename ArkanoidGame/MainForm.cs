using System;
using System.Drawing;
using System.Windows.Forms;
using ArkanoidGame.Classes;

namespace ArkanoidGame
{
    public partial class MainForm : Form
    {
        private const int BLOCK_ROWS = 5;
        private const int BLOCK_COLS = 10;
        private const int BLOCK_WIDTH = 80;
        private const int BLOCK_HEIGHT = 30;
        private const int PADDLE_Y = 550;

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

        public MainForm()
        {
            InitializeComponent();

            // Настройка PictureBox
            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black
            };
            this.Controls.Add(pictureBox);

            // Создаём буфер для рисования
            backBuffer = new Bitmap(800, 600);
            gfx = Graphics.FromImage(backBuffer);

            this.ClientSize = new Size(800, 600);

            pictureBox.MouseMove += OnMouseMove;
            this.KeyDown += OnKeyDown;

            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            InitializeGame();
        }

        private void InitializeGame()
        {
            paddle = new Paddle(400 - Paddle.Width / 2, PADDLE_Y);
            ball = new Ball(400, 300);

            blocks = new Block[BLOCK_ROWS, BLOCK_COLS];
            for (int row = 0; row < BLOCK_ROWS; row++)
            {
                for (int col = 0; col < BLOCK_COLS; col++)
                {
                    int x = col * BLOCK_WIDTH;
                    int y = row * BLOCK_HEIGHT + 50;
                    int health = 5 - row;
                    blocks[row, col] = new Block(x, y, health);
                }
            }

            activeBonuses = new System.Collections.Generic.List<Bonus>();
            gameOver = false;
            win = false;
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!gameOver && !win)
            {
                // Получаем координаты мыши относительно PictureBox
                int mouseX = e.X;

                // Платформа двигается по X мыши
                paddle.X = mouseX - Paddle.Width / 2;
                paddle.X = Math.Max(0, Math.Min(paddle.X, this.ClientSize.Width - Paddle.Width));
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (gameOver || win)
            {
                return;
            }

            ball.Move();

            // Стены
            if (ball.X <= Ball.Radius || ball.X >= this.ClientSize.Width - Ball.Radius)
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
            bool hit = false;
            for (int row = 0; row < BLOCK_ROWS && !hit; row++)
            {
                for (int col = 0; col < BLOCK_COLS && !hit; col++)
                {
                    Block block = blocks[row, col];
                    if (block != null && !block.IsDestroyed && ball.IsCollidingWith(block))
                    {
                        ball.BounceOff(block);
                        int oldHealth = block.Health;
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
            for (int i = activeBonuses.Count - 1; i >= 0; i--)
            {
                Bonus b = activeBonuses[i];
                b.Move();

                if (b.IsCollectedBy(paddle))
                {
                    ball.Damage++;
                    activeBonuses.RemoveAt(i);
                }
                else if (b.Y > this.ClientSize.Height)
                {
                    activeBonuses.RemoveAt(i);
                }
            }

            // Проверки
            if (ball.Y > this.ClientSize.Height)
            {
                gameOver = true;
            }
            win = IsWin();

            gfx.Clear(Color.Black);

            if (!gameOver && !win)
            {
                paddle.Draw(gfx);
                ball.Draw(gfx);
                for (int r = 0; r < BLOCK_ROWS; r++)
                {
                    for (int c = 0; c < BLOCK_COLS; c++)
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

            pictureBox.Image = (Bitmap)backBuffer.Clone();
        }

        private bool IsWin()
        {
            for (int r = 0; r < BLOCK_ROWS; r++)
            {
                for (int c = 0; c < BLOCK_COLS; c++)
                {
                    if (blocks[r, c] != null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private void DrawText(Graphics g, string text, Color color)
        {
            using (Font font = new Font("Arial", 24, FontStyle.Bold))
            using (Brush brush = new SolidBrush(color))
            {
                SizeF size = g.MeasureString(text, font);
                g.DrawString(text, font, brush, (this.ClientSize.Width - size.Width) / 2, this.ClientSize.Height / 2);
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if ((gameOver || win) && e.KeyCode == Keys.R)
            {
                InitializeGame();
            }
        }
    }
}
