using System;
using System.ComponentModel;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.SourceModel.PropertyEditing;

public class CustomPropertyEntry : PropertyEntry
{
	private PropertyEntry _realEntry;

	private Type _propertyType;

	public override string PropertyName => _realEntry.PropertyName;

	public override string DisplayName => _realEntry.DisplayName;

	public override bool IsReadOnly => _realEntry.IsReadOnly;

	public override Type PropertyType => _propertyType;

	public override string CategoryName => _realEntry.CategoryName;

	public override EditorBrowsableState Browsable => _realEntry.Browsable;

	public CustomPropertyEntry(PropertyEntry realEntry, Type propertyType)
	{
		_realEntry = realEntry;
		_propertyType = propertyType;
	}
}
