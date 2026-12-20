using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class PredicateCategoryView : INotifyPropertyChanged
{
	private Predicate<PropertyValue> _filter;

	private Category _category;

	private FilteredObservableCollection<PropertyValue> _propertyValues;

	public Category Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
			_propertyValues = null;
			NotifyPropertyChanged("Category");
			NotifyPropertyChanged("Properties");
		}
	}

	public IEnumerable<PropertyValue> Properties
	{
		get
		{
			if (_category == null)
			{
				return Enumerable.Empty<PropertyValue>();
			}
			if (_propertyValues == null)
			{
				_propertyValues = new FilteredObservableCollection<PropertyValue>(_category.Properties, _filter);
			}
			return _propertyValues;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public PredicateCategoryView(Predicate<PropertyValue> filter)
	{
		_filter = filter;
	}

	private void NotifyPropertyChanged(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}
}
