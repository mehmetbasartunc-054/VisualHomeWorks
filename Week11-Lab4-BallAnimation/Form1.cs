namespace Week11_Lab4_BallAnimation;

public class Form1 : Form
{
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };
    private readonly Panel panelCanvas = new DoubleBufferedPanel { Dock = DockStyle.Fill, BackColor = Color.White };
    private readonly Button btnStart = new() { Name = "btnStart", Text = "Start", Left = 10, Top = 8, Width = 70 };
    private readonly Button btnStop = new() { Name = "btnStop", Text = "Stop", Left = 90, Top = 8, Width = 70, Enabled = false };
    private readonly TrackBar trkSpeed = new() { Name = "trkSpeed", Left = 200, Top = 4, Width = 200, Minimum = 1, Maximum = 20, Value = 5, TickFrequency = 2 };
    private readonly Label lblSpeed = new() { Name = "lblSpeed", Left = 410, Top = 14, Width = 120, Text = "Speed: 5" };

    private const int Diameter = 40;
    private float x = 50, y = 50;
    private float dx = 1, dy = 1;   // direction only (+1/-1); trkSpeed scales it

    public Form1()
    {
        Text = "Lab 4 - Bouncing Ball";
        ClientSize = new Size(700, 460);
        StartPosition = FormStartPosition.CenterScreen;
        var bar = new Panel { Dock = DockStyle.Top, Height = 42 };
        bar.Controls.AddRange(new Control[] { btnStart, btnStop, new Label { Text = "Speed:", Left = 165, Top = 14, Width = 40 }, trkSpeed, lblSpeed });
        Controls.Add(panelCanvas);
        Controls.Add(bar);

        panelCanvas.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.FillEllipse(Brushes.OrangeRed, x, y, Diameter, Diameter);
        };
        timer.Tick += timer_Tick;
        btnStart.Click += (s, e) => { timer.Start(); btnStart.Enabled = false; btnStop.Enabled = true; };
        btnStop.Click += (s, e) => { timer.Stop(); btnStart.Enabled = true; btnStop.Enabled = false; };
        trkSpeed.ValueChanged += (s, e) => lblSpeed.Text = $"Speed: {trkSpeed.Value}";
        FormClosing += (s, e) => timer.Stop();
    }

    private void timer_Tick(object? sender, EventArgs e)
    {
        // Update the position each tick.
        x += dx * trkSpeed.Value;
        y += dy * trkSpeed.Value;

        // Handle the window boundaries: clamp and reflect, so the ball never escapes (even after a resize).
        int maxX = Math.Max(0, panelCanvas.ClientSize.Width - Diameter);
        int maxY = Math.Max(0, panelCanvas.ClientSize.Height - Diameter);
        if (x <= 0) { x = 0; dx = 1; }
        else if (x >= maxX) { x = maxX; dx = -1; }
        if (y <= 0) { y = 0; dy = 1; }
        else if (y >= maxY) { y = maxY; dy = -1; }

        panelCanvas.Invalidate();
    }

    private sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; }
    }
}
