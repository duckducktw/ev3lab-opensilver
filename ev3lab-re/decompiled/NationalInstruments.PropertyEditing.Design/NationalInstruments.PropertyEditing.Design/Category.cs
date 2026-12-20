using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class Category : INotifyPropertyChanged, IPropertyFilterTarget
{
	private class AlphabeticalPropertyComparer : IComparer<PropertyValue>
	{
		public int Compare(PropertyValue x, PropertyValue y)
		{
			return string.Compare(x.Parent.DisplayName, y.Parent.DisplayName, StringComparison.CurrentCultureIgnoreCase);
		}
	}

	private bool _allPropertiesUnused;

	private readonly SortedObservableCollection<PropertyValue> _properties = new SortedObservableCollection<PropertyValue>(PropertyComparer);

	private ObservableCollection<CategoryEditor> _categoryEditors = new ObservableCollection<CategoryEditor>();

	private bool _propertiesMatchFilter;

	private static IComparer<PropertyValue> _propertyComparer;

	private bool _isOpened;

	public IEnumerable<CategoryEditor> CategoryEditors => _categoryEditors;

	public string CategoryName { get; private set; }

	public IEnumerable<PropertyValue> Properties => _properties;

	public bool IsEmpty
	{
		get
		{
			if (!_allPropertiesUnused)
			{
				return _properties.Count == 0;
			}
			return true;
		}
	}

	public bool MatchesFilter => _propertiesMatchFilter;

	private static IComparer<PropertyValue> PropertyComparer
	{
		get
		{
			if (_propertyComparer == null)
			{
				_propertyComparer = new AlphabeticalPropertyComparer();
			}
			return _propertyComparer;
		}
	}

	public bool IsOpened
	{
		get
		{
			return _isOpened;
		}
		set
		{
			if (_isOpened != value)
			{
				_isOpened = value;
				NotifyPropertyChanged("IsOpened");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public Category(string categoryName)
	{
		CategoryName = categoryName;
	}

	public void MarkAllPropertiesUnused()
	{
		bool isEmpty = IsEmpty;
		_allPropertiesUnused = true;
		if (!isEmpty)
		{
			NotifyPropertyChanged("IsEmpty");
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Propeties", Justification = "TODO")]
	public void SetPropeties(IEnumerable<PropertyValue> properties)
	{
		_allPropertiesUnused = false;
		bool flag = _properties.Count == 0;
		_properties.Clear();
		_properties.AddMany(properties);
		if (flag != IsEmpty)
		{
			NotifyPropertyChanged("IsEmpty");
		}
	}

	public void SetCategoryEditors(IEnumerable<CategoryEditor> editors)
	{
		_categoryEditors = new ObservableCollection<CategoryEditor>();
		_categoryEditors.AddRange(editors);
		NotifyPropertyChanged("CategoryEditors");
	}

	private void NotifyPropertyChanged(string info)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(info));
		}
	}

	public void ApplyFilter(IPropertyFilter filter)
	{
		bool flag = false;
		foreach (PropertyValue property in _properties)
		{
			PropertyEntry parent = property.Parent;
			parent.ApplyFilter(filter);
			flag |= parent.MatchesFilter;
		}
		if (_propertiesMatchFilter != flag)
		{
			_propertiesMatchFilter = flag;
			NotifyPropertyChanged("MatchesFilter");
		}
	}
}
