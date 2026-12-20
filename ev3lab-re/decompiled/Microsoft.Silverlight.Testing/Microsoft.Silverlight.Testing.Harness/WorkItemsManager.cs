using System;
using System.Collections.Generic;
using Microsoft.Silverlight.Testing.Properties;

namespace Microsoft.Silverlight.Testing.Harness;

public class WorkItemsManager
{
	private Stack<CompositeWorkItem> _stack;

	public CompositeWorkItem CurrentCompositeWorkItem
	{
		get
		{
			if (_stack.Count != 0)
			{
				return _stack.Peek();
			}
			return null;
		}
	}

	public WorkItemsManager()
	{
		_stack = new Stack<CompositeWorkItem>();
	}

	public void Push(CompositeWorkItem composite)
	{
		_stack.Push(composite);
	}

	public CompositeWorkItem Pop()
	{
		if (CurrentCompositeWorkItem == null)
		{
			throw new InvalidOperationException(UnitTestMessage.UnitTestHarness_RunNextStep_NoCompositeWorkItemsExist);
		}
		CompositeWorkItem compositeWorkItem = _stack.Peek();
		if (compositeWorkItem != null)
		{
			_stack.Pop();
		}
		return compositeWorkItem;
	}
}
