using System;

namespace NationalInstruments.Composition;

internal class CompositionSetLock : IDisposable
{
	private CompositionSet _compositionSet;

	internal CompositionSetLock(CompositionSet set)
	{
		_compositionSet = set;
		_compositionSet.Lock();
	}

	public void Dispose()
	{
		if (_compositionSet != null)
		{
			_compositionSet.Unlock();
		}
	}
}
