using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.PropertyEditing;

public abstract class PropertyValue : INotifyPropertyChanged
{
	private readonly PropertyEntry _parent;

	public object Value
	{
		get
		{
			return GetValueCore();
		}
		set
		{
			SetValueAndNotify(value);
		}
	}

	public PropertyEntry Parent => _parent;

	public abstract bool IsMixed { get; }

	public abstract PropertyValueSource PropertyValueSource { get; }

	public abstract bool IsCollection { get; }

	public abstract PropertyValueCollection Collection { get; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	protected PropertyValue(PropertyEntry parent)
	{
		_parent = parent;
	}

	private void SetValueAndNotify(object value)
	{
		SetValueCore(value);
		OnValueChanged();
	}

	protected virtual void OnValueChanged()
	{
		NotifyPropertyChanged("Value");
	}

	protected void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected abstract object GetValueCore();

	protected abstract void SetValueCore(object value);
}
