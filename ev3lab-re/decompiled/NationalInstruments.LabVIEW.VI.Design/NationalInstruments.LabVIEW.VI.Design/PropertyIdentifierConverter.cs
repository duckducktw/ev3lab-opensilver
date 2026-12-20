using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

public class PropertyIdentifierConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		PropertyIdentifier propertyIdentifier = value as PropertyIdentifier;
		return propertyIdentifier.Name;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
