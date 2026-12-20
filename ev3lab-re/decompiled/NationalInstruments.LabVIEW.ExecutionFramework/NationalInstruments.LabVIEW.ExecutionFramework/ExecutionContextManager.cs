using System;
using System.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public static class ExecutionContextManager
{
	[ThreadStatic]
	private static ExecutionContext _executionContext;

	public static IDataContext GetDataContextForRun()
	{
		ExecutionContext current = GetCurrent();
		if (current.DoingRun)
		{
			return current.RunContext.TopLevelDataContext;
		}
		if (current.RunContext != null && current.RunContext.Aborting)
		{
			throw new AbortVIException();
		}
		return null;
	}

	public static bool DoingRun()
	{
		return GetCurrent().DoingRun;
	}

	public static bool EnterCall(IDataContext dataContext)
	{
		ExecutionContext current = GetCurrent();
		if (current.GetCallStack().Find((IDataContext x) => x == dataContext) != null)
		{
			throw new ExecutionException("Attempted recursive call to non-reentrant VI");
		}
		current.PushCall(dataContext);
		Monitor.Enter(dataContext);
		return true;
	}

	public static void ExitCall(IDataContext dataContext)
	{
		Monitor.Exit(dataContext);
		_executionContext.PopCall(dataContext);
	}

	internal static ExecutionContext GetCurrent()
	{
		if (_executionContext == null)
		{
			_executionContext = new ExecutionContext();
		}
		return _executionContext;
	}

	internal static void ClearCurrent()
	{
		if (_executionContext != null)
		{
			_executionContext.Clear();
		}
	}

	public static IDataContext PrepareForTopLevelRun(RunContext runContext)
	{
		return GetCurrent().InitRun(runContext);
	}

	public static RunContext GetCurrentRunContext()
	{
		return GetCurrent().RunContext;
	}

	public static IDataContext[] GetCallStack()
	{
		return GetCurrent().GetCallStack();
	}

	public static void WaitForClump(WaitHandle handle)
	{
		WaitHandle.WaitAny(new WaitHandle[2]
		{
			handle,
			GetCurrentRunContext().AbortEvent
		});
		if (GetCurrentRunContext().Aborting)
		{
			throw new AbortVIException();
		}
	}

	public static void StartGlob(GlobCallback callback, IDataContext context)
	{
		ExecutionThreadPool.Spawn(callback, context);
	}

	public static void SignalClump(WaitHandle handle)
	{
		((ManualResetEvent)handle).Set();
	}

	public static WaitHandle AllocateWaitHandle()
	{
		return new ManualResetEvent(initialState: false);
	}

	public static void ResetWaitHandle(WaitHandle waitHandle)
	{
		((ManualResetEvent)waitHandle).Reset();
	}
}
