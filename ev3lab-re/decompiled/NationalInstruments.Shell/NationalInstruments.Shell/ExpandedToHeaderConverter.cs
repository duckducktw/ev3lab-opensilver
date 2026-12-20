using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.Shell.Resources;

namespace NationalInstruments.Shell;

public class ExpandedToHeaderConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string result = NationalInstruments.Shell.Resources.AppErrorReportDialog._showDetails_ShowDetails;
		bool? flag = value as bool?;
		if (flag.HasValue && flag.Value)
		{
			result = NationalInstruments.Shell.Resources.AppErrorReportDialog._showDetails_HideDetails;
		}
		return result;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
