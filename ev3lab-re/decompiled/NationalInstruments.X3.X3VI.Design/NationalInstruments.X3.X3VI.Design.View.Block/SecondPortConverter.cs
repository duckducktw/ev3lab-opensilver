using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class SecondPortConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string ports = value as string;
		string[] separatedPorts = PortClaimerModel.GetSeparatedPorts(ports);
		if (separatedPorts.Length > 1)
		{
			return separatedPorts[1];
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
