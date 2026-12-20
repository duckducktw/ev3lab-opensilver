using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class CallbackWorkItem : WorkItem
{
	private Action _action;

	public CallbackWorkItem(Action callback)
	{
		_action = callback;
	}

	public override bool Invoke()
	{
		_action();
		WorkItemComplete();
		return base.Invoke();
	}
}
