using System;
using System.Threading;

namespace MathNet.Numerics.Threading;

internal class Task
{
	private readonly Action _body;

	public bool IsFaulted => Exception != null;

	public bool IsCompleted { get; private set; }

	public Exception Exception { get; set; }

	public Task(Action body)
	{
		if (body == null)
		{
			throw new ArgumentNullException("body");
		}
		_body = body;
	}

	protected Task()
	{
	}

	public void Compute()
	{
		try
		{
			DoCompute();
			IsCompleted = true;
		}
		catch (Exception exception)
		{
			Exception = exception;
		}
	}

	protected virtual void DoCompute()
	{
		_body();
	}

	public void Wait()
	{
		while (!IsCompleted && !IsFaulted)
		{
			Thread.Sleep(0);
		}
	}
}
internal class Task<TResult> : Task
{
	private readonly Func<object, TResult> _body;

	private readonly object _state;

	public TResult Result { get; private set; }

	public Task(Func<object, TResult> body, object state)
	{
		if (body == null)
		{
			throw new ArgumentNullException("body");
		}
		_state = state;
		_body = body;
	}

	protected override void DoCompute()
	{
		Result = _body(_state);
	}
}
