using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.PropertyEditing.Design;

public class DataModel<T> : INotifyPropertyChanged
{
	private T _value;

	public T Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (_value == null && value != null)
			{
				_value = value;
				NotifyPropertyChanged("Value");
			}
			else if (_value != null && !_value.Equals(value))
			{
				_value = value;
				NotifyPropertyChanged("Value");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public DataModel()
	{
		_value = default;
	}

	public DataModel(T initValue)
	{
		_value = initValue;
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
