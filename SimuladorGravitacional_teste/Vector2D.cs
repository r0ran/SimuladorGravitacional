using System;

namespace SimuladorGravitacional
{
    // Vec2 com double (operações básicas)
    public struct Vector2D
    {
        public double X;
        public double Y;
        public Vector2D(double x, double y) { X = x; Y = y; }

        public double Length() => Math.Sqrt(X * X + Y * Y);
        public double LengthSquared() => X * X + Y * Y;
        public Vector2D Normalize()
        {
            double len = Length();
            if (len == 0) return new Vector2D(0, 0);
            return new Vector2D(X / len, Y / len);
        }

        public static Vector2D operator +(Vector2D a, Vector2D b) => new Vector2D(a.X + b.X, a.Y + b.Y);
        public static Vector2D operator -(Vector2D a, Vector2D b) => new Vector2D(a.X - b.X, a.Y - b.Y);
        public static Vector2D operator *(Vector2D a, double s) => new Vector2D(a.X * s, a.Y * s);
        public static Vector2D operator *(double s, Vector2D a) => new Vector2D(a.X * s, a.Y * s);
        public static Vector2D operator /(Vector2D a, double s) => new Vector2D(a.X / s, a.Y / s);

        public static double Dot(Vector2D a, Vector2D b) => a.X * b.X + a.Y * b.Y;
        public override string ToString() => $"{X};{Y}";
    }
}
