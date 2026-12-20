using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Microsoft.Silverlight.Testing.Client;

public sealed class BrushSelector : IValueConverter
{
	public Brush TrueBrush { get; set; }

	public Brush FalseBrush { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = true;
		if (value is bool)
		{
			flag = (bool)value;
		}
		if (!flag)
		{
			return FalseBrush;
		}
		return TrueBrush;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
