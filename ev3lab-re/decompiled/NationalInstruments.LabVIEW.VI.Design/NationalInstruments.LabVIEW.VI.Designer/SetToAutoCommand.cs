using System.ComponentModel;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class SetToAutoCommand : BasePropertyCommand
{
	private PropertyValue _propertyValue;

	public override bool CanExecute(object parameter)
	{
		if (_propertyValue != null)
		{
			return !double.IsNaN((double)_propertyValue.Value);
		}
		return false;
	}

	public override void Execute(object parameter)
	{
		_propertyValue.Value = double.NaN;
	}

	public override void SetTarget(PropertyCommandTarget target)
	{
		if (_propertyValue != null)
		{
			_propertyValue.PropertyChanged -= OnPropertyValueChanged;
		}
		_propertyValue = target.Property;
		_propertyValue.PropertyChanged += OnPropertyValueChanged;
	}

	private void OnPropertyValueChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Value")
		{
			RaiseCanExecuteChanged();
		}
	}
}
