using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class TextAlignmentConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			return null;
		}
		TextAlignment alignment = (TextAlignment)value;
		return alignment.ToSilverlightTextAlignment();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SilverlightTextAlignment alignment = (SilverlightTextAlignment)value;
		return alignment.ToTextAlignment();
	}
}
