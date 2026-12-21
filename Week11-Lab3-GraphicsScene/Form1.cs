namespace Week11_Lab3_GraphicsScene;

public class Form1 : Form
{
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 20 };
    private readonly Panel panelScene = new DoubleBufferedPanel { Dock = DockStyle.Fill, BackColor = Color.LightSkyBlue };
    private int carX = -120;

    public Form1()
    {
        Text = "Lab 3 - Graphics Drawing";
        ClientSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(panelScene);
        panelScene.Paint += panelScene_Paint;
        timer.Tick += (s, e) =>
        {
            carX += 4;
            if (carX > panelScene.Width) carX = -120;   // wrap around
            panelScene.Invalidate();                    // request a repaint; Paint does the drawing
        };
        timer.Start();
        FormClosing += (s, e) => timer.Stop();          // stops cleanly
    }

    private void panelScene_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int w = panelScene.Width, h = panelScene.Height;
        int roadTop = h - 110;

        // Grass + road
        g.FillRectangle(Brushes.ForestGreen, 0, roadTop - 60, w, h);
        g.FillRectangle(Brushes.DimGray, 0, roadTop, w, 80);
        using (var dash = new Pen(Color.White, 4) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            g.DrawLine(dash, 0, roadTop + 40, w, roadTop + 40);

        // Sun
        g.FillEllipse(Brushes.Gold, w - 150, 30, 90, 90);
        using (var ray = new Pen(Color.Orange, 3))
            for (int i = 0; i < 12; i++)
            {
                double a = i * Math.PI / 6;
                float cx = w - 105, cy = 75;
                g.DrawLine(ray, cx + (float)Math.Cos(a) * 52, cy + (float)Math.Sin(a) * 52,
                                cx + (float)Math.Cos(a) * 72, cy + (float)Math.Sin(a) * 72);
            }

        // House
        int hx = 80, hy = roadTop - 190;
        g.FillRectangle(Brushes.Khaki, hx, hy + 70, 190, 130);
        g.FillPolygon(Brushes.Firebrick, new[] { new Point(hx - 15, hy + 70), new Point(hx + 95, hy), new Point(hx + 205, hy + 70) });
        g.FillRectangle(Brushes.SaddleBrown, hx + 75, hy + 130, 40, 70);
        g.FillRectangle(Brushes.LightCyan, hx + 20, hy + 100, 40, 40);
        g.FillRectangle(Brushes.LightCyan, hx + 130, hy + 100, 40, 40);
        g.DrawRectangle(Pens.Black, hx + 20, hy + 100, 40, 40);
        g.DrawRectangle(Pens.Black, hx + 130, hy + 100, 40, 40);

        // Tree
        int tx = 380, ty = roadTop - 150;
        g.FillRectangle(Brushes.Sienna, tx + 30, ty + 70, 25, 90);
        g.FillEllipse(Brushes.DarkGreen, tx, ty, 85, 85);
        g.FillEllipse(Brushes.DarkGreen, tx - 20, ty + 40, 80, 70);
        g.FillEllipse(Brushes.DarkGreen, tx + 30, ty + 40, 80, 70);

        // Car (moves along the road)
        int cy2 = roadTop + 8;
        g.FillRectangle(Brushes.RoyalBlue, carX, cy2 + 15, 110, 28);
        g.FillRectangle(Brushes.RoyalBlue, carX + 25, cy2, 60, 20);
        g.FillRectangle(Brushes.LightCyan, carX + 32, cy2 + 4, 20, 14);
        g.FillRectangle(Brushes.LightCyan, carX + 58, cy2 + 4, 20, 14);
        g.FillEllipse(Brushes.Black, carX + 15, cy2 + 33, 24, 24);
        g.FillEllipse(Brushes.Black, carX + 70, cy2 + 33, 24, 24);
        g.FillEllipse(Brushes.Silver, carX + 22, cy2 + 40, 10, 10);
        g.FillEllipse(Brushes.Silver, carX + 77, cy2 + 40, 10, 10);
    }

    private sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; }
    }
}
