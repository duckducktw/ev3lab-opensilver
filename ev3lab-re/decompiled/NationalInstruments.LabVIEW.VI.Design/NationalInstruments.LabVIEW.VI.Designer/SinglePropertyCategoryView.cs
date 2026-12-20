using System.ComponentModel;
using System.Linq;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class SinglePropertyCategoryView : INotifyPropertyChanged
{
	private Category _category;

	private string _propertyName;

	private PropertyValue _propertyValue;

	public Category Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
			Reload();
			NotifyPropertyChanged("Category");
		}
	}

	public PropertyValue Property => _propertyValue;

	public event PropertyChangedEventHandler PropertyChanged;

	public SinglePropertyCategoryView(string propertyName)
	{
		_propertyName = propertyName;
	}

	private void Reload()
	{
		_propertyValue = null;
		if (_category != null)
		{
			_propertyValue = _category.Properties.FirstOrDefault((PropertyValue property) => property.Parent.PropertyName == _propertyName);
		}
		NotifyPropertyChanged("Property");
	}

	private void NotifyPropertyChanged(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}
}
