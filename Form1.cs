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
