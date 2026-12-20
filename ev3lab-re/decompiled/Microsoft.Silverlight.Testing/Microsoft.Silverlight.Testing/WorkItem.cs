namespace Microsoft.Silverlight.Testing;

public abstract class WorkItem
{
	private bool _canExecuteImmediately;

	public bool IsComplete { get; protected set; }

	public virtual bool CanExecuteImmediately
	{
		get
		{
			return _canExecuteImmediately;
		}
		set
		{
			_canExecuteImmediately = value;
		}
	}

	public virtual bool Invoke()
	{
		return !IsComplete;
	}

	protected virtual void WorkItemComplete()
	{
		IsComplete = true;
	}
}
