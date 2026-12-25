using System.Collections.Generic;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public struct RectInt
{
	public int Left { get; set; }

	public int Top { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public RectInt(int x, int y, int width = 0, int height = 0)
		: this(new PointInt(x, y), width, height)
	{
	}

	public RectInt(PointInt topLeft, int width = 0, int height = 0)
	{
		this = default;
		Left = topLeft.X;
		Top = topLeft.Y;
		Width = width;
		Height = height;
	}

	public bool Contains(PointInt point)
	{
		if (point.X >= Left && point.Y >= Top && point.X <= Left + Width)
		{
			return point.Y <= Top + Height;
		}
		return false;
	}

	public static RectInt BoundingBox(IEnumerable<PointInt> points)
	{
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		int num3 = 0;
		int num4 = 0;
		foreach (PointInt point in points)
		{
			if (point.X < num)
			{
				num = point.X;
			}
			if (point.X > num3)
			{
				num3 = point.X;
			}
			if (point.Y < num2)
			{
				num2 = point.Y;
			}
			if (point.Y > num4)
			{
				num4 = point.Y;
			}
		}
		return new RectInt(num, num2, num3 - num, num4 - num2);
	}
}
