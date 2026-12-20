using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

public class TreeItemCacheModeProperty : PropertyEntry
{
	private string _displayName = "Cache Mode";

	private string _propertyName = "ParentCacheMode";

	private Type _propertyType = typeof(bool);

	private string _categoryName = "Visual";

	private FrameworkElement _visualElement;

	public CacheMode ParentCacheMode
	{
		get
		{
			return ((UIElement)_visualElement).CacheMode;
		}
		set
		{
			((UIElement)_visualElement).CacheMode = value;
		}
	}

	public override string DisplayName => _displayName;

	public override string PropertyName => _propertyName;

	public override Type PropertyType => _propertyType;

	public override string CategoryName => _categoryName;

	public override EditorBrowsableState Browsable => EditorBrowsableState.Always;

	public override bool IsReadOnly => false;

	public TreeItemCacheModeProperty(FrameworkElement element)
	{
		_visualElement = element;
	}
}
