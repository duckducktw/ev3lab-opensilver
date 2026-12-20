using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class DefinitionSelectorConverter : IValueConverter
{
	public Style RowStyle { get; set; }

	public Style ColumnStyle { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is RowDefinitionsPropertyViewModel)
		{
			return RowStyle;
		}
		if (value is ColumnDefinitionsPropertyViewModel)
		{
			return ColumnStyle;
		}
		throw new NotSupportedException();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
