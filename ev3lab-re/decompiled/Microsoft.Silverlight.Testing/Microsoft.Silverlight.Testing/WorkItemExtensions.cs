using System;

namespace Microsoft.Silverlight.Testing;

internal static class WorkItemExtensions
{
	public static void EnqueueQuickWorkItem(this WorkItemTest test, WorkItem workItem)
	{
		workItem.CanExecuteImmediately = true;
		test.EnqueueWorkItem(workItem);
	}

	public static void EnqueueQuickCallback(this WorkItemTest test, Action callback)
	{
		test.EnqueueQuickWorkItem(test.CreateCallback(callback));
	}

	public static void EnqueueQuickConditional(this WorkItemTest test, Func<bool> conditional)
	{
		test.EnqueueQuickWorkItem(test.CreateConditional(conditional));
	}
}
