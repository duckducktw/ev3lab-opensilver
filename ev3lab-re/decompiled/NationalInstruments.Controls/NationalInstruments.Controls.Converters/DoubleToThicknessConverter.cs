using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

[ValueConversion(typeof(double), typeof(Thickness))]
public sealed class DoubleToThicknessConverter : IValueConverter
{
	public Thickness BaseThickness
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((object)targetType == typeof(Thickness))
		{
			return DoubleToThickness(value);
		}
		return ThicknessToDouble(value);
	}

	private object DoubleToThickness(object value)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		double num = double.NaN;
		if (value is double)
		{
			num = (double)value;
		}
		else if (value is double num2)
		{
			num = num2;
		}
		else if (value is int)
		{
			num = (int)value;
		}
		else if (value is int num3)
		{
			num = (double)num3;
		}
		if (!num.IsSpecialValue())
		{
			Thickness baseThickness = BaseThickness;
			double num4 = baseThickness.Left * num;
			Thickness baseThickness2 = BaseThickness;
			double num5 = baseThickness2.Top * num;
			Thickness baseThickness3 = BaseThickness;
			double num6 = baseThickness3.Right * num;
			Thickness baseThickness4 = BaseThickness;
			return (object)new Thickness(num4, num5, num6, baseThickness4.Bottom * num);
		}
		return DependencyProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((object)targetType == typeof(Thickness))
		{
			return DoubleToThickness(value);
		}
		return ThicknessToDouble(value);
	}

	private static object ThicknessToDouble(object value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		Thickness val = (Thickness)value;
		if (val.Left > num)
		{
			num = val.Left;
		}
		if (val.Right > num)
		{
			num = val.Right;
		}
		if (val.Top > num)
		{
			num = val.Top;
		}
		if (val.Bottom > num)
		{
			num = val.Bottom;
		}
		return num;
	}
}
