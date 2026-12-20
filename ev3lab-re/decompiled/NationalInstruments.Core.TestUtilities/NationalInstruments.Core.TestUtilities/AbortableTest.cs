using System;

namespace NationalInstruments.Core.TestUtilities;

public class AbortableTest
{
	private Action _testAction;

	private Action _onAbort;

	public AbortableTest(Action testAction, Action onAbort)
	{
		_testAction = testAction;
		_onAbort = onAbort;
	}

	public void Run()
	{
		bool flag = false;
		try
		{
			_testAction();
			flag = true;
		}
		finally
		{
			if (!flag)
			{
				_onAbort();
			}
		}
	}
}
