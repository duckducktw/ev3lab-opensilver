using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public class FileTypeToTooltipConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is FileType)
		{
			if ((FileType)value == FileType.Program)
			{
				return GeneralEditor.TooltipProgram;
			}
			if ((FileType)value == FileType.DataLogger)
			{
				return GeneralEditor.TooltipExperiment;
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
