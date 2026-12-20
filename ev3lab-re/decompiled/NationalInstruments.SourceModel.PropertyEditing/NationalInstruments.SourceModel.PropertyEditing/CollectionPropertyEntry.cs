using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.PropertyEditing;

public class CollectionPropertyEntry : PropertyEntry
{
	private IEnumerable _collection;

	private string _displayName;

	private string _propertyName;

	private string _categoryName = "Misc";

	public override string DisplayName => _displayName;

	public override string PropertyName => _propertyName;

	public override Type PropertyType => _collection.GetType();

	public override string CategoryName => _categoryName;

	public override EditorBrowsableState Browsable => EditorBrowsableState.Always;

	public override bool IsReadOnly => false;

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public CollectionPropertyEntry(IEnumerable collection, string displayName, string propertyName, string categoryName, PropertyValueEditor propertyValueEditor)
	{
		_collection = collection;
		_displayName = displayName;
		_propertyName = propertyName;
		_categoryName = categoryName;
		PropertyValueEditor = propertyValueEditor;
	}

	public CollectionPropertyEntry(IEnumerable collection, string displayName, string propertyName, string categoryName)
		: this(collection, displayName, propertyName, categoryName, null)
	{
	}
}
