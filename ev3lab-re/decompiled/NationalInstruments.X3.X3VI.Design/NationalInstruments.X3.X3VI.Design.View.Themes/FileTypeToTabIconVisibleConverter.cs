using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.DataLogExperiment.Views.Design;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class FileTypeToTabIconVisibleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DocumentRootWindow)
		{
			Document document = ((DocumentRootWindow)value).Document;
			if (document is VIDocument || document is DataLogExperimentDocument)
			{
				return (object)(Visibility)0;
			}
		}
		else if (value is WelcomeRootWindow)
		{
			return (object)(Visibility)0;
		}
		return (object)(Visibility)1;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
