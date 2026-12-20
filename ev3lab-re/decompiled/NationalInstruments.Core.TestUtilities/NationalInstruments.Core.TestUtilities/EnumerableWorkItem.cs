using System;
using System.Collections.Generic;
using Microsoft.Silverlight.Testing;
using Microsoft.Silverlight.Testing.Harness;

namespace NationalInstruments.Core.TestUtilities;

public class EnumerableWorkItem : WorkItem
{
	public static readonly TimeSpan YieldInterval = TimeSpan.FromMilliseconds(10.0);

	private Func<IEnumerable<int>> _delegate;

	private IEnumerator<int> _enumerator;

	private SleepWorkItem _sleepItem;

	public EnumerableWorkItem(Func<IEnumerable<int>> conditionalMethod)
	{
		_delegate = conditionalMethod;
		_enumerator = _delegate().GetEnumerator();
	}

	public override bool Invoke()
	{
		if (_sleepItem == null)
		{
			_sleepItem = new SleepWorkItem(YieldInterval);
		}
		if (!_sleepItem.Invoke())
		{
			_sleepItem = null;
			if (!_enumerator.MoveNext())
			{
				WorkItemComplete();
			}
		}
		return base.Invoke();
	}
}
