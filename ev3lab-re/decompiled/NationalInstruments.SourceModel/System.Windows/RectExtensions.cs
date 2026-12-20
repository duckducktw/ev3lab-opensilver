using System.Diagnostics.CodeAnalysis;

namespace System.Windows;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public static class RectExtensions
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public static RectOrthogonalDistance GetNearestOrthogonalDistance(this Rect rect, Point p)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		double num = p.X - rect.Left;
		double num2 = p.Y - rect.Top;
		double num3 = p.X - rect.Right;
		double num4 = p.Y - rect.Bottom;
		double num5 = Math.Min(Math.Abs(num), Math.Abs(num3));
		double num6 = Math.Min(Math.Abs(num2), Math.Abs(num4));
		RelativePositionOfPointToRectangle relativePositionOfPointToRectangle = RelativePositionOfPointToRectangle.None;
		if (!rect.Contains(p))
		{
			relativePositionOfPointToRectangle = ((num <= 0.0) ? (relativePositionOfPointToRectangle | RelativePositionOfPointToRectangle.Left) : relativePositionOfPointToRectangle);
			relativePositionOfPointToRectangle = ((num3 >= 0.0) ? (relativePositionOfPointToRectangle | RelativePositionOfPointToRectangle.Right) : relativePositionOfPointToRectangle);
			relativePositionOfPointToRectangle = ((num2 <= 0.0) ? (relativePositionOfPointToRectangle | RelativePositionOfPointToRectangle.Top) : relativePositionOfPointToRectangle);
			relativePositionOfPointToRectangle = ((num4 >= 0.0) ? (relativePositionOfPointToRectangle | RelativePositionOfPointToRectangle.Bottom) : relativePositionOfPointToRectangle);
		}
		else if (num5 < num6)
		{
			relativePositionOfPointToRectangle = (RelativePositionOfPointToRectangle)((int)relativePositionOfPointToRectangle | ((Math.Abs(num) < Math.Abs(num3)) ? 1 : 2));
			num6 = 0.0;
		}
		else
		{
			relativePositionOfPointToRectangle = (RelativePositionOfPointToRectangle)((int)relativePositionOfPointToRectangle | ((Math.Abs(num2) < Math.Abs(num4)) ? 4 : 8));
			num5 = 0.0;
		}
		switch (relativePositionOfPointToRectangle)
		{
		case RelativePositionOfPointToRectangle.Left:
		case RelativePositionOfPointToRectangle.Right:
			return new RectOrthogonalDistance(num6, relativePositionOfPointToRectangle, num5);
		case RelativePositionOfPointToRectangle.Top:
		case RelativePositionOfPointToRectangle.Bottom:
			return new RectOrthogonalDistance(num5, relativePositionOfPointToRectangle, num6);
		default:
			if (num6 < num5)
			{
				return new RectOrthogonalDistance(num6, relativePositionOfPointToRectangle, num5);
			}
			return new RectOrthogonalDistance(num5, relativePositionOfPointToRectangle, num6);
		}
	}

	public static RectDifference Subtract(this Rect rect1, Rect rect2)
	{
		return new RectDifference(rect1.X - rect2.X, rect1.Y - rect2.Y, rect1.Width - rect2.Width, rect1.Height - rect2.Height);
	}
}
