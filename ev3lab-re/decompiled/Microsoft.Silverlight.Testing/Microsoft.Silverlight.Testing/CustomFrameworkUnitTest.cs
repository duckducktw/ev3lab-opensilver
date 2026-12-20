using System;
using System.ComponentModel;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing;

public abstract class CustomFrameworkUnitTest
{
	public bool InterceptUnhandledExceptions
	{
		get
		{
			return UnitTestHarness.InterceptAllExceptions;
		}
		set
		{
			UnitTestHarness.InterceptAllExceptions = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public UnitTestHarness UnitTestHarness { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected CompositeWorkItem WorkItemContainer
	{
		get
		{
			if (UnitTestHarness.DispatcherStack.CurrentCompositeWorkItem != null && UnitTestHarness.DispatcherStack.CurrentCompositeWorkItem != null)
			{
				return UnitTestHarness.DispatcherStack.CurrentCompositeWorkItem;
			}
			throw new InvalidOperationException("The underlying dispatcher system that manages the test harness queue is not functioning properly.");
		}
	}

	public virtual void HandleException(Exception ex)
	{
		WorkItemContainer.WorkItemException(ex);
	}
}
