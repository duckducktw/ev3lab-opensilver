using System;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.Internal;

internal static class MathUtility
{
	public const int DoublePrecisionDecimalDigits = 15;

	public static readonly Size InfiniteSize = new Size(double.PositiveInfinity, double.PositiveInfinity);

	public static readonly Thickness AutoThickness = new Thickness(double.NaN);

	public static readonly Matrix ZeroMatrix = new Matrix(0.0, 0.0, 0.0, 0.0, 0.0, 0.0);

	public static readonly Range<double> VisibleRelativeRange = new Range<double>(0.0, 1.0);

	public static void UseIfSmaller(this double value, ref double target)
	{
		if (value < target && !double.IsNegativeInfinity(value))
		{
			target = value;
		}
	}

	public static void UseIfLarger(this double value, ref double target)
	{
		if (value > target && !double.IsPositiveInfinity(value))
		{
			target = value;
		}
	}

	public static void UseIfSmaller(this int value, ref int target)
	{
		if (value < target)
		{
			target = value;
		}
	}

	public static void UseIfLarger(this int value, ref int target)
	{
		if (value > target)
		{
			target = value;
		}
	}

	public static double PositiveMagnitude(this double value)
	{
		if (!(value > 0.0))
		{
			return 0.0;
		}
		return value;
	}

	public static double NegativeMagnitude(this double value)
	{
		if (!(value < 0.0))
		{
			return 0.0;
		}
		return 0.0 - value;
	}

	public static bool AreClose(double a, double b)
	{
		if (a != b)
		{
			if (a >= b - 1E-07)
			{
				return a <= b + 1E-07;
			}
			return false;
		}
		return true;
	}

	public static bool IsVisible(Point relativePosition)
	{
		if (VisibleRelativeRange.Contains(relativePosition.X))
		{
			return VisibleRelativeRange.Contains(relativePosition.Y);
		}
		return false;
	}

	public static Matrix CreateRotationMatrix(double angle)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.PI * angle / 180.0;
		double num2 = Math.Sin(num);
		double num3 = Math.Cos(num);
		Matrix matrix = new Matrix(num3, num2, 0.0 - num2, num3, 0.0, 0.0);
		return Round(matrix);
	}

	public static Matrix Multiply(this Matrix matrix1, Matrix matrix2)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		return new Matrix(matrix1.M11 * matrix2.M11 + matrix1.M12 * matrix2.M21, matrix1.M11 * matrix2.M12 + matrix1.M12 * matrix2.M22, matrix1.M21 * matrix2.M11 + matrix1.M22 * matrix2.M21, matrix1.M21 * matrix2.M12 + matrix1.M22 * matrix2.M22, matrix1.OffsetX * matrix2.M11 + matrix1.OffsetY * matrix2.M21 + matrix2.OffsetX, matrix1.OffsetX * matrix2.M12 + matrix1.OffsetY * matrix2.M22 + matrix2.OffsetY);
	}

	public static Size Transform(this Matrix matrix, Size size)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = new Rect(default(Point), size);
		Rect val = matrix.Transform(rect);
		return new Size(val.Width, val.Height);
	}

	public static Rect Transform(this Matrix matrix, Rect rect)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		Point val = matrix.Transform(new Point(rect.Left, rect.Top));
		Point val2 = matrix.Transform(new Point(rect.Right, rect.Top));
		Point val3 = matrix.Transform(new Point(rect.Left, rect.Bottom));
		Point val4 = matrix.Transform(new Point(rect.Right, rect.Bottom));
		double num = Math.Min(val.X, Math.Min(val2.X, Math.Min(val3.X, val4.X)));
		double num2 = Math.Min(val.Y, Math.Min(val2.Y, Math.Min(val3.Y, val4.Y)));
		double num3 = Math.Max(val.X, Math.Max(val2.X, Math.Max(val3.X, val4.X)));
		double num4 = Math.Max(val.Y, Math.Max(val2.Y, Math.Max(val3.Y, val4.Y)));
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	public static bool Contains(this Rect rect, double x, double y)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return rect.Contains(new Point(x, y));
	}

	public static double PositiveModulus(this double value, double divisor)
	{
		double num = value % divisor;
		if (num < 0.0)
		{
			num += divisor;
		}
		return num;
	}

	public static double NearestModulus(this double value, double divisor)
	{
		double num = value % divisor;
		double num2 = num - (double)Math.Sign(value) * divisor;
		if (Math.Abs(num) > Math.Abs(num2))
		{
			num = num2;
		}
		return num;
	}

	private static Matrix Round(Matrix matrix)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		return new Matrix(Math.Round(matrix.M11, 15), Math.Round(matrix.M12, 15), Math.Round(matrix.M21, 15), Math.Round(matrix.M22, 15), matrix.OffsetX, matrix.OffsetY);
	}

	static MathUtility()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
	}
}
