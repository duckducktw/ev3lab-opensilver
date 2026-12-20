using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class ExecutionTarget : IDisposable
{
	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
	}
}
