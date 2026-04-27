using System;
using System.Collections.Generic;
using System.Text;

namespace Galaxy
{
    public class Planet
    {
        public double m;
        public double x;
        public double y;
        public double vx;
        public double vy;
        public double fx;
        public double fy;

        public List<PointF> trail { get; set; } = new List<PointF>();
        public Color color {  get; set; }

        public Planet(double m, double x, double y, double vx, double vy)
        {
            this.m = m;
            this.x = x;
            this.y = y;
            this.vx = vx;
            this.vy = vy;
            fx = 0;
            fy = 0;
        }
    }
}
