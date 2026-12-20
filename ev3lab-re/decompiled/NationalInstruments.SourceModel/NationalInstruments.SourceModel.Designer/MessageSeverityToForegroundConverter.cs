using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class MessageSeverityToForegroundConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		MessageSeverity? messageSeverity = value as MessageSeverity?;
		if (messageSeverity.HasValue)
		{
			switch (messageSeverity)
			{
			case MessageSeverity.Information:
			case MessageSeverity.Warning:
				return Brushes.Black;
			case MessageSeverity.Error:
				return Brushes.White;
			}
		}
		return Brushes.Red;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
