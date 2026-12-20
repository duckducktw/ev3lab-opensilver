using System.ComponentModel;

namespace NationalInstruments.Controls;

public class ValueChangingEventArgs<TData> : CancelEventArgs
{
	public TData OldValue { get; private set; }

	public TData NewValue { get; set; }

	public ValueChangingEventArgs(TData oldValue, TData newValue)
	{
		OldValue = oldValue;
		NewValue = newValue;
	}
}
