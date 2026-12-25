using System;

namespace NationalInstruments.X3.Plugins;

public class NotifyingPropertyChangedArgs<T> : EventArgs
{
	public T OldValue { get; private set; }

	public T NewValue { get; private set; }

	public NotifyingPropertyChangedArgs(T oldVal, T newVal)
	{
		OldValue = oldVal;
		NewValue = newVal;
	}
}
