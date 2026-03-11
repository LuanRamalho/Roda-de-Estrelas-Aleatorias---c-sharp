using System;
using System.Drawing;
using System.Windows.Forms;

public partial class Form1 : Form
{
    public Form1()
    {
        this.Text = "Roda de Estrelas Coloridas";
        this.Width = 600;
        this.Height = 600;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.Black; // Fundo preto para destacar as cores
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        int numStars = 12; // Quantidade de estrelas na roda
        double radius = 180; // Raio da roda
        Point center = new Point(this.Width / 2, this.Height / 2);
        Random rand = new Random();

        for (int i = 0; i < numStars; i++)
        {
            // Calcula a posição de cada estrela no círculo
            double angle = i * Math.PI * 2 / numStars;
            int x = (int)(center.X + radius * Math.Cos(angle));
            int y = (int)(center.Y + radius * Math.Sin(angle));

            // Gera uma cor aleatória
            Color randomColor = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256));
            
            DrawStar(g, new Point(x, y), 20, 50, randomColor);
        }
    }

    private void DrawStar(Graphics g, Point center, int innerRadius, int outerRadius, Color color)
    {
        PointF[] points = new PointF[10];
        double angle = Math.PI / 5; // 36 graus para os 10 pontos da estrela

        for (int i = 0; i < 10; i++)
        {
            double r = (i % 2 == 0) ? outerRadius : innerRadius;
            double currentAngle = i * angle - Math.PI / 2;
            points[i] = new PointF(
                (float)(center.X + r * Math.Cos(currentAngle)),
                (float)(center.Y + r * Math.Sin(currentAngle))
            );
        }

        using (SolidBrush brush = new SolidBrush(color))
        {
            g.FillPolygon(brush, points);
        }
    }
}