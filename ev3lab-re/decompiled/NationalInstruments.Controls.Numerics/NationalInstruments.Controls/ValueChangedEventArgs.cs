using System;

namespace NationalInstruments.Controls;

public class ValueChangedEventArgs<TData> : EventArgs
{
	public TData NewValue { get; private set; }

	public PropertyChangeSource Source { get; private set; }

	public ValueChangedEventArgs(TData value, PropertyChangeSource source)
	{
		NewValue = value;
		Source = source;
	}
}
