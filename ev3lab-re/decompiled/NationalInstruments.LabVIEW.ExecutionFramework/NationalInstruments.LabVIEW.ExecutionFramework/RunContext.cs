using System;
using System.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class RunContext
{
	private volatile int _atomicAborting;

	private volatile bool _aborting;

	public IDataContext TopLevelDataContext { get; private set; }

	public ManualResetEvent AbortEvent { get; private set; }

	public Exception AbortReason { get; private set; }

	public bool Aborting
	{
		get
		{
			return _aborting;
		}
		private set
		{
			_aborting = value;
		}
	}

	public RunContext(IDataContext dataContext)
	{
		TopLevelDataContext = dataContext;
		Aborting = false;
		AbortEvent = new ManualResetEvent(initialState: false);
		_atomicAborting = 0;
	}

	public void Abort(Exception reason)
	{
		if (Interlocked.CompareExchange(ref _atomicAborting, 1, 0) == 0)
		{
			AbortReason = reason;
			Aborting = true;
			AbortEvent.Set();
		}
	}
}
