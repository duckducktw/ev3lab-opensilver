using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Silverlight.Testing.Client;

public class PropertyChangedBase : INotifyPropertyChanged
{
	private static Dictionary<string, PropertyChangedEventArgs> _argumentInstances = new Dictionary<string, PropertyChangedEventArgs>();

	public event PropertyChangedEventHandler PropertyChanged;

	protected void NotifyPropertyChanged(string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentException("PropertyName cannot be empty or null.");
		}
		PropertyChangedEventHandler propertyChanged = PropertyChanged;
		if (propertyChanged != null)
		{
			if (!_argumentInstances.TryGetValue(propertyName, out var value))
			{
				value = new PropertyChangedEventArgs(propertyName);
				_argumentInstances[propertyName] = value;
			}
			propertyChanged(this, value);
		}
	}
}
