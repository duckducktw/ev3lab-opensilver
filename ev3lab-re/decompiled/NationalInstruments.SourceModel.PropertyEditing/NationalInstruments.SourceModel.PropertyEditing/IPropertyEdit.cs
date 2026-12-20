using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.PropertyEditing;

public interface IPropertyEdit : INotifyPropertyChanged
{
	Type ReflectedType { get; }

	IEnumerable<PropertyEntry> Properties { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "val", Justification = "TODO")]
	void SetPropertyValue(PropertyEntry prop, object val);

	PropertyValue GetPropertyValue(PropertyEntry prop);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IPropertyEditContext GetPropertyEditContext();

	void InsertElement(PropertyEntry entry, int index, object newItem);

	void RemoveElement(PropertyEntry entry, int index);

	void ReplaceElement(PropertyEntry entry, int index, object newItem);
}
