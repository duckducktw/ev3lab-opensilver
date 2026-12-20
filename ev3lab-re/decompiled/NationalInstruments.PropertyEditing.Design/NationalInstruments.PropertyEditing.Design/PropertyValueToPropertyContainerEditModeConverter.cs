using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class PropertyValueToPropertyContainerEditModeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is PropertyValue propertyValue && propertyValue.Parent.PropertyValueEditor != null && propertyValue.Parent.PropertyValueEditor is ExtendedPropertyValueEditor { ExtendedEditorTemplate: not null })
		{
			return PropertyContainerEditMode.ExtendedPinned;
		}
		return PropertyContainerEditMode.Inline;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
