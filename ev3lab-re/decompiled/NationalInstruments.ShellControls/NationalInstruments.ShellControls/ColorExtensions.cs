using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public static class ColorExtensions
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "hsv", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "HSV", Justification = "HSVisanacronym")]
	public static Color FromHSV(HSV hsv, byte alpha)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		double num = hsv.Hue;
		if (num >= 360.0)
		{
			num = 0.0;
		}
		double saturation = hsv.Saturation;
		double value = hsv.Value;
		if (saturation == 0.0)
		{
			byte b = (byte)(value * 255.0);
			return Color.FromArgb(alpha, b, b, b);
		}
		double num2 = num / 60.0;
		int num3 = (int)Math.Floor(num2);
		double num4 = num2 - (double)num3;
		double num5 = value * (1.0 - saturation);
		double num6 = value * (1.0 - saturation * num4);
		double num7 = value * (1.0 - saturation * (1.0 - num4));
		double num8;
		double num9;
		double num10;
		switch (num3)
		{
		default:
			throw new ArgumentException("Impossible hue value");
		case 0:
			num8 = value;
			num9 = num7;
			num10 = num5;
			break;
		case 1:
			num8 = num6;
			num9 = value;
			num10 = num5;
			break;
		case 2:
			num8 = num5;
			num9 = value;
			num10 = num7;
			break;
		case 3:
			num8 = num5;
			num9 = num6;
			num10 = value;
			break;
		case 4:
			num8 = num7;
			num9 = num5;
			num10 = value;
			break;
		case 5:
			num8 = value;
			num9 = num5;
			num10 = num6;
			break;
		}
		return Color.FromArgb(alpha, (byte)(255.0 * num8), (byte)(255.0 * num9), (byte)(255.0 * num10));
	}
}
