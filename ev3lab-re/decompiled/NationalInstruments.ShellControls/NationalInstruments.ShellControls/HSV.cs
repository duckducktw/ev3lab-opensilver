using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "HSV", Justification = "HSV is an acronym")]
public struct HSV
{
	private double _hue;

	private double _saturation;

	private double _value;

	public double Hue
	{
		get
		{
			return _hue;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (value > 360.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_hue = value;
		}
	}

	public double Saturation
	{
		get
		{
			return _saturation;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (value > 1.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_saturation = value;
		}
	}

	public double Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (value > 1.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_value = value;
		}
	}

	private static HSV RGBToHSV(Color c)
	{
		double num = (int)c.R;
		double num2 = (int)c.G;
		double num3 = (int)c.B;
		double num4 = Math.Min(num, Math.Min(num2, num3));
		double num5 = Math.Max(num, Math.Max(num2, num3));
		double num6 = num5 - num4;
		double num7 = ((num5 != 0.0) ? (num6 / num5) : 0.0);
		double num8;
		if (num7 == 0.0)
		{
			num8 = 0.0;
		}
		else if (num == num5)
		{
			num8 = 60.0 * (num2 - num3) / num6;
		}
		else
		{
			num8 = ((num2 != num5) ? (240.0 + 60.0 * ((num - num2) / num6)) : (120.0 + 60.0 * ((num3 - num) / num6)));
		}
		if (num8 < 0.0)
		{
			num8 += 360.0;
		}
		return new HSV(num8, num7, num5 / 255.0);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "c", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "RGB", Justification = "RGBisanacronym")]
	public static HSV FromRGB(Color c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return RGBToHSV(c);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "v", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "h", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "TODO")]
	public HSV(double h, double s, double v)
	{
		h.Verify(h >= 0.0 && h <= 360.0, ExceptionGenerator.ArgumentOutOfRange, "h");
		h.Verify(s >= 0.0 && s <= 1.0, ExceptionGenerator.ArgumentOutOfRange, "s");
		h.Verify(v >= 0.0 && v <= 1.0, ExceptionGenerator.ArgumentOutOfRange, "v");
		_hue = h;
		_saturation = s;
		_value = v;
	}

	public bool Equals(HSV that)
	{
		if (Hue == that.Hue && Saturation == that.Saturation)
		{
			return Value == that.Value;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HSV)
		{
			return Equals((HSV)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (_hue + _saturation + _value).GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static bool operator ==(HSV x, HSV y)
	{
		return x.Equals(y);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	public static bool operator !=(HSV x, HSV y)
	{
		return !x.Equals(y);
	}
}
