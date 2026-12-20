using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.Design;

public class TypeToDisplayableStringConverter : IValueConverter
{
	private TypeStringFormat _stringFormat = TypeStringFormat.Compact;

	public TypeStringFormat StringFormat
	{
		get
		{
			return _stringFormat;
		}
		set
		{
			_stringFormat = value;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Type type = value as Type;
		if ((object)type == null)
		{
			if (!(value is IDataType dataType))
			{
				return string.Empty;
			}
			type = dataType.CompiledType;
		}
		return TypeToUserDisplayableStringConverter.ToDisplayString(type, StringFormat);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DependencyProperty.UnsetValue;
	}
}
