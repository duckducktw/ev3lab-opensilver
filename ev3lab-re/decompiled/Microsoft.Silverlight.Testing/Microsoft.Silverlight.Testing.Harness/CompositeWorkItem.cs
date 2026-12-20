using System;
using System.Collections.Generic;
using Microsoft.Silverlight.Testing.Properties;

namespace Microsoft.Silverlight.Testing.Harness;

public class CompositeWorkItem : WorkItem
{
	private Queue<WorkItem> _children;

	private bool _finishWhenEmpty;

	private bool _invoked;

	public bool FinishWhenEmpty
	{
		get
		{
			return _finishWhenEmpty;
		}
		protected set
		{
			_finishWhenEmpty = value;
		}
	}

	public bool RemainingWork => _children.Count > 0;

	public override bool CanExecuteImmediately
	{
		get
		{
			return base.CanExecuteImmediately;
		}
		set
		{
		}
	}

	public event EventHandler Complete;

	public event EventHandler<UnhandledExceptionEventArgs> UnhandledException;

	public CompositeWorkItem()
	{
		_children = new Queue<WorkItem>();
		_finishWhenEmpty = true;
	}

	protected virtual void FirstInvoke()
	{
	}

	public override bool Invoke()
	{
		bool flag = false;
		bool flag2;
		do
		{
			flag2 = Invoke(out var usedWorkItem);
			if (usedWorkItem != null)
			{
				flag = usedWorkItem.CanExecuteImmediately;
			}
		}
		while (flag2 && flag);
		return flag2;
	}

	private bool Invoke(out WorkItem usedWorkItem)
	{
		usedWorkItem = null;
		if (!_invoked)
		{
			_invoked = true;
			FirstInvoke();
		}
		if (IsComplete)
		{
			ClearChildren();
			return false;
		}
		if (!RemainingWork && _finishWhenEmpty)
		{
			ClearChildren();
			WorkItemComplete();
			return false;
		}
		if (!RemainingWork)
		{
			return true;
		}
		WorkItem workItem = Peek();
		if (workItem == null)
		{
			throw new InvalidOperationException(UnitTestMessage.CompositeWorkItem_Invoke_NoRemainingWorkItems);
		}
		usedWorkItem = workItem;
		bool flag = true;
		try
		{
			flag = workItem.Invoke();
		}
		catch (Exception exception)
		{
			flag = false;
			OnUnhandledException(exception);
		}
		finally
		{
			if (!flag)
			{
				if (RemainingWork)
				{
					Dequeue();
				}
				else
				{
					WorkItemComplete();
				}
			}
		}
		return true;
	}

	protected void ClearChildren()
	{
		_children.Clear();
	}

	public WorkItem Dequeue()
	{
		return _children.Dequeue();
	}

	public void Enqueue(WorkItem item)
	{
		_children.Enqueue(item);
	}

	public void EnqueueQuick(WorkItem item)
	{
		item.CanExecuteImmediately = true;
		Enqueue(item);
	}

	public void EnqueueQuick(Action action)
	{
		EnqueueQuick(new CallbackWorkItem(action));
	}

	public void Enqueue(Action action)
	{
		Enqueue(new CallbackWorkItem(action));
	}

	public WorkItem Peek()
	{
		return _children.Peek();
	}

	protected override void WorkItemComplete()
	{
		base.WorkItemComplete();
		OnComplete(EventArgs.Empty);
	}

	internal virtual void WorkItemCompleteInternal()
	{
		WorkItemComplete();
	}

	internal virtual void WorkItemException(Exception e)
	{
		OnUnhandledException(e);
		WorkItemComplete();
	}

	protected virtual void OnComplete(EventArgs e)
	{
		Complete?.Invoke(this, e);
	}

	protected virtual void OnUnhandledException(Exception exception)
	{
		UnhandledException?.Invoke(this, new UnhandledExceptionEventArgs(exception, isTerminating: false));
	}
}
