using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class DefinitionTypeToOrientationConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((object)targetType == typeof(Orientation))
		{
			try
			{
				switch ((DefinitionType)value)
				{
				case DefinitionType.ColumnDefinitions:
					return (object)(Orientation)1;
				case DefinitionType.RowDefinitions:
					return (object)(Orientation)0;
				}
			}
			catch (InvalidCastException)
			{
			}
		}
		throw new NotSupportedException();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if ((object)targetType == typeof(DefinitionType))
		{
			try
			{
				Orientation val = (Orientation)value;
				if ((int)val == 1)
				{
					return DefinitionType.ColumnDefinitions;
				}
				if ((int)val == 0)
				{
					return DefinitionType.RowDefinitions;
				}
			}
			catch (InvalidCastException)
			{
			}
		}
		throw new NotSupportedException();
	}
}
