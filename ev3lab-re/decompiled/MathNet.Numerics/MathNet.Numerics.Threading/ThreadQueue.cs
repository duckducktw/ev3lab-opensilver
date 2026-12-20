using System;
using System.Collections.Generic;
using System.Threading;

namespace MathNet.Numerics.Threading;

internal static class ThreadQueue
{
	private static readonly object _stateSync;

	private static readonly object _queueSync;

	private static readonly Queue<Task> _queue;

	private static bool _running;

	private static Thread[] _threads;

	[ThreadStatic]
	private static bool _isInWorkerThread;

	internal static int ThreadCount { get; private set; }

	public static bool IsInWorkerThread => _isInWorkerThread;

	static ThreadQueue()
	{
		_stateSync = new object();
		_queueSync = new object();
		_queue = new Queue<Task>();
		_running = true;
		Start(1);
	}

	public static void Enqueue(Task task)
	{
		if (!_running)
		{
			Start();
		}
		lock (_queueSync)
		{
			_queue.Enqueue(task);
			Monitor.Pulse(_queueSync);
		}
	}

	public static void Enqueue(IList<Task> tasks)
	{
		if (!_running)
		{
			Start();
		}
		lock (_queueSync)
		{
			foreach (Task task in tasks)
			{
				_queue.Enqueue(task);
			}
			Monitor.PulseAll(_queueSync);
		}
	}

	private static void WorkerThreadStart()
	{
		_isInWorkerThread = true;
		while (_running)
		{
			Task task = null;
			lock (_queueSync)
			{
				if (!_running)
				{
					break;
				}
				if (_queue.Count > 0)
				{
					task = _queue.Dequeue();
				}
				else
				{
					Monitor.Wait(_queueSync);
				}
				goto IL_0054;
			}
			IL_0054:
			task?.Compute();
		}
		_isInWorkerThread = false;
	}

	public static void Start(int numberOfThreads)
	{
		lock (_stateSync)
		{
			numberOfThreads = Math.Max(1, Math.Min(1024, numberOfThreads));
			if (_threads != null)
			{
				if (_threads.Length == numberOfThreads)
				{
					return;
				}
				Shutdown();
			}
			ThreadCount = numberOfThreads;
			Start();
		}
	}

	public static void Start()
	{
		lock (_stateSync)
		{
			if (_threads == null)
			{
				_running = true;
				_threads = new Thread[ThreadCount];
				for (int i = 0; i < _threads.Length; i++)
				{
					_threads[i] = new Thread(WorkerThreadStart)
					{
						IsBackground = true
					};
					_threads[i].Start();
				}
			}
		}
	}

	public static void Shutdown()
	{
		lock (_stateSync)
		{
			if (_threads != null)
			{
				_running = false;
				lock (_queueSync)
				{
					Monitor.PulseAll(_queueSync);
				}
				Thread[] threads = _threads;
				foreach (Thread thread in threads)
				{
					thread.Join();
				}
				_threads = null;
			}
		}
	}
}
