using System;
using System.ComponentModel;
using System.Windows;

namespace NationalInstruments;

public sealed class WeakPropertyChangedListener : IWeakEventListener
{
	private Action<string> _propertyChangedHandler;

	public WeakPropertyChangedListener(INotifyPropertyChanged source, string propertyName, Action<string> propertyChangedHandler)
	{
		propertyChangedHandler.VerifyArgumentIsNotNull("propertyChangedHandler");
		source.VerifyArgumentIsNotNull("source");
		propertyName.VerifyArgumentIsNotNull("propertyName");
		_propertyChangedHandler = propertyChangedHandler;
		PropertyChangedEventManager.AddListener(source, this, propertyName);
	}

	public WeakPropertyChangedListener(INotifyPropertyChanged source, Action<string> propertyChangedHandler)
		: this(source, string.Empty, propertyChangedHandler)
	{
	}

	bool IWeakEventListener.ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			_propertyChangedHandler(((PropertyChangedEventArgs)e).PropertyName);
			return true;
		}
		return false;
	}
}
