using System;
using System.Windows.Input;

namespace NationalInstruments.Controls.Internal;

internal static class Throttle
{
	public static MouseEventHandler MouseEvent(EventHandler<MouseEventArgs> eventHandler)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		return Throttle.Event<MouseEventArgs>(eventHandler).Invoke;
	}

	public static EventHandler<TEventArgs> Event<TEventArgs>(EventHandler<TEventArgs> eventHandler) where TEventArgs : EventArgs
	{
		return ToReferenceEvent(eventHandler, WeakEvent.CreateCompositionTargetRenderingListener);
	}

	internal static EventHandler<TEventArgs> ToReferenceEvent<TEventArgs>(EventHandler<TEventArgs> eventHandler, Func<EventHandler<EventArgs>, IDisposable> referenceEvent) where TEventArgs : EventArgs
	{
		IDisposable referenceEventListener = null;
		EventHandler<EventArgs> referenceEventHandler = (object param0, EventArgs param1) =>
		{
			referenceEventListener.Dispose();
			referenceEventListener = null;
		};
		return (object s, TEventArgs e) =>
		{
			if (referenceEventListener == null)
			{
				eventHandler(s, e);
				referenceEventListener = referenceEvent(referenceEventHandler);
			}
		};
	}
}
