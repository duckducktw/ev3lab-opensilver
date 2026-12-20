using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CanEditPropertyConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = parameter as string;
		if (!(value is DataItemEditor dataItemEditor))
		{
			return (object)(Visibility)1;
		}
		if (text == "Zero")
		{
			return (object)(dataItemEditor.DataItem.DPBindings().Any() ? Visibility.Collapsed : Visibility.Visible);
		}
		if (text == "Multi")
		{
			return (object)(dataItemEditor.DataItem.DPBindings().Count() > 1 ? Visibility.Collapsed : Visibility.Visible);
		}
		return (object)(dataItemEditor.SingleBinding == null ? Visibility.Collapsed : Visibility.Visible);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
