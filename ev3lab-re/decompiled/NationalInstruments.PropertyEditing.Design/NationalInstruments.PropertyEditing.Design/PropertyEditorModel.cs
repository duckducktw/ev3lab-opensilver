using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class PropertyEditorModel : INotifyPropertyChanged
{
	private PropertyContainerStyleProvider _propertyContainerStyleProvider;

	private IComparer<Category> _categoryOrder;

	private IPropertyEditorIconRegistry _iconRegistry;

	private CategoryEditorRegistry _categoryEditors;

	private IEnumerable<IPropertyEdit> _inspectedObjects;

	[Import(AllowDefault = true)]
	public PropertyContainerStyleProvider PropertyContainerStyleProvider
	{
		get
		{
			return _propertyContainerStyleProvider;
		}
		set
		{
			_propertyContainerStyleProvider = value;
			NotifyPropertyChanged("PropertyContainerStyleProvider");
			NotifyPropertyChanged("PropertyContainerStyle");
		}
	}

	[Import(typeof(IComparer<Category>), AllowDefault = true)]
	public IComparer<Category> CategoryOrder
	{
		get
		{
			return _categoryOrder;
		}
		set
		{
			_categoryOrder = value;
			NotifyPropertyChanged("CategoryOrder");
		}
	}

	[Import(typeof(IPropertyEditorIconRegistry))]
	public IPropertyEditorIconRegistry IconRegistry
	{
		get
		{
			return _iconRegistry;
		}
		set
		{
			_iconRegistry = value;
			NotifyPropertyChanged("IconRegistry");
		}
	}

	[Import]
	public CategoryEditorRegistry CategoryEditors
	{
		get
		{
			return _categoryEditors;
		}
		set
		{
			_categoryEditors = value;
			NotifyPropertyChanged("CategoryEditors");
		}
	}

	public Style PropertyContainerStyle
	{
		get
		{
			if (PropertyContainerStyleProvider == null)
			{
				return null;
			}
			return PropertyContainerStyleProvider.PropertyContainerStyle;
		}
	}

	public IEnumerable<IPropertyEdit> InspectedObjects
	{
		get
		{
			return _inspectedObjects;
		}
		set
		{
			_inspectedObjects = value;
			NotifyPropertyChanged("InspectedObjects");
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	protected void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
