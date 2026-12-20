using System;
using System.Reflection;
using System.Windows.Media;

namespace NationalInstruments.GuidedHelpFramework.Model;

public static class ColorHelper
{
	public static int ColorToARGB32(Color color)
	{
		double num = (double)(int)color.A / 255.0;
		return (color.A << 24) | ((byte)((double)(int)color.R * num) << 16) | ((byte)((double)(int)color.G * num) << 8) | (byte)((double)(int)color.B * num);
	}

	public static int ColorToInt32(Color color)
	{
		return (color.A << 24) | (color.R << 16) | (color.G << 8) | color.B;
	}

	public static SolidColorBrush ConvertStringToSolidColorBrush(string color)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		if (color.StartsWith("#", StringComparison.OrdinalIgnoreCase))
		{
			return ConvertHexStringToSolidColorBrush(color);
		}
		if (color.Length > 1)
		{
			string name = color.Substring(0, 1).ToUpperInvariant() + color.Substring(1).ToLowerInvariant();
			Type typeFromHandle = typeof(Brushes);
			if ((object)typeFromHandle.GetProperty(name) != null)
			{
				return (SolidColorBrush)typeFromHandle.InvokeMember(name, BindingFlags.GetProperty, null, null, null);
			}
			return Brushes.LimeGreen;
		}
		return Brushes.LimeGreen;
	}

	public static SolidColorBrush ConvertHexStringToSolidColorBrush(string hexColor)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		if ((hexColor.Length == 9 || hexColor.Length == 7) && hexColor[0] == '#')
		{
			hexColor = hexColor.Substring(1, hexColor.Length - 1);
		}
		if (hexColor.Length == 8)
		{
			return new SolidColorBrush(Color.FromArgb(Convert.ToByte(hexColor.Substring(0, 2), 16), Convert.ToByte(hexColor.Substring(2, 2), 16), Convert.ToByte(hexColor.Substring(4, 2), 16), Convert.ToByte(hexColor.Substring(6, 2), 16)));
		}
		if (hexColor.Length == 6)
		{
			return new SolidColorBrush(Color.FromArgb(byte.MaxValue, Convert.ToByte(hexColor.Substring(0, 2), 16), Convert.ToByte(hexColor.Substring(2, 2), 16), Convert.ToByte(hexColor.Substring(4, 2), 16)));
		}
		return Brushes.LimeGreen;
	}

	public static string ColorToWebHex(Color color)
	{
		return "#" + ((object)color/*cast due to constrained. prefix*/).ToString().Substring(3);
	}
}
