using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class DaisyChainConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string ports = value as string;
		return PortClaimerModel.GetDaisyChain(ports);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
