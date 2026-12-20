using System;
using System.Collections.Generic;
using System.Windows.Threading;
using Microsoft.Silverlight.Testing;
using Microsoft.Silverlight.Testing.Harness;
using NationalInstruments.Core.TestUtilities;

namespace NationalInstruments.X3.CompilerAutomatedTest;

internal class MiniTestHarness
{
	private DispatcherTimer _timer;

	private Queue<WorkItem> _nextSteps = new Queue<WorkItem>();

	public event EventHandler TestFinished;

	public void Start()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		DispatcherTimer val = new DispatcherTimer();
		val.Interval = EnumerableWorkItem.YieldInterval;
		_timer = val;
		_timer.Tick += HandleTimer;
		_timer.Start();
	}

	public virtual void EnqueueWorkItem(WorkItem workItem)
	{
		_nextSteps.Enqueue(workItem);
	}

	public virtual void EnqueueTestComplete()
	{
		EnqueueWorkItem(new CallbackWorkItem(TestComplete));
	}

	public virtual void TestComplete()
	{
		_timer.Stop();
		_timer.Tick -= HandleTimer;
		TestFinished?.Invoke(this, new EventArgs());
	}

	private void HandleTimer(object sender, EventArgs args)
	{
		if (_nextSteps.Count > 0)
		{
			WorkItem workItem = _nextSteps.Peek();
			if (!workItem.Invoke())
			{
				_nextSteps.Dequeue();
			}
		}
	}
}
