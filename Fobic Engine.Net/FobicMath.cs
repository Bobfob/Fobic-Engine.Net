using SFML.Graphics;
using static Fobic_Engine.Net.FobicConfigContext;
using static Fobic_Engine.Net.FobicObjects;

namespace Fobic_Engine.Net
{
    internal class FobicMath
    {
        public class Vec2
        {
            public double x;
            public double y;

            public Vec2() { x = 0.0; y = 0.0; }
            public Vec2(double x) { this.x = x; y = x; }
            public Vec2(double x, double y) { this.x = x; this.y = y; }

            public static Vec2 operator+(Vec2 lhs, Vec2 rhs) => new(lhs.x + rhs.x, lhs.y + rhs.y);
            public static Vec2 operator-(Vec2 lhs) => new(-lhs.x, -lhs.y);
            public static Vec2 operator-(Vec2 lhs, Vec2 rhs) => new(lhs.x - rhs.x, lhs.y - rhs.y);
            public static Vec2 operator*(Vec2 lhs, double rhs) => new(lhs.x * rhs, lhs.y * rhs);
            public static Vec2 operator*(double lhs, Vec2 rhs) => new(lhs * rhs.x, lhs * rhs.y);
            public static Vec2 operator/(Vec2 lhs, double rhs) => new(lhs.x / rhs, lhs.y / rhs);

            public double Dot(Vec2 other) => x * other.x + y * other.y;
            public double Len() => Math.Sqrt(x * x + y * y);
            public double Cross(Vec2 other) => x * other.y - y * other.x;
            public double Angle() => Math.Atan2(x, y);

            public void Normalize()
            {
                double mag = Len();
                
                if (mag != 0.0)
                {
                    x /= mag; y /= mag;
                }

                else
                {
                    x = 0.0; y = 0.0;
                }
            }
            public Vec2 Normalized()
            {
                Vec2 copy = new(x, y);
                copy.Normalize();

                return copy;
            }
            public Vec2 Reflected(Vec2 normal) => this - normal * 2.0 * Dot(normal);

            public Vec2 ToScreen(uint width, uint height) => new((x + 1) * 0.5 * width, (y + 1) * 0.5 * height);

            public double Dist(Vec2 other) => (other - this).Len();

            public override string ToString() => $"Vec2({x}, {y})";
        }

        public class Vec3
        {
            public double x;
            public double y;
            public double z;

            public Vec3() { x = 0.0; y = 0.0; z = 0.0; }
            public Vec3(double x) { this.x = x; y = x; z = x; }
            public Vec3(double x, double y, double z) { this.x = x; this.y = y; this.z = z; }

            public static Vec3 operator+(Vec3 lhs, Vec3 rhs) => new(lhs.x + rhs.x, lhs.y + rhs.y, lhs.z + rhs.z);
            public static Vec3 operator-(Vec3 lhs) => new(-lhs.x, -lhs.y, -lhs.z);
            public static Vec3 operator-(Vec3 lhs, Vec3 rhs) => new(lhs.x - rhs.x, lhs.y - rhs.y, lhs.z - rhs.z);
            public static Vec3 operator*(Vec3 lhs, double rhs) => new(lhs.x * rhs, lhs.y * rhs, lhs.z * rhs);
            public static Vec3 operator*(double lhs, Vec3 rhs) => new(lhs * rhs.x, lhs * rhs.y, lhs * rhs.z);
            public static Vec3 operator/(Vec3 lhs, double rhs) => new(lhs.x / rhs, lhs.y / rhs, lhs.z / rhs);

            public double Dot(Vec3 other) => x * other.x + y * other.y + z * other.z;
            public double Len() => Math.Sqrt(x * x + y * y + z * z);
            public Vec3 Cross(Vec3 other) => new(
                    y * other.z - z * other.y,
                    z * other.x - x * other.z,
                    x * other.y - y * other.x
                );

            public void Normalize()
            {
                double mag = Len();

                if (mag != 0.0)
                {
                    x /= mag; y /= mag; z /= mag;
                }

                else
                {
                    x = 0.0; y = 0.0; z = 0.0;
                }
            }
            public Vec3 Normalized()
            {
                Vec3 copy = new(x, y, z);
                copy.Normalize();

                return copy;
            }
            public Vec3 Reflected(Vec3 normal) => this - normal * 2.0 * Dot(normal);

            public double Dist(Vec3 other) => (other - this).Len();

            public override string ToString() => $"Vec3({x}, {y}, {z})";
        }

        public class Vec4
        {
            public double x;
            public double y;
            public double z;
            public double w;

            public Vec4() { x = 0.0; y = 0.0; z = 0.0; w = 1.0; }
            public Vec4(double x) { this.x = x; y = x; z = x; w = 1.0; }
            public Vec4(double x, double y, double z, double w = 1.0) { this.x = x; this.y = y; this.z = z; this.w = w; }

            public static Vec4 operator+(Vec4 lhs, Vec4 rhs) => new(lhs.x + rhs.x, lhs.y + rhs.y, lhs.z + rhs.z, lhs.w + rhs.w);
            public static Vec4 operator+(Vec4 lhs, Vec3 rhs) => new(lhs.x + rhs.x, lhs.y + rhs.y, lhs.z + rhs.z, lhs.w);
            public static Vec4 operator-(Vec4 lhs) => new(-lhs.x, -lhs.y, -lhs.z, -lhs.w);
            public static Vec4 operator-(Vec4 lhs, Vec4 rhs) => new(lhs.x - rhs.x, lhs.y - rhs.y, lhs.z - rhs.z, lhs.w - rhs.w);
            public static Vec4 operator-(Vec4 lhs, Vec3 rhs) => new(lhs.x - rhs.x, lhs.y - rhs.y, lhs.z - rhs.z, lhs.w);
            public static Vec4 operator*(Vec4 lhs, double rhs) => new(lhs.x * rhs, lhs.y * rhs, lhs.z * rhs, lhs.w * rhs);
            public static Vec4 operator*(double lhs, Vec4 rhs) => new(lhs * rhs.x, lhs * rhs.y, lhs * rhs.z, lhs * rhs.w);
            public static Vec4 operator/(Vec4 lhs, double rhs) => new(lhs.x / rhs, lhs.y / rhs, lhs.z / rhs, lhs.w / rhs);

            public double Dot3D(Vec4 other) => x * other.x + y * other.y + z * other.z;
            public double Dot3D(Vec3 other) => x * other.x + y * other.y + z * other.z;
            public double Dot4D(Vec4 other) => x * other.x + y * other.y + z * other.z + w * other.w;
            public double Len3D() => Math.Sqrt(x * x + y * y + z * z);
            public double Len4D() => Math.Sqrt(x * x + y * z + z * z + w * w);
            public Vec4 Cross3D(Vec4 other) => new(
                    y * other.z - z * other.y,
                    z * other.x - x * other.z,
                    x * other.y - y * other.x
                );

            public void Normalize3D()
            {
                double mag = Len3D();

                if (mag != 0.0)
                {
                    x /= mag; y /= mag; z /= mag;
                }

                else
                {
                    x = 0.0; y = 0.0; z = 0.0;
                }
            }
            public void Normalize4D()
            {
                double mag = Len4D();

                if (mag != 0.0)
                {
                    x /= mag; y /= mag; z /= mag; w /= mag;
                }

                else
                {
                    x = 0.0; y = 0.0; z = 0.0; w = 0.0;
                }
            }
            public Vec4 Normalized3D()
            {
                Vec4 copy = new(x, y, z, w);
                copy.Normalize3D();

                return copy;
            }
            public Vec4 Normalized4D()
            {
                Vec4 copy = new(x, y, z, w);
                copy.Normalize4D();

                return copy;
            }
            public Vec4 Reflected3D(Vec4 normal) => this - normal * 2.0 * Dot3D(normal);
            public Vec4 Lerp(Vec4 end, double t) => this + (end - this) * t;

            public double Dist3D(Vec4 other) => (other - this).Len3D();
            public double Dist4D(Vec4 other) => (other - this).Len4D();

            public Vec4 ToScreen() => new((-x + 1) * 0.5 * WinWidth, (y + 1) * 0.5 * WinHeight, z, w);

            public override string ToString() => $"Vec4({x}, {y}, {z}, {w})";
        }

        public class Mat4x4
        {
            public double[,] data;

            public Mat4x4()
            {
                data = new double[4, 4] {
                    { 1, 0, 0, 0 },
                    { 0, 1, 0, 0 },
                    { 0, 0, 1, 0 },
                    { 0, 0, 0, 1 },
                };
            }
            public Mat4x4(double[,] data) { this.data = data; }

            public Vec4 Row0 { get => new(data[0, 0], data[0, 1], data[0, 2], data[0, 3]); }
            public Vec4 Row1 { get => new(data[1, 0], data[1, 1], data[1, 2], data[1, 3]); }
            public Vec4 Row2 { get => new(data[2, 0], data[2, 1], data[2, 2], data[2, 3]); }
            public Vec4 Row3 { get => new(data[3, 0], data[3, 1], data[3, 2], data[3, 3]); }

            public Vec4 Col0 { get => new(data[0, 0], data[1, 0], data[2, 0], data[3, 0]); }
            public Vec4 Col1 { get => new(data[0, 1], data[1, 1], data[2, 1], data[3, 1]); }
            public Vec4 Col2 { get => new(data[0, 2], data[1, 2], data[2, 2], data[3, 2]); }
            public Vec4 Col3 { get => new(data[0, 3], data[1, 3], data[2, 3], data[3, 3]); }

            public static Vec4 operator*(Mat4x4 lhs, Vec4 rhs)
            {
                return new(
                    rhs.Dot4D(lhs.Row0),
                    rhs.Dot4D(lhs.Row1),
                    rhs.Dot4D(lhs.Row2),
                    rhs.Dot4D(lhs.Row3)
                );
            }
            public static Vec4 operator*(Vec4 lhs, Mat4x4 rhs)
            {
                return new(
                    lhs.Dot4D(rhs.Col0),
                    lhs.Dot4D(rhs.Col1),
                    lhs.Dot4D(rhs.Col2),
                    lhs.Dot4D(rhs.Col3)
                );
            }
            public static Mat4x4 operator*(Mat4x4 lhs, Mat4x4 rhs)
            {
                Mat4x4 res = new();

                for (int i = 0; i < 4; i++)
                    for (int j = 0; j < 4; j++)
                        res.data[i, j] = lhs.data[i, 0] * rhs.data[0, j] + lhs.data[i, 1] * rhs.data[1, j] +
                                         lhs.data[i, 2] * rhs.data[2, j] + lhs.data[i, 3] * rhs.data[3, j];

                return res;
            }
            public double this[int i, int j]
            {
                get => data[i, j];
                set => data[i, j] = value;
            }

            public override string ToString() => $"Mat4x4({Row0}, {Row1}, {Row2}, {Row3})";

            public static Mat4x4 RotationX(double angle)
            {
                (double s, double c) = Math.SinCos(angle);

                return new Mat4x4(new double[4, 4] {
                    {  1,  0,  0,  0  },
                    {  0,  c,  s,  0  },
                    {  0, -s,  c,  0  },
                    {  0,  0,  0,  1  }
                });
            }

            public static Mat4x4 RotationY(double angle)
            {
                (double s, double c) = Math.SinCos(angle);

                return new Mat4x4(new double[4, 4] {
                    {  c,  0, -s,  0  },
                    {  0,  1,  0,  0  },
                    {  s,  0,  c,  0  },
                    {  0,  0,  0,  1  }
                });
            }

            public static Mat4x4 RotationZ(double angle)
            {
                (double s, double c) = Math.SinCos(angle);

                return new Mat4x4(new double[4, 4] {
                    {  c,  s,  0,  0  },
                    { -s,  c,  0,  0  },
                    {  0,  0,  1,  0  },
                    {  0,  0,  0,  1  }
                });
            }

            public static Mat4x4 Rotation(Vec3 rotation) => RotationX(rotation.x) * RotationY(rotation.y) * RotationZ(rotation.z);

            public static Mat4x4 Translation(Vec3 position)
            {
                return new Mat4x4(new double[4, 4] {
                    { 1,          0,          0,          0 },
                    { 0,          1,          0,          0 },
                    { 0,          0,          1,          0 },
                    { position.x, position.y, position.z, 1 }
                });
            }

            public static Mat4x4 Scale(Vec3 scale)
            {
                return new Mat4x4(new double[4, 4] {
                    { scale.x, 0, 0, 0 },
                    { 0, scale.y, 0, 0 },
                    { 0, 0, scale.z, 0 },
                    { 0, 0, 0, 1 }
                });
            }

            public static Mat4x4 World(Vec3 position, Vec3 rotation, Vec3 scale) => Scale(scale) * Rotation(rotation) * Translation(position);

            public static Mat4x4 LookAt(Vec3 eye, Vec3 target, Vec3 up)
            {
                Vec3 F = (target - eye).Normalized();
                Vec3 R = up.Cross(F);
                Vec3 U = F.Cross(R);

                return new Mat4x4(new double[4, 4] {
                    {  R.x,         U.x,         F.x,        0 },
                    {  R.y,         U.y,         F.y,        0 },
                    {  R.z,         U.z,         F.z,        0 },
                    { -eye.Dot(R), -eye.Dot(U), -eye.Dot(F), 1 }
                });
            }

            public static Mat4x4 Perspective(double fov_y, double aspect, double near_z, double far_z)
            {
                double fov_r = 1 / Math.Tan(fov_y * Math.PI / 360);
                double fov_ra = fov_r / aspect;
                double z1 = -(far_z + near_z) / (far_z - near_z);
                double z2 = -2 * far_z * near_z / (far_z - near_z);

                return new Mat4x4(new double[4, 4] {
                    { fov_ra, 0,     0,    0 },
                    { 0,      fov_r, 0,    0 },
                    { 0,      0,     z1,  -1 },
                    { 0,      0,     z2,   0 }
                });
            }
        }
    
        public static Vec4 PlaneIntersection(Vec4 v0, Vec4 v1, Vec4 plane, Vec4 plane_normal)
        {
            double plane_d = plane_normal.Dot3D(plane);
            double ad = plane_normal.Dot3D(v0);
            double bd = plane_normal.Dot3D(v1);
            double t = (plane_d - ad) / (bd - ad);

            return v0.Lerp(v1, t);
        }

        public static List<Triangle> ClipTriangle(Triangle triangle, Vec4 plane, Vec4 plane_normal)
        {
            List<Triangle> result = [];

            double dist(Vec4 v) => plane_normal.Dot3D(v) - plane_normal.Dot3D(plane);

            List<Vec4> inside = [];
            List<Vec4> outside = [];

            for (int i = 0; i < 3; i++)
            {
                if (dist(triangle.vertices[i]) >= 0)
                    inside.Add(triangle.vertices[i]);

                else
                    outside.Add(triangle.vertices[i]);
            }

            if (inside.Count == 0)
                return result;

            else if (inside.Count == 3)
                return [triangle];

            else if (inside.Count == 2 && outside.Count == 1)
            {
                Vec4 v00 = inside[0];
                Vec4 v01 = PlaneIntersection(inside[0], outside[0], plane, plane_normal);
                Vec4 v02 = PlaneIntersection(inside[1], outside[0], plane, plane_normal);

                Vec4 v10 = v02;
                Vec4 v11 = inside[1];
                Vec4 v12 = inside[0];

                return [
                    new(v00, v01, v02),
                    new(v10, v11, v12),
                ];
            }

            else if (inside.Count == 1 && outside.Count == 2)
            {
                Vec4 v0 = inside[0];
                Vec4 v1 = PlaneIntersection(inside[0], outside[0], plane, plane_normal);
                Vec4 v2 = PlaneIntersection(inside[0], outside[1], plane, plane_normal);

                return [
                    new(v0, v1, v2)
                ];
            }

            return result;
        }
        
        public static List<Triangle> ClipTriangleByPlanes(Triangle triangle, List<Tuple<Vec4, Vec4>> planes)
        {
            List<Triangle> clipped = [triangle];

            for (int plane = 0; plane < planes.Count; plane++)
            {
                List<Triangle> temp = [];

                foreach (Triangle t in clipped)
                    temp.AddRange(ClipTriangle(triangle, planes[plane].Item1, planes[plane].Item2));

                clipped = temp;
            }

            return clipped;
        }

        public static List<Tuple<double, double, Triangle>> ProjectTriangle(Triangle triangle, Transform3D transform, Camera camera)
        {
            List<Tuple<double, double, Triangle>> to_raster = [];

            // Loading matrices

            Mat4x4 world_matrix = Mat4x4.World(transform.position, transform.rotation, transform.scale);
            Mat4x4 view_matrix = camera.ViewMatrix;
            Mat4x4 projection_matrix = Mat4x4.Perspective(FOV, WinAspect, NearZ, FarZ);

            // Transforming to world space
            Vec4 v0 = triangle.V0 * world_matrix;
            Vec4 v1 = triangle.V1 * world_matrix;
            Vec4 v2 = triangle.V2 * world_matrix;

            Vec4 normal = Triangle.Normal(v0, v1, v2);
            double lightness = Math.Min(Math.Max(normal.Dot3D(camera.transform.basis.forward) * 0.5 + 0.5, 0.7), 1.0);

            if (!Triangle.IsInFront(v0, v1, v2, camera.transform.position))
                return to_raster;

            // Transforming to view space
            v0 *= view_matrix;
            v1 *= view_matrix;
            v2 *= view_matrix;

            // Clipping by depth
            List<Triangle> clipped_triangle = ClipTriangle(new(v0, v1, v2), new(0, 0, NearZ), new(0, 0, 1));

            foreach (Triangle t in clipped_triangle)
            {
                // Projecting to clip space
                Vec4 v0_p = t.V0 * projection_matrix;
                Vec4 v1_p = t.V1 * projection_matrix;
                Vec4 v2_p = t.V2 * projection_matrix;

                double avg_depth = (v0_p.z + v1_p.z + v2_p.z) / 3.0;

                // Perspective division and transforming to screen space
                v0_p = (v0_p / v0_p.w).ToScreen();
                v1_p = (v1_p / v1_p.w).ToScreen();
                v2_p = (v2_p / v2_p.w).ToScreen();

                // Clip by viewport
                List<Triangle> clipped_viewport = ClipTriangleByPlanes(
                    new(v0_p, v1_p, v2_p),
                    [
                        new(new( 0,             0,              0), new( 0,  1,  0)),
                        new(new( 0,             WinHeight - 1,  0), new( 0, -1,  0)),
                        new(new( 0,             0,              0), new( 1,  0,  0)),
                        new(new( WinWidth - 1,  0,              0), new(-1,  0,  0)),
                    ]
                );

                // Adding all triangles to the rendering query
                foreach (Triangle t_viewport in clipped_viewport)
                    to_raster.Add(new(avg_depth, lightness, t_viewport));
            }

            return to_raster;
        }

        public static List<Tuple<double, double, Triangle, Color>> ProjectMash(Mash mash, Camera camera)
        {
            List<Tuple<double, double, Triangle, Color>> to_raster = [];

            foreach (Triangle t in mash.triangles)
            {
                var projected_triangle = ProjectTriangle(t, mash.transform, camera);

                foreach (var t_p in projected_triangle)
                {
                    to_raster.Add(new(t_p.Item1, t_p.Item2, t_p.Item3, mash.color));
                }
            }

            return to_raster;
        }
    }
}
