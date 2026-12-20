using System;

namespace NationalInstruments.Controls.Primitives;

public interface IGraphComponentObserver
{
	IGraphBase GraphParent { get; }

	bool IsValid { get; }

	event EventHandler<ObservedChangeEventArgs> Change;
}
