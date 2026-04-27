using System.Numerics;

namespace Galaxy
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            numberOfPlanet = new ComboBox();
            wayOfFlying = new CheckBox();
            startBut = new Button();
            stopBut = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Location = new Point(0, 62);
            panel1.Name = "panel1";
            panel1.Size = new Size(1192, 611);
            panel1.TabIndex = 0;
            // 
            // numberOfPlanet
            // 
            numberOfPlanet.DisplayMember = "1";
            numberOfPlanet.FormattingEnabled = true;
            numberOfPlanet.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            numberOfPlanet.Location = new Point(12, 12);
            numberOfPlanet.Name = "numberOfPlanet";
            numberOfPlanet.Size = new Size(151, 28);
            numberOfPlanet.TabIndex = 1;
            // 
            // wayOfFlying
            // 
            wayOfFlying.AutoSize = true;
            wayOfFlying.Location = new Point(245, 12);
            wayOfFlying.Name = "wayOfFlying";
            wayOfFlying.Size = new Size(112, 44);
            wayOfFlying.TabIndex = 2;
            wayOfFlying.Text = "Траектория\r\nдвижений";
            wayOfFlying.UseVisualStyleBackColor = true;
            // 
            // startBut
            // 
            startBut.Location = new Point(987, 11);
            startBut.Name = "startBut";
            startBut.Size = new Size(94, 29);
            startBut.TabIndex = 3;
            startBut.Text = "Старт";
            startBut.UseVisualStyleBackColor = true;
            // 
            // stopBut
            // 
            stopBut.Location = new Point(1087, 11);
            stopBut.Name = "stopBut";
            stopBut.Size = new Size(94, 29);
            stopBut.TabIndex = 4;
            stopBut.Text = "Стоп";
            stopBut.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1192, 669);
            Controls.Add(stopBut);
            Controls.Add(startBut);
            Controls.Add(wayOfFlying);
            Controls.Add(numberOfPlanet);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private ComboBox numberOfPlanet;
        private CheckBox wayOfFlying;
        private Button startBut;
        private Button stopBut;

        Space space = new Space();
        bool drawTrails = false;
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        public void DrawScene(Graphics g)
        {
            g.Clear(panel1.BackColor);

            foreach (var b in space.planets)
            {
                if (wayOfFlying.Checked && b.trail.Count > 1)
                {
                    using (var pen = new Pen(Color.FromArgb(80, b.color), 1.8f))
                        g.DrawLines(pen, b.trail.ToArray());
                }

                int r = Math.Max(7, (int)(b.m * 3.5));
                using (var brush = new SolidBrush(b.color))
                    g.FillEllipse(brush, (float)b.x - r, (float)b.y - r, r * 2, r * 2);

                using (var pen = new Pen(Color.WhiteSmoke, 1.5f))
                    g.DrawEllipse(pen, (float)b.x - r, (float)b.y - r, r * 2, r * 2);
            }
        }

        private void buttStart_Click(object sender, EventArgs e)
        {
            int count = int.Parse(numberOfPlanet.SelectedItem.ToString());

            space.InitializeValues(count, panel1.Width, panel1.Height);

            timer.Start();
        }

        private void buttStop_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            DrawScene(e.Graphics);
        }

        private void wayOfFlying_CheckedChanged(object sender, EventArgs e)
        {
            drawTrails = wayOfFlying.Checked;
        }


    }
}
