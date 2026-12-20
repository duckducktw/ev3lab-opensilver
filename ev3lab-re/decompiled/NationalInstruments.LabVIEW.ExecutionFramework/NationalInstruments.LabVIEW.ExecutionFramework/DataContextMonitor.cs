using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

internal static class DataContextMonitor
{
	private static TimeSpan _timerInterval;

	private static DispatcherTimer _timer;

	private static EventHandler _callback;

	private static List<IDataContext> _contexts;

	public static void Register(IDataContext context)
	{
		lock (_contexts)
		{
			_contexts.Add(context);
			if (_contexts.Count == 1)
			{
				CompositionTarget.Rendering += _callback;
				_timer.Start();
			}
		}
	}

	public static void Unregister(IDataContext context)
	{
		lock (_contexts)
		{
			_contexts.Remove(context);
			if (_contexts.Count == 0)
			{
				CompositionTarget.Rendering -= _callback;
				_timer.Stop();
			}
		}
	}

	static DataContextMonitor()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		_timerInterval = new TimeSpan(0, 0, 1);
		_timer = null;
		_callback = RenderingCallback;
		_contexts = new List<IDataContext>();
		_timer = new DispatcherTimer();
		_timer.Interval = _timerInterval;
		_timer.Tick += TimerElapsed;
	}

	private static void TimerElapsed(object sender, EventArgs e)
	{
		FireNotifications();
	}

	private static void RenderingCallback(object sender, EventArgs e)
	{
		FireNotifications();
		_timer.Interval = _timerInterval;
	}

	private static void FireNotifications()
	{
		IList<IDataContext> list;
		lock (_contexts)
		{
			list = _contexts.ToArray();
		}
		foreach (IDataContext item in list)
		{
			item.FireDataContextChangedEvents();
		}
	}
}
