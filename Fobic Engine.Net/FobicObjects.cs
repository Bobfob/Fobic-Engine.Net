using SFML.Graphics;
using SFML.System;
using SFML.Window;
using static Fobic_Engine.Net.FobicMath;

namespace Fobic_Engine.Net
{
    internal class FobicObjects
    {
        public class Basis3D(Vec3 forward, Vec3 up, Vec3 right)
        {
            public Vec3 forward = forward;
            public Vec3 up = up;
            public Vec3 right = right;

            public override string ToString() => $"Basis({forward}, {up}, {right})";
        }

        public class Transform3D
        {
            public Vec3 position;
            public Vec3 rotation;
            public Vec3 scale;
            public Basis3D basis;

            public Transform3D()
            {
                position = new();
                rotation = new();
                scale = new(1);

                basis = new(new(0, 0, 1), new(0, 1, 0), new(1, 0, 0));
            }
            public Transform3D(Vec3 position, Vec3 rotation, Vec3 scale)
            {
                this.position = position;
                this.rotation = rotation;
                this.scale = scale;

                basis = new(new(0, 0, 1), new(0, 1, 0), new(1, 0, 0));
            }
            public Transform3D(Vec3 position, Vec3 rotation, Vec3 scale, Basis3D basis)
            {
                this.position = position;
                this.rotation = rotation;
                this.scale = scale;

                this.basis = basis;
            }

            public override string ToString() => $"Transform3D({position}, {rotation}, {scale}, {basis})";
        }

        public class Triangle(Vec4 v0, Vec4 v1, Vec4 v2)
        {
            public Vec4[] vertices = [v0, v1, v2];

            public Vec4 V0
            {
                get => vertices[0];
                set => vertices[0] = value;
            }
            public Vec4 V1
            {
                get => vertices[1];
                set => vertices[1] = value;
            }
            public Vec4 V2
            {
                get => vertices[2];
                set => vertices[2] = value;
            }

            public static Vec4 Normal(Vec4 v0, Vec4 v1, Vec4 v2)
            {
                return (v2 - v0).Cross3D(v1 - v0).Normalized3D();
            }

            public static bool IsInFront(Vec4 v0, Vec4 v1, Vec4 v2, Vec3 camera_position)
            {
                return Normal(v0, v1, v2).Dot3D(v0 - camera_position) >= 0;
            }
        }

        public class Mash(List<Triangle> triangles)
        {
            public List<Triangle> triangles = triangles;
            public Transform3D transform = new();
            public Color color = Color.Green;

            public Mash(List<Triangle> triangles, Transform3D transform) : this(triangles)
            {
                this.transform = transform;
            }

            public static Mash LoadObj(string path)
            {
                using StreamReader stream = new(path);

                string? line;

                List<Vec4> vertices = [];
                List<Triangle> triangles = [];

                while ((line = stream.ReadLine()) != null)
                {
                    if (line == "") continue;

                    if (line[0] == 'v')
                    {
                        string[] values = line[2..].Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        vertices.Add(new Vec4(
                            Convert.ToDouble(values[0], new System.Globalization.CultureInfo("en-US")),
                            Convert.ToDouble(values[1], new System.Globalization.CultureInfo("en-US")),
                            Convert.ToDouble(values[2], new System.Globalization.CultureInfo("en-US"))
                        ));
                    }

                    else if (line[0] == 'f')
                    {
                        string[] values = line[2..].Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        triangles.Add(new Triangle(
                            vertices[Convert.ToInt32(values[0]) - 1],
                            vertices[Convert.ToInt32(values[1]) - 1],
                            vertices[Convert.ToInt32(values[2]) - 1]
                        ));
                    }
                }

                return new(triangles);
            }
        
            public static Mash CreatePyramid()
            {
                Vec4[] verts = [
                    new(1, -1, -1), new(-1, -1, -1),
                    new(1, -1, 1), new(-1, -1, 1),
                    new(0, 1, 0)
                ];

                return new Mash([
                    // Bottom
                    new(verts[2], verts[3], verts[0]),
                    new(verts[0], verts[3], verts[1]),

                    // Front
                    new(verts[0], verts[1], verts[4]),
                    
                    // Right
                    new(verts[2], verts[0], verts[4]),

                    // Back
                    new(verts[3], verts[2], verts[4]),

                    // Left
                    new(verts[1], verts[3], verts[4])
                ]);
            }
        
            public static Mash CreateSingleTriangle()
            {
                return new Mash([
                    new(new(-1, -1, 0), new(1, -1, 0), new(0, 1, 0))
                ]);
            }
        }
    
        public class Camera
        {
            public Transform3D transform;

            public Mat4x4 ViewMatrix
            {
                get => Mat4x4.LookAt(transform.position, transform.position + transform.basis.forward, transform.basis.up);
            }

            public Camera() { transform = new(); }
            public Camera(Transform3D transform) { this.transform = transform; UpdateUnits(); }

            public void Update(double delta_time, Vector2i mouse_rel)
            {
                if (mouse_rel.X != 0 || mouse_rel.Y != 0)
                {
                    transform.rotation.x += mouse_rel.Y * FobicConfigContext.MouseSens;
                    transform.rotation.y += mouse_rel.X * FobicConfigContext.MouseSens;

                    UpdateUnits();
                }

                HandleMovement(delta_time);
            }

            public void UpdateUnits()
            {
                transform.rotation.x = Math.Min(Math.Max(transform.rotation.x, -89.9 * Math.PI / 180), 89.9 * Math.PI / 180);
                transform.rotation.y %= 2 * Math.PI;
                transform.rotation.z %= 2 * Math.PI;

                transform.basis.forward.x =  Math.Cos(transform.rotation.x) * Math.Sin(transform.rotation.y);
                transform.basis.forward.y = -Math.Sin(transform.rotation.x);
                transform.basis.forward.z =  Math.Cos(transform.rotation.x) * Math.Cos(transform.rotation.y);

                transform.basis.right = new Vec3(0, 1, 0).Cross(transform.basis.forward).Normalized();
                transform.basis.up = transform.basis.forward.Cross(transform.basis.right);

                Vec3 new_right = (transform.basis.right * Math.Cos(transform.rotation.z) - transform.basis.up * Math.Sin(transform.rotation.z)).Normalized();
                Vec3 new_up    = (transform.basis.right * Math.Sin(transform.rotation.z) + transform.basis.up * Math.Cos(transform.rotation.z)).Normalized();

                transform.basis.right = new_right;
                transform.basis.up = new_up;
            }

            private void HandleMovement(double delta_time)
            {
                if (Keyboard.IsScancodePressed(Keyboard.Scancode.W))
                    transform.position += transform.basis.forward * delta_time;

                if (Keyboard.IsScancodePressed(Keyboard.Scancode.S))
                    transform.position -= transform.basis.forward * delta_time;

                if (Keyboard.IsScancodePressed(Keyboard.Scancode.A))
                    transform.position -= transform.basis.right * delta_time;

                if (Keyboard.IsScancodePressed(Keyboard.Scancode.D))
                    transform.position += transform.basis.right * delta_time;

                if (Keyboard.IsScancodePressed(Keyboard.Scancode.Space))
                    transform.position.y += delta_time;

                if (Keyboard.IsScancodePressed(Keyboard.Scancode.LShift))
                    transform.position.y -= delta_time;
            }
        }
        
        public class Scene(List<Mash> mashes)
        {
            public List<Mash> mashes = mashes;
        }

        public static void DrawTriangle(ref RenderWindow window, Triangle triangle, double lightness, Color color)
        {
            VertexArray vao = new(PrimitiveType.Triangles, 3);

            Vertex v0 = vao[0];
            Vertex v1 = vao[1];
            Vertex v2 = vao[2];

            v0.Position = new((float)triangle.V0.x, (float)triangle.V0.y);
            v0.Color = new((byte)(color.R * lightness), (byte)(color.G * lightness), (byte)(color.B * lightness));

            v1.Position = new((float)triangle.V1.x, (float)triangle.V1.y);
            v1.Color = new((byte)(color.R * lightness), (byte)(color.G * lightness), (byte)(color.B * lightness));

            v2.Position = new((float)triangle.V2.x, (float)triangle.V2.y);
            v2.Color = new((byte)(color.R * lightness), (byte)(color.G * lightness), (byte)(color.B * lightness));

            vao[0] = v0;
            vao[1] = v1;
            vao[2] = v2;

            window.Draw(vao);
        }

        public static int RenderScene(ref RenderWindow window, Scene scene, Camera camera)
        {
            List<Tuple<double, double, Triangle, Color>> to_raster = [];

            foreach (Mash mash in scene.mashes)
            {
                var projected_mash = ProjectMash(mash, camera);

                foreach (var mash_p in projected_mash)
                {
                    to_raster.Add(mash_p);
                }
            }

            to_raster.Sort((t0, t1) => t0.Item1.CompareTo(t1.Item1));

            foreach (var t in to_raster)
                DrawTriangle(ref window, t.Item3, t.Item2, t.Item4);

            return to_raster.Count;
        }
    }
}
