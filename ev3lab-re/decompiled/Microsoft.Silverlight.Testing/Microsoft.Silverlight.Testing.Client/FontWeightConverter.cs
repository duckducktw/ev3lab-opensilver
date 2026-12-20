using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Microsoft.Silverlight.Testing.Client;

public sealed class FontWeightConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (bool)value;
		if (IsFontWeightInverted(parameter))
		{
			flag = !flag;
		}
		return flag ? FontWeights.Bold : FontWeights.Normal;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		bool flag = (int)(Visibility)value == 0;
		if (IsFontWeightInverted(parameter))
		{
			flag = !flag;
		}
		return flag;
	}

	private static FontWeight GetFontWeightMode(object parameter)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		FontWeight result = FontWeights.Bold;
		if (parameter != null)
		{
			if (parameter is FontWeight)
			{
				result = (FontWeight)parameter;
			}
			else
			{
				try
				{
					if (parameter is string)
					{
						string text = (string)parameter;
						if (text == "Normal")
						{
							result = FontWeights.Normal;
						}
					}
				}
				catch (FormatException innerException)
				{
					throw new FormatException("Invalid FontWeight specified as the ConverterParameter.  Use Bold or Normal.", innerException);
				}
			}
		}
		return result;
	}

	private static bool IsFontWeightInverted(object parameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetFontWeightMode(parameter) == FontWeights.Normal;
	}
}
