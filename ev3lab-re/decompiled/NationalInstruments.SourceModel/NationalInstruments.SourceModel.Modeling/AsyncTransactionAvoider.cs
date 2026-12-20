using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.SourceModel.Modeling;

[Export]
public class AsyncTransactionAvoider
{
	private object _lockObject = new object();

	private List<Action> _actionsAvoidingAsyncTransactions = new List<Action>();

	private int _numberAsyncTransactionsOutstanding;

	internal void NotifyBeginAsyncTransaction()
	{
		lock (_lockObject)
		{
			_numberAsyncTransactionsOutstanding++;
		}
	}

	internal void NotifyEndAsyncTransaction()
	{
		List<Action> list = null;
		lock (_lockObject)
		{
			_numberAsyncTransactionsOutstanding--;
			if (_numberAsyncTransactionsOutstanding < 0)
			{
				X3Log.DebugLog.Assert(condition: false, "_numberAsyncTransactionsOutstanding < 0");
				_numberAsyncTransactionsOutstanding = 0;
			}
			if (_numberAsyncTransactionsOutstanding == 0)
			{
				list = new List<Action>(_actionsAvoidingAsyncTransactions);
				_actionsAvoidingAsyncTransactions.Clear();
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (Action item in list)
		{
			item();
		}
	}

	public void DoActionWhenSafe(Action action)
	{
		bool flag = false;
		lock (_lockObject)
		{
			if (_numberAsyncTransactionsOutstanding != 0)
			{
				_actionsAvoidingAsyncTransactions.Add(action);
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			action();
		}
	}
}
