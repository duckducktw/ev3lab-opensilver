using System;
using System.Windows;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public struct Vector2D(double x, double y) : IEquatable<Vector2D>
{
	private const double Epsilon = 0.0001;

	private double _x = x;

	private double _y = y;

	private double _length = double.NaN;

	public static readonly Vector2D XAxis = new Vector2D(1.0, 0.0);

	public static readonly Vector2D YXais = new Vector2D(0.0, 1.0);

	public double X => _x;

	public double Y => _y;

	public double Length
	{
		get
		{
			if (double.IsNaN(_length))
			{
				_length = Math.Sqrt(DotProduct(this));
			}
			return _length;
		}
	}

	public bool IsNormalized => Math.Abs(1.0 - Length) < 0.0001;

	public bool IsDegenerate => Math.Abs(0.0 - Length) < 0.0001;

	public static Vector2D CreateFromPoints(Point a, Point b)
	{
		return new Vector2D(a.X - b.X, a.Y - b.Y);
	}

	public Vector2D Normalize()
	{
		if (IsDegenerate)
		{
			return new Vector2D(0.0, 0.0);
		}
		if (IsNormalized)
		{
			return this;
		}
		return new Vector2D(X / Length, Y / Length);
	}

	public double DotProduct(Vector2D v)
	{
		return X * v.X + Y * v.Y;
	}

	public bool Equals(Vector2D other)
	{
		if (X == other.X)
		{
			return Y == other.Y;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return X.GetHashCode() ^ Y.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj is Vector2D)
		{
			return Equals((Vector2D)obj);
		}
		return false;
	}

	public static bool operator ==(Vector2D a, Vector2D b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(Vector2D a, Vector2D b)
	{
		return !a.Equals(b);
	}
}
