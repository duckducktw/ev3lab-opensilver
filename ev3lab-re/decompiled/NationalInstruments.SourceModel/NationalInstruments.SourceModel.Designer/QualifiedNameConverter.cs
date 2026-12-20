using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Designer;

[ValueConversion(typeof(QualifiedName), typeof(string))]
public class QualifiedNameConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((object)targetType == typeof(string))
		{
			return QualifiedName.ToStringOrDefault((QualifiedName)value);
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return new QualifiedName(value as string);
	}
}
