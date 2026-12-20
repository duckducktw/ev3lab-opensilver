using System;
using System.ComponentModel;
using Microsoft.Silverlight.Testing.Harness;
using Microsoft.Silverlight.Testing.Properties;

namespace Microsoft.Silverlight.Testing;

public class WorkItemTest : CustomFrameworkUnitTest
{
	public virtual void TestComplete()
	{
		WorkItemContainer.WorkItemCompleteInternal();
	}

	public virtual void EnqueueWorkItem(WorkItem testTaskObject)
	{
		if (UnitTestHarness.DispatcherStack.CurrentCompositeWorkItem != null)
		{
			UnitTestHarness.DispatcherStack.CurrentCompositeWorkItem.Enqueue(testTaskObject);
			return;
		}
		throw new InvalidOperationException(UnitTestMessage.WorkItemTest_EnqueueWorkItem_AsynchronousFeatureUnavailable);
	}

	public virtual void EnqueueDelay(TimeSpan delay)
	{
		EnqueueWorkItem(CreateDelay(delay));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkItem CreateDelay(TimeSpan delay)
	{
		return new SleepWorkItem(delay);
	}

	public virtual void EnqueueDelay(double milliseconds)
	{
		EnqueueDelay(TimeSpan.FromMilliseconds(milliseconds));
	}

	public virtual void EnqueueConditional(Func<bool> conditionalDelegate)
	{
		EnqueueWorkItem(CreateConditional(conditionalDelegate));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkItem CreateConditional(Func<bool> conditionalDelegate)
	{
		return new ConditionalWorkItem(conditionalDelegate);
	}

	public virtual void EnqueueTestComplete()
	{
		EnqueueCallback(TestComplete);
	}

	public virtual void EnqueueCallback(Action testCallbackDelegate)
	{
		EnqueueWorkItem(new CallbackWorkItem(testCallbackDelegate));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkItem CreateCallback(Action testCallbackDelegate)
	{
		return new CallbackWorkItem(testCallbackDelegate);
	}

	public void EnqueueCallback(params Action[] actions)
	{
		if (actions != null)
		{
			foreach (Action testCallbackDelegate in actions)
			{
				EnqueueCallback(testCallbackDelegate);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The Sleep method, composed of a EnqueueDelay and EnqueueCallback method call, is obsolete and will be replaced in a future test framework release.")]
	public virtual void Sleep(int sleepMillisecondsMinimum, Action testCallback)
	{
		EnqueueDelay(sleepMillisecondsMinimum);
		EnqueueCallback(testCallback);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The Enqueue method is redundant with EnqueueCallback. Enqueue will be removed in a future release.")]
	public virtual void Enqueue(Action action)
	{
		EnqueueCallback(action);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The EnqueueSleep API has been renamed to EnqueueDelay. The EnqueueSleep method will be removed from a future release.")]
	public virtual void EnqueueSleep(int sleepMillisecondsMinimum)
	{
		EnqueueDelay(sleepMillisecondsMinimum);
	}
}
