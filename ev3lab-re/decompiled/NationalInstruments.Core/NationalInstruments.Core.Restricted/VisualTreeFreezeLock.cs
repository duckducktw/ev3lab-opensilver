using System;

namespace NationalInstruments.Core.Restricted;

internal class VisualTreeFreezeLock : IDisposable
{
	public void Dispose()
	{
		VisualTreeWalker.VisualTreeIsNotFrozen();
	}
}
