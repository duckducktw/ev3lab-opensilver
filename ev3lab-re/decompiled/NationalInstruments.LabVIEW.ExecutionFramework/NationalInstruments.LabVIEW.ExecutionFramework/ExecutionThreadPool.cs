using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public static class ExecutionThreadPool
{
	private class ExecutionThread
	{
		private GlobCallback _callback;

		private IDataContext _context;

		private Stack<IDataContext> _stack;

		private RunContext _runContext;

		private ExecutionThread _parentThread;

		private Thread _thread;

		private AutoResetEvent _event;

		private ExecutionThread[] _myCache = new ExecutionThread[8];

		[ThreadStatic]
		private static ExecutionThread _thisThread;

		private ExecutionThread()
		{
		}

		public static ExecutionThread GetThisThread()
		{
			if (_thisThread != null)
			{
				return _thisThread;
			}
			ExecutionThread executionThread = new ExecutionThread();
			executionThread._thread = Thread.CurrentThread;
			executionThread._callback = AdoptedThreadCallback;
			_thisThread = executionThread;
			return executionThread;
		}

		public static ExecutionThread AllocateNewThread(GlobCallback callback)
		{
			ExecutionThread executionThread = new ExecutionThread();
			executionThread._event = new AutoResetEvent(initialState: false);
			executionThread._callback = callback;
			RegisterThread(executionThread);
			return executionThread;
		}

		public ExecutionThread GetThreadFromOwnCache(GlobCallback callback)
		{
			for (int i = 0; i < _myCache.Length; i++)
			{
				ExecutionThread executionThread = _myCache[i];
				if (executionThread != null)
				{
					_myCache[i] = null;
					if (Interlocked.CompareExchange(ref executionThread._callback, callback, null) == null)
					{
						return executionThread;
					}
				}
			}
			return null;
		}

		public bool TrySteal(GlobCallback callback)
		{
			if (_callback == null && Interlocked.CompareExchange(ref _callback, callback, null) == null)
			{
				return true;
			}
			return false;
		}

		public void Trigger(IDataContext context, Stack<IDataContext> stack, RunContext runContext, ExecutionThread parentThread)
		{
			_context = context;
			_stack = stack;
			_runContext = runContext;
			_parentThread = parentThread;
			if (_thread == null)
			{
				_thread = new Thread(ThreadProc);
				_thread.IsBackground = true;
				_thread.Start();
			}
			else
			{
				_event.Set();
			}
		}

		public bool StopThread()
		{
			if (Interlocked.CompareExchange(ref _callback, StopCallback, null) == null)
			{
				Trigger(null, new Stack<IDataContext>(), null, null);
				return true;
			}
			return false;
		}

		public void StopReservedThread()
		{
			_callback = StopCallback;
		}

		private void ThreadProc()
		{
			_thisThread = this;
			do
			{
				ExecutionContext current = ExecutionContextManager.GetCurrent();
				try
				{
					current.InitNestedCall(_stack, _runContext);
					_callback(_context);
				}
				catch (Exception reason)
				{
					current.RunContext.Abort(reason);
				}
				finally
				{
					current.Clear();
				}
				WaitForCallback();
			}
			while (_callback != new GlobCallback(StopCallback));
			UnregisterThread(this);
			_event.Dispose();
		}

		private void WaitForCallback()
		{
			_callback = null;
			PutSelfInParentsCache();
			_event.WaitOne();
		}

		private bool PutSelfInParentsCache()
		{
			if (_parentThread != null)
			{
				for (int i = 0; i < _parentThread._myCache.Length; i++)
				{
					if (Interlocked.CompareExchange(ref _parentThread._myCache[i], this, null) == null)
					{
						return true;
					}
				}
			}
			return false;
		}

		private static void StopCallback(IDataContext context)
		{
			throw new NotImplementedException();
		}

		private static void AdoptedThreadCallback(IDataContext context)
		{
			throw new NotImplementedException();
		}
	}

	private const int ThreadCacheSize = 8;

	private static readonly int _initialThreadCount;

	private static volatile ExecutionThread[] _allThreads;

	[ThreadStatic]
	private static int _lastStolenThread;

	internal static int NumberOfThreads => _allThreads.Length;

	static ExecutionThreadPool()
	{
		_initialThreadCount = Math.Max(8, Environment.ProcessorCount * 2);
		_allThreads = new ExecutionThread[0];
		_lastStolenThread = 0;
		for (int i = 0; i < _initialThreadCount; i++)
		{
			ExecutionThread executionThread = ExecutionThread.AllocateNewThread((IDataContext x) =>
			{
			});
			executionThread.Trigger(null, new Stack<IDataContext>(), null, null);
		}
	}

	public static void Spawn(GlobCallback callback, IDataContext context)
	{
		ExecutionContext current = ExecutionContextManager.GetCurrent();
		ExecutionThread thisThread = ExecutionThread.GetThisThread();
		ExecutionThread executionThread = thisThread.GetThreadFromOwnCache(callback);
		if (executionThread == null)
		{
			executionThread = GetAnyThread(callback);
		}
		executionThread.Trigger(context, current.DuplicateCallStack(), current.RunContext, thisThread);
	}

	[Conditional("DEBUG")]
	public static void DumpSummary()
	{
	}

	public static int PurgeThreads()
	{
		int num = 0;
		ExecutionThread[] allThreads = _allThreads;
		ExecutionThread[] array = allThreads;
		foreach (ExecutionThread executionThread in array)
		{
			if (executionThread.StopThread())
			{
				num++;
			}
		}
		return num;
	}

	private static ExecutionThread GetAnyThread(GlobCallback callback)
	{
		ExecutionThread[] allThreads = _allThreads;
		int num = allThreads.Length;
		int num2 = _lastStolenThread;
		for (int i = 0; i < num; i++)
		{
			if (++num2 >= num)
			{
				num2 = 0;
			}
			ExecutionThread executionThread = allThreads[num2];
			if (executionThread.TrySteal(callback))
			{
				_lastStolenThread = num2;
				return executionThread;
			}
		}
		return ExecutionThread.AllocateNewThread(callback);
	}

	private static void RegisterThread(ExecutionThread threadToRegister)
	{
		lock (_allThreads)
		{
			ExecutionThread[] allThreads = _allThreads;
			int num = allThreads.Length;
			ExecutionThread[] array = new ExecutionThread[num + 1];
			allThreads.CopyTo(array, 0);
			array[num] = threadToRegister;
			_allThreads = array;
		}
	}

	private static void UnregisterThread(ExecutionThread threadToUnregister)
	{
		lock (_allThreads)
		{
			ExecutionThread[] allThreads = _allThreads;
			int num = allThreads.Length;
			ExecutionThread[] array = new ExecutionThread[num - 1];
			int num2 = 0;
			ExecutionThread[] array2 = allThreads;
			foreach (ExecutionThread executionThread in array2)
			{
				if (executionThread != threadToUnregister)
				{
					array[num2++] = executionThread;
				}
			}
			_allThreads = array;
		}
	}
}
