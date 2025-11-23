using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CG_Project
{
    internal class taboot
    {
        private Point3D[] vertices;
        private static readonly (int, int)[] edges = new (int, int)[]
        {
        // Body edges
        (0, 1), (1, 2), (2, 3), (3, 0), // Base rectangle
        (4, 5), (5, 6), (6, 7), (7, 4), // Roof rectangle

        // Connecting edges between base and roof
        (0, 4), (1, 5), (2, 6), (3, 7), // Pillars connecting base and roof
        (8, 9), (9, 10), (10, 11), (11, 8), // Roof edges (optional for slanted roof)
        (4, 8), (5, 9), (6, 10), (7, 11)  // Connecting base to slanted roof corners
        };

        public float RotationAngle { get; set; } = 0;

        public taboot()
        {
            // Initialize car vertices
            vertices = new Point3D[]
            {
            // Base (bottom rectangle)
            new Point3D(-50, -20, -70), // 0: Front-bottom-left
            new Point3D( 50, -20, -70), // 1: Front-bottom-right
            new Point3D( 50, -20,  70), // 2: Back-bottom-right
            new Point3D(-50, -20,  70), // 3: Back-bottom-left

            // Roof (top rectangle)
            new Point3D(-50,  20, -70), // 4: Front-top-left
            new Point3D( 50,  20, -70), // 5: Front-top-right
            new Point3D( 50,  20,  70), // 6: Back-top-right
            new Point3D(-50,  20,  70), // 7: Back-top-left

            // Slanted roof points (optional for realistic roof design)
            new Point3D(-30,  40, -50), // 8: Front-roof-left
            new Point3D( 30,  40, -50), // 9: Front-roof-right
            new Point3D( 30,  40,  50), // 10: Back-roof-right
            new Point3D(-30,  40,  50)  // 11: Back-roof-left
            };
        }

        public void Draw(Bitmap bitmap, int centerX, int centerY)
        {
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Blue);

                // Apply rotation
                Matrix3D rotation = Matrix3D.CreateRotationY(RotationAngle);
                Point3D[] transformedVertices = new Point3D[vertices.Length];
                for (int i = 0; i < vertices.Length; i++)
                {
                    transformedVertices[i] = rotation.Transform(vertices[i]);
                }

                // Project to 2D
                PointF[] projected = new PointF[transformedVertices.Length];
                for (int i = 0; i < transformedVertices.Length; i++)
                {
                    projected[i] = transformedVertices[i].Project(centerX, centerY, 500);
                }

                // Draw edges
                Pen edgePen = new Pen(Color.White, 2);
                foreach (var edge in edges)
                {
                    g.DrawLine(edgePen, projected[edge.Item1], projected[edge.Item2]);
                }

            }
        }


        // 3D Point structure
        private struct Point3D
        {
            public float X, Y, Z;

            public Point3D(float x, float y, float z)
            {
                X = x; Y = y; Z = z;
            }

            // Simple perspective projection
            public PointF Project(int centerX, int centerY, float distance)
            {
                float scale = distance / (distance - Z);
                return new PointF(
                    centerX + X * scale,
                    centerY - Y * scale
                );
            }
        }

        // 3D Rotation Matrix
        private struct Matrix3D
        {
            private readonly float[,] m;

            private Matrix3D(float[,] values) => m = values;

            public static Matrix3D CreateRotationY(float angle)
            {
                float radians = angle * (float)Math.PI / 180f;
                return new Matrix3D(new float[,]
                {
                { (float)Math.Cos(radians), 0, (float)Math.Sin(radians) },
                { 0, 1, 0 },
                { -(float)Math.Sin(radians), 0, (float)Math.Cos(radians) }
                });
            }

            public Point3D Transform(Point3D point)
            {
                return new Point3D(
                    m[0, 0] * point.X + m[0, 1] * point.Y + m[0, 2] * point.Z,
                    m[1, 0] * point.X + m[1, 1] * point.Y + m[1, 2] * point.Z,
                    m[2, 0] * point.X + m[2, 1] * point.Y + m[2, 2] * point.Z
                );
            }
        }
    }
}
