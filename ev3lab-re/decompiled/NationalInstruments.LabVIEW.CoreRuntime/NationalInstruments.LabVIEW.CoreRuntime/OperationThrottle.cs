using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class OperationThrottle : IDisposable
{
	private int _maxCount;

	private int _currentCount;

	private AutoResetEvent _event;

	public OperationThrottle(int maxCount)
	{
		_maxCount = maxCount;
		_currentCount = 0;
		_event = new AutoResetEvent(initialState: false);
	}

	internal void Signal()
	{
		if (Interlocked.Decrement(ref _currentCount) >= _maxCount)
		{
			_event.Set();
		}
	}

	internal bool Wait()
	{
		if (Interlocked.Increment(ref _currentCount) > _maxCount)
		{
			int num = WaitHandle.WaitAny(new WaitHandle[2]
			{
				_event,
				ExecutionContextManager.GetCurrentRunContext().AbortEvent
			});
			return num == 0;
		}
		return true;
	}

	~OperationThrottle()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && _event != null)
		{
			_event.Dispose();
		}
	}
}
