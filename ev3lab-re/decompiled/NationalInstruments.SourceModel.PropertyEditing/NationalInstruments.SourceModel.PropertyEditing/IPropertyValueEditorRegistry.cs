using System;

namespace NationalInstruments.SourceModel.PropertyEditing;

public interface IPropertyValueEditorRegistry
{
	PropertyValueEditor GetPropertyValueEditorForType(Type propertyType);
}
