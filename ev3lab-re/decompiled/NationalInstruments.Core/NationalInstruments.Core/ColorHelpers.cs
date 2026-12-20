using System;
using System.Reflection;
using System.Windows.Media;

namespace NationalInstruments.Core;

public static class ColorHelpers
{
	public static int ColorToInt32(Color color)
	{
		return (color.A << 24) | (color.R << 16) | (color.G << 8) | color.B;
	}

	public static SolidColorBrush ConvertStringToSolidColorBrush(string color)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		if (color.StartsWith("#", StringComparison.OrdinalIgnoreCase))
		{
			return ConvertHexStringToSolidColorBrush(color);
		}
		Type typeFromHandle = typeof(Brushes);
		if ((object)typeFromHandle.GetProperty(color) != null)
		{
			return (SolidColorBrush)typeFromHandle.InvokeMember(color, BindingFlags.GetProperty, null, null, null);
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
