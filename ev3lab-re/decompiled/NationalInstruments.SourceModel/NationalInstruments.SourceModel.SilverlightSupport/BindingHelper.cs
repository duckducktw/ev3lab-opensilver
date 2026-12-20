using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public class BindingHelper : INotifyPropertyChanged, IWeakEventListener
{
	private WeakReference _value;

	public object Value
	{
		get
		{
			if (_value != null && _value.IsAlive)
			{
				return _value.Target;
			}
			return null;
		}
		set
		{
			if (_value != value)
			{
				if (_value != null && _value is INotifyPropertyChanged sender)
				{
					PropertyChangedEventManager.RemoveListener(sender, this, string.Empty);
				}
				_value = new WeakReference(value);
				OnPropertyChanged("Value");
				if (value is INotifyPropertyChanged sender2)
				{
					PropertyChangedEventManager.AddListener(sender2, this, string.Empty);
				}
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void ValuePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged(e.PropertyName);
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		OnPropertyChanged(((PropertyChangedEventArgs)e).PropertyName);
		return true;
	}
}
