using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Snake
{
    public partial class Form1 : Form
    {
        int cellSize = 20;
        int width = 20;
        int height = 20;
        int dx = 1;
        int dy = 0;

        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        List<Point> snake = new List<Point>();
        Point food;
        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.ClientSize = new Size(width * cellSize, height * cellSize);

            snake.Add(new Point(10, 10));
            SpawnFood();

            timer.Interval = 100;
            timer.Tick += Update;
            timer.Start();

            this.KeyDown += Input;
        }

        void Input(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up && dy == 0)
            {
                dx = 0; dy = -1;
            }
            else if (e.KeyCode == Keys.Down && dy == 0)
            {
                dx = 0; dy = 1;
            }
            else if (e.KeyCode == Keys.Left && dx == 0)
            {
                dx = -1; dy = 0;
            }
            else if (e.KeyCode == Keys.Right && dx == 0)
            {
                dx = 1; dy = 0;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            foreach (var s in snake)
                g.FillRectangle(Brushes.Green, s.X * cellSize, s.Y * cellSize, cellSize, cellSize);

            g.FillRectangle(Brushes.Red, food.X * cellSize, food.Y * cellSize, cellSize, cellSize);
        }

        void Update(object sender, EventArgs e)
        {
            Point head = snake[0];
            Point newHead = new Point(head.X + dx, head.Y + dy);

            if (newHead.X < 0 || newHead.Y < 0 ||
                newHead.X >= width || newHead.Y >= height ||
                snake.Contains(newHead))
            {
                timer.Stop();
                MessageBox.Show("Game Over");
                return;
            }

            snake.Insert(0, newHead);

            if (newHead == food)
                SpawnFood();
            else
                snake.RemoveAt(snake.Count - 1);

            Invalidate();
        }

        void SpawnFood()
        {
            while (true)
            {
                Point f = new Point(rand.Next(width), rand.Next(height));
                if (!snake.Contains(f))
                {
                    food = f;
                    break;
                }
            }
        }

    }
}
