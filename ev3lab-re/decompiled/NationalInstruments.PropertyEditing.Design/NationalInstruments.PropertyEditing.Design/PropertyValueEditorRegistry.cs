using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(IPropertyValueEditorRegistry))]
public class PropertyValueEditorRegistry : IPropertyValueEditorRegistry
{
	[ImportMany]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public TypeBasedPropertyValueEditorCollection PropertyValueEditors { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ConditionalPropertyValueEditorCollection ConditionalPropertyValueEditors { get; set; }

	public PropertyValueEditor GetPropertyValueEditorForType(Type propertyType)
	{
		PropertyValueEditor propertyValueEditorForType = PropertyValueEditors.GetPropertyValueEditorForType(propertyType);
		if (propertyValueEditorForType != null)
		{
			return propertyValueEditorForType;
		}
		propertyValueEditorForType = ConditionalPropertyValueEditors.GetPropertyValueEditorForType(propertyType);
		if (propertyValueEditorForType != null)
		{
			return propertyValueEditorForType;
		}
		return propertyValueEditorForType;
	}
}
