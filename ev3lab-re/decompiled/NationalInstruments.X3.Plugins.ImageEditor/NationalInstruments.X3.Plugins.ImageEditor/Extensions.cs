using System;
using System.Windows;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public static class Extensions
{
	public static double Distance(this Point p1, Point p2)
	{
		double num = p1.X - p2.X;
		double num2 = p1.Y - p2.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}
}
