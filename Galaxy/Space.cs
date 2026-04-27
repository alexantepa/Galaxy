using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Galaxy
{
    public class Space
    {
        public List<Planet> planets = new List<Planet>();
        public const double G = 15.0;
        public double dt = 0.3;

        public void InitializeValues(int bodyCount, int width, int height)
        {
            planets.Clear();

            Random rand = new Random();
            for (int i = 0; i < bodyCount; i++)
            {
                int m = rand.Next(1, 10);
                int x = rand.Next(0, width);
                int y = rand.Next(0, height);
                double vx = rand.NextDouble() * 2 - 1;
                double vy = rand.NextDouble() * 2 - 1;

                Planet p = new Planet(m, x, y, vx, vy);
                int intensity = (int)(p.m * 40);

                p.color = Color.FromArgb(
                    Math.Min(255, intensity),
                    rand.Next(50, 200),
                    255 - Math.Min(255, intensity)
                );

                planets.Add(p);
            }

            foreach (var p in planets)
            {
                p.trail.Clear();
            }
        }

        public double Distance(Planet a, Planet b)
        {
            return Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));
        }

        public double ForceX(double d, double x1, double x2, double m1, double m2)
        {
            return G * m1 * m2 * (x2 - x1) / (d * d * d);
        }

        public double ForceY(double d, double y1, double y2, double m1, double m2)
        {
            return G * m1 * m2 * (y2 - y1) / (d * d * d);
        }

        public void CalculateForces()
        {
            foreach (var p in planets)
            {
                p.fx = 0;
                p.fy = 0;
            }
            for (int i = 0; i < planets.Count; i++)
            {
                for (int j = i + 1; j < planets.Count; j++)
                {
                    double d = Distance(planets[i], planets[j]);
                    if (d < 5) continue;
                    double fx = ForceX(d, planets[i].x, planets[j].x, planets[i].m, planets[j].m);
                    double fy = ForceY(d, planets[i].y, planets[j].y, planets[i].m, planets[j].m);
                    planets[i].fx += fx;
                    planets[i].fy += fy;
                    planets[j].fx -= fx;
                    planets[j].fy -= fy;
                }
            }
        }

        public void UpdatePositions(int width, int height)
        {
            foreach (var b in planets)
            {
                double ax = b.fx / b.m;
                double ay = b.fy / b.m;

                b.vx += ax * dt;
                b.vy += ay * dt;

                b.x += b.vx * dt;
                b.y += b.vy * dt;

                int r = Math.Max(7, (int)(b.m * 3.5));

                double bounce = 0.9;

                if (b.x - r < 0)
                {
                    b.x = r;
                    b.vx = -b.vx * bounce;
                }

                else if (b.x + r > width)
                {
                    b.x = width - r;
                    b.vx = -b.vx * bounce;
                }

                if (b.y - r < 0)
                {
                    b.y = r;
                    b.vy = -b.vy * bounce;
                }

                else if (b.y + r > height)
                {
                    b.y = height - r;
                    b.vy = -b.vy * bounce;
                }
            }
        }

        public void HandleCollisions()
        {
            for (int i = 0; i < planets.Count; i++)
            {
                for (int j = i + 1; j < planets.Count; j++)
                {
                    var p1 = planets[i];
                    var p2 = planets[j];

                    double dx = p1.x - p2.x;
                    double dy = p1.y - p2.y;
                    double distance = Math.Sqrt(dx * dx + dy * dy);

                    int r1 = Math.Max(7, (int)(p1.m * 3.5));
                    int r2 = Math.Max(7, (int)(p2.m * 3.5));

                    if (distance < r1 + r2)
                    {
                        planets.RemoveAt(j);
                        planets.RemoveAt(i);

                        i--;
                        //break;
                        //p1.m += p2.m; // увеличиваем массу
                        //planets.RemoveAt(j);
                    }
                }
            }
        }

        public void UpdateValuesFromSettings(List<double> M, List<double> X, List<double> Y,
                                             List<double> Vx, List<double> Vy)
        {
            for (int i = 0; i < planets.Count; i++)
            {
                planets[i].m = M[i];
                planets[i].x = X[i];
                planets[i].y = Y[i];
                planets[i].vx = Vx[i];
                planets[i].vy = Vy[i];
                planets[i].trail.Clear();
            }
        }



    }
}
