using System;

namespace NationalInstruments.Core.Platform.Restricted;

internal class DragEventHandler
{
	internal EventHandler<DragEventArgs> Handler { get; private set; }

	internal DragDropEventType Type { get; private set; }

	internal DragEventHandler(EventHandler<DragEventArgs> handler, DragDropEventType type)
	{
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		Handler = handler;
		Type = type;
	}

	internal bool AreEqual(object obj)
	{
		if (!(obj is DragEventHandler dragEventHandler))
		{
			if (!(obj is EventHandler<DragEventArgs> eventHandler))
			{
				return false;
			}
			return eventHandler.Equals(Handler);
		}
		if (dragEventHandler.Type.Equals(Type))
		{
			return dragEventHandler.Handler.Equals(Handler);
		}
		return false;
	}
}
