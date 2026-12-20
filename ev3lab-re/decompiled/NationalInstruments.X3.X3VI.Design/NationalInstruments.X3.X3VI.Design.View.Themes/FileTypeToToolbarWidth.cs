using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class FileTypeToToolbarWidth : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (value is StudioWindowModel.X3DocumentType x3DocumentType)
		{
			switch (x3DocumentType)
			{
			case StudioWindowModel.X3DocumentType.Program:
				return (object)new GridLength(377.0, (GridUnitType)1);
			case StudioWindowModel.X3DocumentType.Datalog:
				return (object)new GridLength(468.0, (GridUnitType)1);
			}
		}
		return (object)new GridLength(120.0, (GridUnitType)1);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
