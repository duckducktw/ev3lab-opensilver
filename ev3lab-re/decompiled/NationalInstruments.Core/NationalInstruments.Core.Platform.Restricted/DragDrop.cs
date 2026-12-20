using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.Core.Platform.Restricted;

public static class DragDrop
{
	private static Collection<UIElement> _droppableTargets = new Collection<UIElement>();

	private static DragDropEffects _effects;

	private static IDataObject _data;

	private static UIPosition _previousMousePosition;

	private static List<UIElement> _previousElements = new List<UIElement>();

	private static DragEventArgs _currentArgs;

	public static readonly DependencyProperty AllowDropProperty = DependencyProperty.RegisterAttached("AllowDrop", typeof(bool), typeof(DragDrop), new PropertyMetadata((PropertyChangedCallback)null));

	internal static DragDropOverlay Overlay { get; set; }

	public static void Reset()
	{
		_previousMousePosition = null;
		_droppableTargets.Clear();
		_data = null;
		_previousElements.Clear();
		_currentArgs = null;
		Overlay = null;
	}

	public static void AddPreviewDragEnterHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.AddEventHandlerToTarget(element, DragDropEventType.PreviewDragEnter, handler);
	}

	public static void AddDragEnterHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.AddEventHandlerToTarget(element, DragDropEventType.DragEnter, handler);
	}

	public static void AddPreviewDragLeaveHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.AddEventHandlerToTarget(element, DragDropEventType.PreviewDragLeave, handler);
	}

	public static void AddDragLeaveHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.AddEventHandlerToTarget(element, DragDropEventType.DragLeave, handler);
	}

	public static void AddPreviewDragOverHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.AddEventHandlerToTarget(element, DragDropEventType.PreviewDragOver, handler);
	}

	public static void AddDragOverHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.AddEventHandlerToTarget(element, DragDropEventType.DragOver, handler);
	}

	public static void AddPreviewDropHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.AddEventHandlerToTarget(element, DragDropEventType.PreviewDrop, handler);
	}

	public static void AddDropHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.AddEventHandlerToTarget(element, DragDropEventType.Drop, handler);
	}

	public static void RemovePreviewDragEnterHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.RemoveEventHandlerFromTarget(element, DragDropEventType.PreviewDragEnter, handler);
	}

	public static void RemoveDragEnterHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.RemoveEventHandlerFromTarget(element, DragDropEventType.DragEnter, handler);
	}

	public static void RemovePreviewDragLeaveHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.RemoveEventHandlerFromTarget(element, DragDropEventType.PreviewDragLeave, handler);
	}

	public static void RemoveDragLeaveHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.RemoveEventHandlerFromTarget(element, DragDropEventType.DragLeave, handler);
	}

	public static void RemovePreviewDragOverHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.RemoveEventHandlerFromTarget(element, DragDropEventType.PreviewDragOver, handler);
	}

	public static void RemoveDragOverHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.RemoveEventHandlerFromTarget(element, DragDropEventType.DragOver, handler);
	}

	public static void RemovePreviewDropHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.RemoveEventHandlerFromTarget(element, DragDropEventType.PreviewDrop, handler);
	}

	public static void RemoveDropHandler(DependencyObject element, EventHandler<DragEventArgs> handler)
	{
		DragDropEventHandlerWrapper.RemoveEventHandlerFromTarget(element, DragDropEventType.Drop, handler);
	}

	public static void AllowDrop(DependencyObject element, bool value)
	{
		element.SetValue(AllowDropProperty, (object)value);
	}

	public static bool GetAllowDrop(DependencyObject element)
	{
		return (bool)element.GetValue(AllowDropProperty);
	}

	public static void DoDragDrop(DependencyObject dragSource, object data, DragDropEffects allowedEffects, Action<DragDropEffects> dragComplete)
	{
		UIElement val = (UIElement)(object)((dragSource is UIElement) ? dragSource : null);
		if (val != null)
		{
			val.ReleaseMouseCapture();
		}
		if (dragSource == null)
		{
			throw new ArgumentNullException("dragSource");
		}
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		Overlay = DragDropOverlay.GetDragDropOverlay(dragSource);
		if (Overlay == null)
		{
			throw new ArgumentException("DragSource must be a descendant of rootvisual.");
		}
		DragDropSupport.InDragDrop = true;
		Overlay.BeginRouting((DragDropEffects e) =>
		{
			if (dragComplete != null)
			{
				dragComplete(e);
			}
			DragDropSupport.InDragDrop = false;
		});
		if (data is IDataObject)
		{
			_data = data as IDataObject;
		}
		else if (data is string)
		{
			_data = new DataObject("System.String", data);
		}
		else
		{
			_data = new DataObject(data.GetType(), data);
		}
		_effects = allowedEffects;
	}

	private static void DoDragLeave(List<UIElement> elements)
	{
		DoDragDropBehavior(elements, DragDropEventType.PreviewDragLeave, DragDropEventType.DragLeave);
	}

	private static void DoDragOver(List<UIElement> elements)
	{
		DoDragDropBehavior(elements, DragDropEventType.PreviewDragOver, DragDropEventType.DragOver);
	}

	private static void DoDragDrop(List<UIElement> elements)
	{
		DoDragDropBehavior(elements, DragDropEventType.PreviewDrop, DragDropEventType.Drop);
	}

	private static void DoDragEnter(List<UIElement> elements)
	{
		DoDragDropBehavior(elements, DragDropEventType.PreviewDragEnter, DragDropEventType.DragEnter);
	}

	private static void DoDragMove(IEnumerable<UIElement> elements)
	{
		List<UIElement> bothElemsOnly = new List<UIElement>(_previousElements.Intersect(elements));
		List<UIElement> elements2 = new List<UIElement>(elements.Where((UIElement s) => !bothElemsOnly.Contains(s)));
		List<UIElement> elements3 = new List<UIElement>(_previousElements.Where((UIElement s) => !bothElemsOnly.Contains(s)));
		DoDragLeave(elements3);
		DoDragEnter(elements2);
		DoDragOver(bothElemsOnly);
	}

	private static void DoDragDropBehavior(List<UIElement> elements, DragDropEventType previewEventType, DragDropEventType eventType)
	{
		if (elements.Count > 0)
		{
			_currentArgs.Handled = false;
			_ = elements[elements.Count - 1];
			FireDragDropEvent(elements, _currentArgs, previewEventType);
			if (!_currentArgs.Handled)
			{
				FireDragDropEvent(Enumerable.Reverse(elements), _currentArgs, eventType);
			}
		}
	}

	private static void FireDragDropEvent(IEnumerable<UIElement> elements, DragEventArgs args, DragDropEventType dragDropEventType)
	{
		foreach (UIElement element in elements)
		{
			IEnumerable<EventHandler<DragEventArgs>> eventHandlers = DragDropEventHandlerWrapper.GetEventHandlers((DependencyObject)(object)element, dragDropEventType);
			if (eventHandlers == null)
			{
				continue;
			}
			EventHandler<DragEventArgs>[] array = eventHandlers.ToArray();
			foreach (EventHandler<DragEventArgs> eventHandler in array)
			{
				eventHandler(element, args);
				if (args.Handled)
				{
					return;
				}
			}
		}
	}

	private static List<UIElement> BuildElementList(object sender, UIPosition position)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		List<UIElement> list = new List<UIElement>();
		try
		{
			UIElement rootVisual = UIHelpers.RootVisual;
			Point position2 = position.GetPosition(rootVisual);
			if (_previousMousePosition != null)
			{
				if (position2.X == 0.0 && position2.Y == 0.0)
				{
					position = _previousMousePosition;
				}
				for (DependencyObject val = (DependencyObject)(object)VisualTreeWalker.GetElementsAtCoordinates(position, rootVisual).FirstOrDefault((UIElement ui) => !UIHelpers.GetHitTestOverlay((DependencyObject)(object)ui)); val != null; val = VisualTreeWalker.GetParent(val))
				{
					if (GetAllowDrop(val) && val is UIElement)
					{
						list.Insert(0, (UIElement)val);
					}
				}
			}
		}
		catch (ArgumentException)
		{
			return null;
		}
		return list;
	}

	internal static DragDropEffects TranslateMouseMove(object sender, UIPosition mousePosition)
	{
		_currentArgs = new DragEventArgs(_data, mousePosition, sender, _effects);
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)((sender is DependencyObject) ? sender : null));
		if (parent != null)
		{
			List<UIElement> list = BuildElementList(sender, mousePosition);
			if (list != null)
			{
				DoDragMove(list);
				_previousElements = list;
			}
		}
		_previousMousePosition = mousePosition;
		return _currentArgs.Effects;
	}

	internal static DragDropEffects TranslateMouseLeftButtonUp(object sender, UIPosition mousePosition)
	{
		_currentArgs = new DragEventArgs(_data, mousePosition, sender, _effects);
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)((sender is DependencyObject) ? sender : null));
		if (parent != null)
		{
			List<UIElement> list = BuildElementList(sender, mousePosition);
			if (list != null)
			{
				DoDragDrop(list);
			}
		}
		FinishDragDrop();
		_previousMousePosition = mousePosition;
		return _currentArgs.Effects;
	}

	internal static void FinishDragDrop()
	{
		if (Overlay != null)
		{
			_previousElements.Clear();
			Overlay.EndRouting();
			Overlay = null;
		}
	}

	internal static DragDropEffects TranslateMouseLeftButtonDown(object sender, UIPosition mousePosition)
	{
		_currentArgs = new DragEventArgs(_data, mousePosition, sender, _effects);
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)((sender is DependencyObject) ? sender : null));
		if (parent != null)
		{
			List<UIElement> list = BuildElementList(sender, mousePosition);
			if (list != null)
			{
				DoDragDrop(list);
			}
		}
		FinishDragDrop();
		_previousMousePosition = mousePosition;
		return _currentArgs.Effects;
	}

	internal static DragDropEffects TranslateMouseLeave(object sender, UIPosition mousePosition)
	{
		_currentArgs = new DragEventArgs(_data, mousePosition, sender, _effects);
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)((sender is DependencyObject) ? sender : null));
		if (parent != null)
		{
			List<UIElement> list = BuildElementList(sender, mousePosition);
			if (list != null)
			{
				DoDragLeave(list);
				_previousElements = list;
			}
		}
		FinishDragDrop();
		return _currentArgs.Effects;
	}

	internal static DragDropEffects TranslateMouseEnter(object sender, UIPosition mousePosition)
	{
		_currentArgs = new DragEventArgs(_data, mousePosition, sender, _effects);
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)((sender is DependencyObject) ? sender : null));
		if (parent != null)
		{
			List<UIElement> list = BuildElementList(sender, mousePosition);
			if (list != null)
			{
				DoDragEnter(list);
				_previousElements = list;
			}
		}
		return _currentArgs.Effects;
	}

	static DragDrop()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
	}
}
