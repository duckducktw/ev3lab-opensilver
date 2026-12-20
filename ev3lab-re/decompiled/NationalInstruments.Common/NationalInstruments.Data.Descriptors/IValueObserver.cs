using System;

namespace NationalInstruments.Data.Descriptors;

public interface IValueObserver<TData>
{
	TData ObservedValue { get; set; }

	Trait DecomposeOption { get; }

	event EventHandler<ObservedValueChangedEventArgs> ObservedValueChanged;
}
