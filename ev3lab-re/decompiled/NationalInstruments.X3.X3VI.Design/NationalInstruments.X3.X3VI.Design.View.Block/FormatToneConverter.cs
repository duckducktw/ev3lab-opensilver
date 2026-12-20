using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class FormatToneConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string s && X3Serialization.TryParseSingle(s, out var result))
		{
			return string.Format(X3Localizer.CultureForNumericTypes, "{0:0.##}", new object[1] { result });
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
