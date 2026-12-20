using System;
using System.Windows;

namespace NationalInstruments.Controls.LabVIEW.Design;

public static class MathUtilities
{
	public static double Distance(Point pt1, Point pt2)
	{
		return Math.Sqrt(Math.Pow(pt2.X - pt1.X, 2.0) + Math.Pow(pt2.Y - pt1.Y, 2.0));
	}

	public static double Pin(double proposed, double min, double max)
	{
		if (proposed < min)
		{
			return min;
		}
		if (proposed > max)
		{
			return max;
		}
		return proposed;
	}

	public static Point TopLeft(this Rect r)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(r.Left, r.Top);
	}
}
