using System;
using System.Globalization;
using System.Windows.Data;
using Divelements.SandRibbon;

namespace NationalInstruments.ShellControls;

[ValueConversion(typeof(bool), typeof(ButtonSize))]
public class BooleanToRibbonSizeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return ButtonSize.Large;
		}
		bool? flag = value as bool?;
		if (flag.HasValue)
		{
			if (flag.Value)
			{
				return ButtonSize.Large;
			}
			return ButtonSize.Medium;
		}
		return ButtonSize.Large;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
