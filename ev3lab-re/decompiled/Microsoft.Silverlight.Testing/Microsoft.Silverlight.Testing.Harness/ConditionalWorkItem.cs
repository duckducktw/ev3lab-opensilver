using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class ConditionalWorkItem : WorkItem
{
	private Func<bool> _delegate;

	public ConditionalWorkItem(Func<bool> conditionalMethod)
	{
		_delegate = conditionalMethod;
	}

	public override bool Invoke()
	{
		if (_delegate())
		{
			WorkItemComplete();
		}
		return base.Invoke();
	}
}
