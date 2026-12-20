using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NationalInstruments.Core.Platform.Restricted;

public class DragDropEventHandlerWrapper
{
	public static readonly DependencyProperty DragDropHandlerWrapperProperty = DependencyProperty.RegisterAttached("DragDropHandlerWrapper", typeof(DragDropEventHandlerWrapper), typeof(DragDrop), new PropertyMetadata((PropertyChangedCallback)null));

	private Collection<DragEventHandler> _dragEvents;

	internal DragDropEventHandlerWrapper()
	{
		_dragEvents = new Collection<DragEventHandler>();
	}

	internal IEnumerable<EventHandler<DragEventArgs>> GetEventHandlers(DragDropEventType eventType)
	{
		return from s in _dragEvents
			where s.Type.Equals(eventType)
			select s.Handler;
	}

	internal void AddEventHandler(DragDropEventType eventType, EventHandler<DragEventArgs> handler)
	{
		IEnumerable<DragEventHandler> source = _dragEvents.Where((DragEventHandler s) => s.AreEqual(handler));
		if (!source.Any())
		{
			DragEventHandler item = new DragEventHandler(handler, eventType);
			_dragEvents.Add(item);
		}
	}

	internal void RemoveEventHandler(DragDropEventType eventType, EventHandler<DragEventArgs> handler)
	{
		DragEventHandler wrappedHandler = new DragEventHandler(handler, eventType);
		IEnumerable<DragEventHandler> source = _dragEvents.Where((DragEventHandler s) => s.AreEqual(wrappedHandler));
		if (source.Any())
		{
			_dragEvents.Remove(source.First());
		}
	}

	internal static IEnumerable<EventHandler<DragEventArgs>> GetEventHandlers(DependencyObject target, DragDropEventType eventType)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (!(target.GetValue(DragDropHandlerWrapperProperty) is DragDropEventHandlerWrapper dragDropEventHandlerWrapper))
		{
			return null;
		}
		return dragDropEventHandlerWrapper.GetEventHandlers(eventType);
	}

	internal static void AddEventHandlerToTarget(DependencyObject target, DragDropEventType dragEvent, EventHandler<DragEventArgs> handler)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		DragDropEventHandlerWrapper dragDropEventHandlerWrapper = target.GetValue(DragDropHandlerWrapperProperty) as DragDropEventHandlerWrapper;
		if (dragDropEventHandlerWrapper == null)
		{
			dragDropEventHandlerWrapper = new DragDropEventHandlerWrapper();
			target.SetValue(DragDropHandlerWrapperProperty, (object)dragDropEventHandlerWrapper);
		}
		dragDropEventHandlerWrapper.AddEventHandler(dragEvent, handler);
	}

	internal static void RemoveEventHandlerFromTarget(DependencyObject target, DragDropEventType dragEvent, EventHandler<DragEventArgs> handler)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		if (target.GetValue(DragDropHandlerWrapperProperty) is DragDropEventHandlerWrapper dragDropEventHandlerWrapper)
		{
			dragDropEventHandlerWrapper.RemoveEventHandler(dragEvent, handler);
		}
	}

	static DragDropEventHandlerWrapper()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
	}
}
