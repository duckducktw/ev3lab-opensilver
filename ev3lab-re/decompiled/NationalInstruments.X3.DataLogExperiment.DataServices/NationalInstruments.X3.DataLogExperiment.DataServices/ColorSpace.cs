using System;
using System.Windows.Media;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class ColorSpace
{
	private const byte _RGB_MIN = 0;

	private const byte _RGB_MAX = byte.MaxValue;

	public static HSV RgbToHsv(Color c)
	{
		HSV result = default;
		result.H = 0f;
		result.S = 0f;
		result.V = 0f;
		float num = (float)(int)c.R / 255f;
		float num2 = (float)(int)c.G / 255f;
		float num3 = (float)(int)c.B / 255f;
		float num4 = Min3(num, num2, num3);
		float v = Max3(num, num2, num3);
		result.V = v;
		if (result.V == 0f)
		{
			result.H = (result.S = 0f);
			return result;
		}
		num /= result.V;
		num2 /= result.V;
		num3 /= result.V;
		num4 = Min3(num, num2, num3);
		v = Max3(num, num2, num3);
		result.S = v - num4;
		if (result.S == 0f)
		{
			result.H = 0f;
			return result;
		}
		num = (num - num4) / result.S;
		num2 = (num2 - num4) / result.S;
		num3 = (num3 - num4) / result.S;
		num4 = Min3(num, num2, num3);
		v = Max3(num, num2, num3);
		if (v == num)
		{
			result.H = 0f + 60f * (num2 - num3);
			if (result.H < 0f)
			{
				result.H += 360f;
			}
		}
		else if (v == num2)
		{
			result.H = 120f + 60f * (num3 - num);
		}
		else if (v == num3)
		{
			result.H = 240f + 60f * (num - num2);
		}
		return result;
	}

	public static Color HsvToRgb(float h, float s, float v)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		h /= 360f;
		if (s > 0f)
		{
			if (h >= 1f)
			{
				h = 0f;
			}
			h = 6f * h;
			int num = (int)Math.Floor(h);
			byte b = (byte)Math.Round((double)(255f * v) * (1.0 - (double)s));
			byte b2 = (byte)Math.Round((double)(255f * v) * (1.0 - (double)(s * (h - (float)num))));
			byte b3 = (byte)Math.Round((double)(255f * v) * (1.0 - (double)s * (1.0 - (double)(h - (float)num))));
			byte b4 = (byte)Math.Round(255f * v);
			return num switch
			{
				0 => Color.FromArgb(byte.MaxValue, b4, b3, b), 
				1 => Color.FromArgb(byte.MaxValue, b2, b4, b), 
				2 => Color.FromArgb(byte.MaxValue, b, b4, b3), 
				3 => Color.FromArgb(byte.MaxValue, b, b2, b4), 
				4 => Color.FromArgb(byte.MaxValue, b3, b, b4), 
				5 => Color.FromArgb(byte.MaxValue, b4, b, b2), 
				_ => Color.FromArgb((byte)0, (byte)0, (byte)0, (byte)0), 
			};
		}
		byte b5 = (byte)(v * 255f);
		return Color.FromArgb(byte.MaxValue, b5, b5, b5);
	}

	public static string HexFromColor(Color c)
	{
		return string.Format("#{0}{1}{2}", c.R.ToString("X2"), c.G.ToString("X2"), c.B.ToString("X2"));
	}

	public static Color ColorFromHex(string hex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		byte b = Convert.ToByte(hex.Substring(1, 2), 16);
		byte b2 = Convert.ToByte(hex.Substring(3, 2), 16);
		byte b3 = Convert.ToByte(hex.Substring(5, 2), 16);
		return Color.FromArgb(byte.MaxValue, b, b2, b3);
	}

	public static Color GetContrastColor(Color c)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		byte b = (byte)(255 - c.R);
		byte b2 = (byte)(255 - c.G);
		byte b3 = (byte)(255 - c.B);
		byte b4 = (byte)((b + b2 + b3) / 3);
		return Color.FromArgb(byte.MaxValue, b4, b4, b4);
	}

	private static float Max3(float a, float b, float c)
	{
		if (!(b >= c))
		{
			if (!(a >= c))
			{
				return c;
			}
			return a;
		}
		if (!(a >= b))
		{
			return b;
		}
		return a;
	}

	private static float Min3(float a, float b, float c)
	{
		if (!(b <= c))
		{
			if (!(a <= c))
			{
				return c;
			}
			return a;
		}
		if (!(a <= b))
		{
			return b;
		}
		return a;
	}
}
