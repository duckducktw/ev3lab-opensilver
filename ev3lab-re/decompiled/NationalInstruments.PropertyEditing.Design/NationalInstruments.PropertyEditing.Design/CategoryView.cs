using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class CategoryView : INotifyPropertyChanged
{
	private IEnumerable<PropertyValue> _unconsumedProperties;

	private Category _category;

	public Category Category
	{
		get
		{
			return _category;
		}
		set
		{
			if (!object.ReferenceEquals(_category, value))
			{
				if (_category != null)
				{
					_category.PropertyChanged -= OnCategoryPropertyChanged;
				}
				_category = value;
				if (_category != null)
				{
					_category.PropertyChanged += OnCategoryPropertyChanged;
				}
				_unconsumedProperties = null;
				NotifyPropertyChanged("Properties");
				NotifyPropertyChanged("CategoryEditors");
				NotifyPropertyChanged("UnconsumedProperties");
				NotifyPropertyChanged("Category");
			}
		}
	}

	public IEnumerable<CategoryEditor> CategoryEditors
	{
		get
		{
			if (Category != null)
			{
				return Category.CategoryEditors;
			}
			return Enumerable.Empty<CategoryEditor>();
		}
	}

	public IEnumerable<PropertyValue> Properties
	{
		get
		{
			if (Category != null)
			{
				return Category.Properties;
			}
			return Enumerable.Empty<PropertyValue>();
		}
	}

	public IEnumerable<PropertyValue> UnconsumedProperties
	{
		get
		{
			if (_unconsumedProperties == null)
			{
				ComputeUnconsumedProperties();
			}
			return _unconsumedProperties;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void OnCategoryPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Properties")
		{
			NotifyPropertyChanged("UnconsumedProperties");
		}
		if (e.PropertyName == "CategoryEditors")
		{
			NotifyPropertyChanged("CategoryEditors");
		}
	}

	private void ComputeUnconsumedProperties()
	{
		_unconsumedProperties = new FilteredObservableCollection<PropertyValue>(Properties, (PropertyValue property) => !DoesCategoryEditorConsumeProperty(property));
	}

	private bool DoesCategoryEditorConsumeProperty(PropertyValue value)
	{
		return CategoryEditors.Any((CategoryEditor editor) => editor.ConsumesProperty(value.Parent));
	}

	private void NotifyPropertyChanged(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}
}
