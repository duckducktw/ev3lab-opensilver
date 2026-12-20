using System;
using System.Collections.Generic;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Internal;

internal abstract class GraphPipelineBase : IIndicateDisposed, IDisposable
{
	public bool IsDisposed { get; private set; }

	public abstract void ReceiveRawData(object data);

	public abstract void ReceiveCachedData(IList<IBuffer> data);

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected void Dispose(bool disposing)
	{
		if (disposing && !IsDisposed)
		{
			DisposeCore();
			IsDisposed = true;
		}
	}

	protected virtual void DisposeCore()
	{
	}
}
