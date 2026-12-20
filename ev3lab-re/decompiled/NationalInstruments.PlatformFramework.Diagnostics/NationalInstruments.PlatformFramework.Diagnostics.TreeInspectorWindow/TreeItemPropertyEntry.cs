using System;
using System.ComponentModel;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

public class TreeItemPropertyEntry : PropertyEntry
{
	private string _displayName;

	private string _propertyName;

	private Type _propertyType;

	private string _categoryName;

	public override string DisplayName => _displayName;

	public override string PropertyName => _propertyName;

	public override Type PropertyType => _propertyType;

	public override string CategoryName => _categoryName;

	public override EditorBrowsableState Browsable => EditorBrowsableState.Always;

	public override bool IsReadOnly => false;

	public TreeItemPropertyEntry(Type type, string displayName, string propertyName, string categoryName)
	{
		_propertyType = type;
		_displayName = displayName;
		_propertyName = propertyName;
		_categoryName = categoryName;
	}
}
