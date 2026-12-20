using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class GraphCollectionChangedEventArgs : EventArgs
{
	private readonly int _changedElementCount;

	public int ChangedElementCount => _changedElementCount;

	public GraphCollectionChangedEventArgs(int changedElementCount)
	{
		changedElementCount.GuardParam("changedElementCount").NonNegative();
		_changedElementCount = changedElementCount;
	}
}
