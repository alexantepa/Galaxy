namespace Galaxy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            timer.Interval = 1;
            timer.Tick += Timer_Tick;

            typeof(Panel)
        .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
        .SetValue(panel1, true, null);

            startBut.Click += buttStart_Click;
            stopBut.Click += buttStop_Click;

            panel1.Paint += panel1_Paint;
            wayOfFlying.CheckedChanged += wayOfFlying_CheckedChanged;
        }

        private void Panel1_Paint(object? sender, PaintEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            space.CalculateForces();
            space.UpdatePositions(panel1.Width, panel1.Height);

            //space.HandleCollisions();

            if (drawTrails)
            {
                foreach (var p in space.planets)
                {
                    p.trail.Add(new PointF((float)p.x, (float)p.y));

                    if (p.trail.Count > 300)
                        p.trail.RemoveAt(0);
                }
            }

            panel1.Invalidate();
        }

    }
}
