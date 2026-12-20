using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

public class TreeItem : FrameworkElement, IPropertyEdit, INotifyPropertyChanged
{
	private List<PropertyEntry> _entries;

	private List<PropertyValue> _values;

	private object _element;

	private static readonly List<Type> _types = new List<Type>
	{
		typeof(double),
		typeof(int),
		typeof(short),
		typeof(Enum),
		typeof(long),
		typeof(string),
		typeof(ushort),
		typeof(uint),
		typeof(ulong),
		typeof(DoubleCollection),
		typeof(Size),
		typeof(Thickness),
		typeof(bool),
		typeof(Transform)
	};

	public virtual Type ReflectedType
	{
		get
		{
			if (_element == null)
			{
				return null;
			}
			return _element.GetType();
		}
	}

	public virtual IEnumerable<PropertyEntry> Properties => _entries;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public TreeItem(object element, string treeSelection)
	{
		_entries = new List<PropertyEntry>();
		_values = new List<PropertyValue>();
		_element = element;
		if (_element == null)
		{
			return;
		}
		if (treeSelection == "Visual")
		{
			List<PropertyEntry> entries = _entries;
			object element2 = _element;
			entries.Add(new TreeItemCacheModeProperty((FrameworkElement)((element2 is FrameworkElement) ? element2 : null)));
			List<PropertyValue> values = _values;
			PropertyEntry parent = _entries[_entries.Count - 1];
			object element3 = _element;
			values.Add(new CacheModePropertyValue(parent, ((UIElement)((element3 is FrameworkElement) ? element3 : null)).CacheMode != null, PropertyValueSource.LocalValue));
		}
		PropertyInfo[] properties = _element.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!propertyInfo.CanRead || !propertyInfo.CanWrite)
			{
				continue;
			}
			MethodInfo getMethod = propertyInfo.GetGetMethod(nonPublic: false);
			MethodInfo setMethod = propertyInfo.GetSetMethod(nonPublic: false);
			if ((object)getMethod != null && (object)setMethod != null && _types.Contains(propertyInfo.PropertyType))
			{
				TreeItemPropertyEntry treeItemPropertyEntry = new TreeItemPropertyEntry(propertyInfo.PropertyType, propertyInfo.Name, propertyInfo.Name, treeSelection);
				BasePropertyValue basePropertyValue = new BasePropertyValue(treeItemPropertyEntry, propertyInfo.GetValue(_element, null), PropertyValueSource.LocalValue);
				if (basePropertyValue != null && basePropertyValue.Value != null)
				{
					_entries.Add(treeItemPropertyEntry);
					_values.Add(basePropertyValue);
				}
			}
		}
	}

	public virtual void InsertElement(PropertyEntry entry, int index, object newItem)
	{
		throw new NotSupportedException();
	}

	public virtual void RemoveElement(PropertyEntry entry, int index)
	{
		throw new NotSupportedException();
	}

	public virtual void ReplaceElement(PropertyEntry entry, int index, object newItem)
	{
		throw new NotSupportedException();
	}

	public virtual void SetPropertyValue(PropertyEntry prop, object val)
	{
		foreach (PropertyValue value in _values)
		{
			if (value.Parent == prop)
			{
				PropertyInfo property = _element.GetType().GetProperty(prop.PropertyName);
				if ((object)property != null && value.Parent.CategoryName != "Model")
				{
					property.SetValue(_element, val, null);
				}
				break;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<PropertyEntry> GetAvailableAttachedProperties()
	{
		throw new NotSupportedException();
	}

	public virtual PropertyValue GetPropertyValue(PropertyEntry prop)
	{
		PropertyValue result = null;
		foreach (PropertyValue value in _values)
		{
			if (value.Parent == prop)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public IPropertyEditContext GetPropertyEditContext()
	{
		return new FakePropertyEditContext();
	}

	public void InvokePropertyChanged(PropertyChangedEventArgs e)
	{
		PropertyChanged?.Invoke(this, e);
	}
}
