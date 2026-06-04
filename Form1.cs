using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace lab_23
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Invalidate();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            int w = pictureBox1.Width;
            int h = pictureBox1.Height;

            g.Clear(Color.White);

            Pen axisPen = new Pen(Color.Black, 2);

            g.DrawLine(axisPen, 0, h / 2, w, h / 2);
            g.DrawLine(axisPen, w / 2, 0, w / 2, h);

            double a, b;

            if (!double.TryParse(textBox1.Text, out a) ||
                !double.TryParse(textBox2.Text, out b))
            {
                return;
            }

            Pen curvePen = new Pen(Color.Red, 2);

            double scale = 20;

            PointF? prev = null;

            for (double t = -2; t <= 2; t += 0.01)
            {
                double x = a * Math.Cosh(t);
                double y = b * Math.Cosh(t);

                float sx = (float)(w / 2 + x * scale);
                float sy = (float)(h / 2 - y * scale);

                PointF p = new PointF(sx, sy);

                if (prev != null)
                    g.DrawLine(curvePen, prev.Value, p);

                prev = p;
            }
            g.DrawString("X", Font, Brushes.Black, w - 20, h / 2 + 5);
            g.DrawString("Y", Font, Brushes.Black, w / 2 + 5, 5);
        }
    }
}
