using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Designtime", Justification = "TODO")]
public class DesigntimeCanvas : Canvas
{
	private class EventHandlerManager : IDisposable
	{
		private DependencyObject _target;

		private DependencyProperty _property;

		private object _handler;

		private bool _disposed;

		internal EventHandlerManager(DependencyObject target, DependencyProperty property, object handler)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			_target = target;
			_property = property;
			_handler = handler;
			FrameworkElement val = (FrameworkElement)(object)((target is FrameworkElement) ? target : null);
			if (val != null)
			{
				val.Loaded += HandlerTargetLoaded;
				val.Unloaded += HandlerTargetUnloaded;
			}
			target.SetValue(property, handler);
		}

		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handler", Justification = "TODO")]
		internal bool Matches(DependencyObject target, DependencyProperty property, object handler)
		{
			if (object.ReferenceEquals(_target, target))
			{
				return object.ReferenceEquals(_property, property);
			}
			return false;
		}

		private void HandlerTargetUnloaded(object sender, RoutedEventArgs e)
		{
			if (!_disposed)
			{
				_target.ClearValue(_property);
			}
		}

		private void HandlerTargetLoaded(object sender, RoutedEventArgs e)
		{
			if (!_disposed)
			{
				_target.SetValue(_property, _handler);
			}
		}

		public void Dispose()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			if (!_disposed)
			{
				_disposed = true;
				DependencyObject target = _target;
				FrameworkElement val = (FrameworkElement)(object)((target is FrameworkElement) ? target : null);
				if (val != null)
				{
					val.Loaded -= HandlerTargetLoaded;
					val.Unloaded -= HandlerTargetUnloaded;
				}
				_target.ClearValue(_property);
				GC.SuppressFinalize(this);
			}
		}
	}

	private const int DoubleClickThreshold = 400;

	public static readonly DependencyProperty PreviewMouseLeftButtonDownProperty = DependencyProperty.RegisterAttached("PreviewMouseLeftButtonDown", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewMouseLeftButtonUpProperty = DependencyProperty.RegisterAttached("PreviewMouseLeftButtonUp", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewMouseRightButtonDownProperty = DependencyProperty.RegisterAttached("PreviewMouseRightButtonDown", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewMouseRightButtonUpProperty = DependencyProperty.RegisterAttached("PreviewMouseRightButtonUp", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MouseLeftButtonDownProperty = DependencyProperty.RegisterAttached("MouseLeftButtonDown", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MouseLeftButtonUpProperty = DependencyProperty.RegisterAttached("MouseLeftButtonUp", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MouseRightButtonDownProperty = DependencyProperty.RegisterAttached("MouseRightButtonDown", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MouseRightButtonUpProperty = DependencyProperty.RegisterAttached("MouseRightButtonUp", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewMouseDoubleClickProperty = DependencyProperty.RegisterAttached("PreviewMouseDoubleClick", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MouseDoubleClickProperty = DependencyProperty.RegisterAttached("MouseDoubleClick", typeof(MouseButtonEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewMouseMoveProperty = DependencyProperty.RegisterAttached("PreviewMouseMove", typeof(MouseEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MouseMoveProperty = DependencyProperty.RegisterAttached("MouseMove", typeof(MouseEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewMouseEnterProperty = DependencyProperty.RegisterAttached("PreviewMouseEnter", typeof(MouseEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewMouseLeaveProperty = DependencyProperty.RegisterAttached("PreviewMouseLeave", typeof(MouseEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MouseEnterProperty = DependencyProperty.RegisterAttached("MouseEnter", typeof(MouseEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MouseLeaveProperty = DependencyProperty.RegisterAttached("MouseLeave", typeof(MouseEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewKeyDownProperty = DependencyProperty.RegisterAttached("PreviewKeyDown", typeof(KeyEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewKeyUpProperty = DependencyProperty.RegisterAttached("PreviewKeyUp", typeof(KeyEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty KeyDownProperty = DependencyProperty.RegisterAttached("KeyDown", typeof(KeyEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty KeyUpProperty = DependencyProperty.RegisterAttached("KeyUp", typeof(KeyEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty CustomCursorProperty = DependencyProperty.RegisterAttached("CustomCursor", typeof(ImageSource), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "HotSpot", Justification = "TODO")]
	public static readonly DependencyProperty CustomCursorHotSpotProperty = DependencyProperty.RegisterAttached("CustomCursorHotSpot", typeof(Point?), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PreviewTextInputProperty = DependencyProperty.RegisterAttached("PreviewTextInput", typeof(TextCompositionEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty TextInputProperty = DependencyProperty.RegisterAttached("TextInput", typeof(TextCompositionEventHandler), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty EventHandlersProperty = DependencyProperty.RegisterAttached("EventHandlers", typeof(List<EventHandlerManager>), typeof(DesigntimeCanvas), new PropertyMetadata((PropertyChangedCallback)null));

	private static bool _mouseEventHandledValue;

	private UIElement _customCursor;

	private UIElement _eventRoot;

	private int _lastMouseLeftButtonTime;

	private Point? _lastMouseLeftButtonPosition;

	private bool _didMouseDoubleClick;

	private ImageSource _lastCustomCursor;

	private WeakReference _forceCursorOwner;

	private DispatcherTimer _moveTimer;

	private bool _isMouseOverUs;

	private bool _routeEvents = true;

	private CustomCursorAdorner _cursorAdorner;

	private MouseEventArgs _lastMoveEvent;

	private int _lastMoveTimeSkipCountUpdate;

	private int _moveTimeSkipCount;

	private int _currentMoveTimerSkip;

	public static object OriginalSource { get; set; }

	public static UIElement Captured { get; private set; }

	public static bool MouseEventHandled
	{
		get
		{
			if (MouseHelper.ActiveMouseEvent != null)
			{
				MouseEventArgs activeMouseEvent = MouseHelper.ActiveMouseEvent;
				MouseButtonEventArgs e = (MouseButtonEventArgs)(object)((activeMouseEvent is MouseButtonEventArgs) ? activeMouseEvent : null);
				if (e != null)
				{
					return e.Handled;
				}
			}
			return _mouseEventHandledValue;
		}
		set
		{
			if (MouseHelper.ActiveMouseEvent != null)
			{
				MouseEventArgs activeMouseEvent = MouseHelper.ActiveMouseEvent;
				MouseButtonEventArgs e = (MouseButtonEventArgs)(object)((activeMouseEvent is MouseButtonEventArgs) ? activeMouseEvent : null);
				if (e != null)
				{
					e.Handled = value;
				}
			}
			_mouseEventHandledValue = value;
		}
	}

	public bool EnableEventRouting
	{
		get
		{
			return _routeEvents;
		}
		set
		{
			if (_routeEvents != value)
			{
				_routeEvents = value;
				((UIElement)this).Visibility = (!value ? Visibility.Collapsed : Visibility.Visible);
			}
		}
	}

	private UIElement CustomCursor
	{
		get
		{
			return _customCursor;
		}
		set
		{
			_customCursor = value;
			if (_customCursor != null)
			{
				_customCursor.IsHitTestVisible = false;
			}
		}
	}

	private IEnumerable<UIElement> LastMouseHitTest { get; set; }

	private static List<EventHandlerManager> GetEventHandlers(DependencyObject d)
	{
		List<EventHandlerManager> list = d.GetValue(EventHandlersProperty) as List<EventHandlerManager>;
		if (list == null)
		{
			list = new List<EventHandlerManager>();
			d.SetValue(EventHandlersProperty, (object)list);
		}
		return list;
	}

	private static EventHandlerManager GetMatchingHandler(DependencyObject target, DependencyProperty property, object handler)
	{
		List<EventHandlerManager> eventHandlers = GetEventHandlers(target);
		foreach (EventHandlerManager item in eventHandlers)
		{
			if (item.Matches(target, property, handler))
			{
				return item;
			}
		}
		return null;
	}

	private static void UnregisterHandler(DependencyObject target, DependencyProperty property, object handler)
	{
		if (target.GetValue(property) != null)
		{
			EventHandlerManager matchingHandler = GetMatchingHandler(target, property, handler);
			if (matchingHandler != null)
			{
				matchingHandler.Dispose();
				GetEventHandlers(target).Remove(matchingHandler);
			}
		}
	}

	private static void RegisterHandler(DependencyObject target, DependencyProperty property, object handler)
	{
		EventHandlerManager matchingHandler = GetMatchingHandler(target, property, handler);
		if (matchingHandler == null)
		{
			GetEventHandlers(target).Add(new EventHandlerManager(target, property, handler));
		}
	}

	public static void AddPreviewMouseLeftButtonDown(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, PreviewMouseLeftButtonDownProperty, handler);
	}

	public static void ClearPreviewMouseLeftButtonDown(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, PreviewMouseLeftButtonDownProperty, handler);
	}

	public static void AddPreviewMouseRightButtonDown(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, PreviewMouseRightButtonDownProperty, handler);
	}

	public static void ClearPreviewMouseRightButtonDown(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, PreviewMouseRightButtonDownProperty, handler);
	}

	public static void AddPreviewMouseLeftButtonUp(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, PreviewMouseLeftButtonUpProperty, handler);
	}

	public static void ClearPreviewMouseLeftButtonUp(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, PreviewMouseLeftButtonUpProperty, handler);
	}

	public static void AddPreviewMouseRightButtonUp(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, PreviewMouseRightButtonUpProperty, handler);
	}

	public static void ClearPreviewMouseRightButtonUp(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, PreviewMouseRightButtonUpProperty, handler);
	}

	public static void AddMouseLeftButtonDown(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, MouseLeftButtonDownProperty, handler);
	}

	public static void ClearMouseLeftButtonDown(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, MouseLeftButtonDownProperty, handler);
	}

	public static void AddMouseRightButtonDown(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, MouseRightButtonDownProperty, handler);
	}

	public static void ClearMouseRightButtonDown(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, MouseRightButtonDownProperty, handler);
	}

	public static void AddMouseLeftButtonUp(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, MouseLeftButtonUpProperty, handler);
	}

	public static void ClearMouseLeftButtonUp(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, MouseLeftButtonUpProperty, handler);
	}

	public static void AddMouseRightButtonUp(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, MouseRightButtonUpProperty, handler);
	}

	public static void ClearMouseRightButtonUp(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, MouseRightButtonUpProperty, handler);
	}

	public static void AddPreviewMouseMove(DependencyObject target, MouseEventHandler handler)
	{
		RegisterHandler(target, PreviewMouseMoveProperty, handler);
	}

	public static void ClearPreviewMouseMove(DependencyObject target, MouseEventHandler handler)
	{
		UnregisterHandler(target, PreviewMouseMoveProperty, handler);
	}

	public static void AddMouseMove(DependencyObject target, MouseEventHandler handler)
	{
		RegisterHandler(target, MouseMoveProperty, handler);
	}

	public static void ClearMouseMove(DependencyObject target, MouseEventHandler handler)
	{
		UnregisterHandler(target, MouseMoveProperty, handler);
	}

	public static void AddPreviewMouseEnter(DependencyObject target, MouseEventHandler handler)
	{
		RegisterHandler(target, PreviewMouseEnterProperty, handler);
	}

	public static void ClearPreviewMouseEnter(DependencyObject target, MouseEventHandler handler)
	{
		UnregisterHandler(target, PreviewMouseEnterProperty, handler);
	}

	public static void AddPreviewMouseLeave(DependencyObject target, MouseEventHandler handler)
	{
		RegisterHandler(target, PreviewMouseLeaveProperty, handler);
	}

	public static void ClearPreviewMouseLeave(DependencyObject target, MouseEventHandler handler)
	{
		UnregisterHandler(target, PreviewMouseLeaveProperty, handler);
	}

	public static void AddMouseEnter(DependencyObject target, MouseEventHandler handler)
	{
		RegisterHandler(target, MouseEnterProperty, handler);
	}

	public static void ClearMouseEnter(DependencyObject target, MouseEventHandler handler)
	{
		UnregisterHandler(target, MouseEnterProperty, handler);
	}

	public static void AddMouseLeave(DependencyObject target, MouseEventHandler handler)
	{
		RegisterHandler(target, MouseLeaveProperty, handler);
	}

	public static void ClearMouseLeave(DependencyObject target, MouseEventHandler handler)
	{
		UnregisterHandler(target, MouseLeaveProperty, handler);
	}

	public static void AddPreviewKeyDown(DependencyObject target, KeyEventHandler handler)
	{
		RegisterHandler(target, PreviewKeyDownProperty, handler);
	}

	public static void ClearPreviewKeyDown(DependencyObject target, KeyEventHandler handler)
	{
		UnregisterHandler(target, PreviewKeyDownProperty, handler);
	}

	public static void AddPreviewKeyUp(DependencyObject target, KeyEventHandler handler)
	{
		RegisterHandler(target, PreviewKeyUpProperty, handler);
	}

	public static void ClearPreviewKeyUp(DependencyObject target, KeyEventHandler handler)
	{
		UnregisterHandler(target, PreviewKeyUpProperty, handler);
	}

	public static void AddKeyDown(DependencyObject target, KeyEventHandler handler)
	{
		RegisterHandler(target, KeyDownProperty, handler);
	}

	public static void ClearKeyDown(DependencyObject target, KeyEventHandler handler)
	{
		UnregisterHandler(target, KeyDownProperty, handler);
	}

	public static void AddKeyUp(DependencyObject target, KeyEventHandler handler)
	{
		RegisterHandler(target, KeyUpProperty, handler);
	}

	public static void ClearKeyUp(DependencyObject target, KeyEventHandler handler)
	{
		UnregisterHandler(target, KeyUpProperty, handler);
	}

	public static void AddPreviewMouseDoubleClick(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, PreviewMouseDoubleClickProperty, handler);
	}

	public static void ClearPreviewMouseDoubleClick(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, PreviewMouseDoubleClickProperty, handler);
	}

	public static void AddMouseDoubleClick(DependencyObject target, MouseButtonEventHandler handler)
	{
		RegisterHandler(target, MouseDoubleClickProperty, handler);
	}

	public static void ClearMouseDoubleClick(DependencyObject target, MouseButtonEventHandler handler)
	{
		UnregisterHandler(target, MouseDoubleClickProperty, handler);
	}

	public static void AddPreviewTextInput(DependencyObject target, TextCompositionEventHandler handler)
	{
		RegisterHandler(target, PreviewTextInputProperty, handler);
	}

	public static void ClearPreviewTextInput(DependencyObject target, TextCompositionEventHandler handler)
	{
		UnregisterHandler(target, PreviewTextInputProperty, handler);
	}

	public static void AddTextInput(DependencyObject target, TextCompositionEventHandler handler)
	{
		RegisterHandler(target, TextInputProperty, handler);
	}

	public static void ClearTextInput(DependencyObject target, TextCompositionEventHandler handler)
	{
		UnregisterHandler(target, TextInputProperty, handler);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "hotSpot", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "HotSpot", Justification = "TODO")]
	public static void SetCustomCursorHotSpot(DependencyObject target, Point? hotSpot)
	{
		target.SetValue(CustomCursorHotSpotProperty, (object)hotSpot);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "HotSpot", Justification = "TODO")]
	public static Point? GetCustomCursorHotSpot(DependencyObject target)
	{
		return (Point?)target.GetValue(CustomCursorHotSpotProperty);
	}

	public static void SetCustomCursor(DependencyObject target, ImageSource customCursor)
	{
		target.SetValue(CustomCursorProperty, (object)customCursor);
	}

	public static ImageSource GetCustomCursor(DependencyObject target)
	{
		object value = target.GetValue(CustomCursorProperty);
		return (ImageSource)((value is ImageSource) ? value : null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Designtime", Justification = "TODO")]
	public static DesigntimeCanvas GetDesigntimeCanvas(DependencyObject reference)
	{
		DependencyObject val = reference;
		DesigntimeCanvas designtimeCanvas = val as DesigntimeCanvas;
		if (val is DesignerEditControl designerEditControl)
		{
			return designerEditControl.DesigntimeCanvas;
		}
		while (designtimeCanvas == null && val != null)
		{
			val = VisualTreeWalker.GetParent(val);
			if (val is DesignerEditControl designerEditControl2)
			{
				return designerEditControl2.DesigntimeCanvas;
			}
			designtimeCanvas = val as DesigntimeCanvas;
		}
		return designtimeCanvas;
	}

	public DesigntimeCanvas()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		((Panel)this).Background = (Brush)(object)Brushes.Transparent;
		((UIElement)this).MouseLeftButtonDown += DesigntimeCanvas_MouseLeftButtonDown;
		((UIElement)this).MouseLeftButtonUp += DesigntimeCanvas_MouseLeftButtonUp;
		((UIElement)this).MouseRightButtonDown += DesigntimeCanvas_MouseRightButtonDown;
		((UIElement)this).MouseRightButtonUp += DesigntimeCanvas_MouseRightButtonUp;
		((UIElement)this).MouseMove += DesigntimeCanvas_MouseMove;
		((UIElement)this).MouseEnter += DesigntimeCanvas_MouseEnter;
		((UIElement)this).MouseLeave += DesigntimeCanvas_MouseLeave;
		((UIElement)this).TextInput += HandleTextInput;
		_lastMouseLeftButtonTime = Environment.TickCount;
		_lastMouseLeftButtonPosition = null;
		((FrameworkElement)this).Cursor = Cursors.Arrow;
		UIHelpers.SetHitTestOverlay((DependencyObject)(object)this, hitTestOverlay: true);
	}

	private void DesigntimeCanvas_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseEvent(sender, (MouseEventArgs)(object)e, PreviewMouseRightButtonUpProperty, MouseRightButtonUpProperty);
	}

	private void DesigntimeCanvas_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseEvent(sender, (MouseEventArgs)(object)e, PreviewMouseRightButtonDownProperty, MouseRightButtonDownProperty);
	}

	public void SetEventRoot(UIElement eventRoot)
	{
		_eventRoot = eventRoot;
	}

	internal void DoSetForceCursor(FrameworkElement source, bool force)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		if (force)
		{
			FrameworkElement val = null;
			if (_forceCursorOwner != null)
			{
				object? target = _forceCursorOwner.Target;
				val = (FrameworkElement)((target is FrameworkElement) ? target : null);
			}
			if (val != null && ((DependencyObject)(object)val).IsAncestorOf((DependencyObject)(object)source))
			{
				return;
			}
			_forceCursorOwner = new WeakReference(source);
			if (source.Cursor == Cursors.None)
			{
				ImageSource customCursor = GetCustomCursor((DependencyObject)(object)source);
				Point? customCursorHotSpot = GetCustomCursorHotSpot((DependencyObject)(object)source);
				if (customCursor == null || object.ReferenceEquals(_lastCustomCursor, customCursor))
				{
					return;
				}
				ImageSource val2 = customCursor;
				if (val2 == null)
				{
					return;
				}
				if (CustomCursor != null)
				{
					((Image)CustomCursor).Source = val2;
				}
				else
				{
					if (_cursorAdorner == null)
					{
						AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
						_cursorAdorner = new CustomCursorAdorner((FrameworkElement)(object)this);
						adornerLayer.Add(_cursorAdorner);
					}
					Image val3 = new Image();
					((FrameworkElement)val3).Cursor = Cursors.None;
					val3.Source = val2;
					((FrameworkElement)val3).Width = 32.0;
					((FrameworkElement)val3).Height = 32.0;
					_cursorAdorner.CursorOffset = (Point)(customCursorHotSpot.HasValue ? customCursorHotSpot.Value : new Point(0.0, 0.0));
					Point position = Mouse.GetPosition((UIElement)(object)_cursorAdorner.Canvas);
					Canvas.SetLeft((UIElement)(object)val3, position.X);
					Point position2 = Mouse.GetPosition((UIElement)(object)_cursorAdorner.Canvas);
					Canvas.SetTop((UIElement)(object)val3, position2.Y);
					((UIElement)val3).Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)_cursorAdorner.Canvas).Children).Add((UIElement)(object)val3);
					CustomCursor = (UIElement)(object)val3;
				}
				((FrameworkElement)this).Cursor = Cursors.None;
			}
			else if (((FrameworkElement)this).Cursor != source.Cursor)
			{
				((FrameworkElement)this).Cursor = source.Cursor;
			}
			return;
		}
		FrameworkElement val4 = null;
		if (_forceCursorOwner != null)
		{
			object? target2 = _forceCursorOwner.Target;
			val4 = (FrameworkElement)((target2 is FrameworkElement) ? target2 : null);
		}
		if (val4 == source)
		{
			_forceCursorOwner = null;
			if (CustomCursor != null)
			{
				AdornerLayer adornerLayer2 = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_cursorAdorner.Canvas).Children).Remove(CustomCursor);
				adornerLayer2.Remove(_cursorAdorner);
				_cursorAdorner = null;
				CustomCursor = null;
				_lastCustomCursor = null;
			}
			if (((FrameworkElement)this).Cursor != Cursors.Arrow)
			{
				((FrameworkElement)this).Cursor = Cursors.Arrow;
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "target", Justification = "TODO")]
	public void CaptureFocus(UIElement target)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			((Control)designer).Focus();
		}
	}

	public bool SetCapture(UIElement element)
	{
		if (EnableEventRouting)
		{
			if (((UIElement)this).CaptureMouse())
			{
				Captured = element;
			}
			return Captured != null;
		}
		return element.CaptureMouse();
	}

	public void ReleaseCapture(UIElement element)
	{
		if (EnableEventRouting)
		{
			if (Captured == element)
			{
				((UIElement)this).ReleaseMouseCapture();
				Captured = null;
				StopMouseTimerIfNeeded();
			}
		}
		else
		{
			element.ReleaseMouseCapture();
		}
	}

	public void ProcessKeyEvent(object sender, KeyEventArgs e, DependencyProperty tunnelProperty, DependencyProperty bubbleProperty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		if (!EnableEventRouting)
		{
			return;
		}
		UIElement source = (UIElement)VisualTreeWalker.GetParent((DependencyObject)(object)this);
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)source);
		UIElement val = (UIElement)(object)((parent is UIElement) ? parent : null);
		while (val != null)
		{
			source = val;
			DependencyObject parent2 = VisualTreeWalker.GetParent((DependencyObject)(object)source);
			val = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
		}
		List<UIElement> list = new List<UIElement>();
		Control activeTool = DesignerEditControl.GetDesigner((DependencyObject)(object)this).ActiveTool;
		if (activeTool != null)
		{
			list.Add((UIElement)(object)activeTool);
			if (activeTool is AutoTool autoTool)
			{
				foreach (UIElement tool in autoTool.Tools)
				{
					UIElement item = tool;
					list.Add(item);
				}
			}
		}
		Collection<UIElement> collection = new Collection<UIElement>();
		foreach (UIElement item2 in list)
		{
			collection.Insert(0, item2);
			object value = ((DependencyObject)item2).GetValue(tunnelProperty);
			KeyEventHandler val2 = (KeyEventHandler)((value is KeyEventHandler) ? value : null);
			if (val2 != null)
			{
				val2.Invoke(sender, e);
			}
			if (e.Handled)
			{
				break;
			}
		}
		if (e.Handled)
		{
			return;
		}
		foreach (UIElement item3 in collection)
		{
			object value2 = ((DependencyObject)item3).GetValue(bubbleProperty);
			KeyEventHandler val3 = (KeyEventHandler)((value2 is KeyEventHandler) ? value2 : null);
			if (val3 != null)
			{
				val3.Invoke(sender, e);
			}
			if (e.Handled)
			{
				break;
			}
		}
	}

	public void ProcessTextEvent(object sender, TextCompositionEventArgs e, DependencyProperty tunnelProperty, DependencyProperty bubbleProperty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		if (!EnableEventRouting)
		{
			return;
		}
		UIElement source = (UIElement)VisualTreeWalker.GetParent((DependencyObject)(object)this);
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)source);
		UIElement val = (UIElement)(object)((parent is UIElement) ? parent : null);
		while (val != null)
		{
			source = val;
			DependencyObject parent2 = VisualTreeWalker.GetParent((DependencyObject)(object)source);
			val = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
		}
		List<UIElement> list = new List<UIElement>();
		Control activeTool = DesignerEditControl.GetDesigner((DependencyObject)(object)this).ActiveTool;
		if (activeTool != null)
		{
			list.Add((UIElement)(object)activeTool);
			if (activeTool is AutoTool autoTool)
			{
				foreach (UIElement tool in autoTool.Tools)
				{
					UIElement item = tool;
					list.Add(item);
				}
			}
		}
		Collection<UIElement> collection = new Collection<UIElement>();
		foreach (UIElement item2 in list)
		{
			collection.Insert(0, item2);
			object value = ((DependencyObject)item2).GetValue(tunnelProperty);
			TextCompositionEventHandler val2 = (TextCompositionEventHandler)((value is TextCompositionEventHandler) ? value : null);
			if (val2 != null)
			{
				val2.Invoke(sender, e);
			}
			if (e.Handled)
			{
				break;
			}
		}
		if (e.Handled)
		{
			return;
		}
		foreach (UIElement item3 in collection)
		{
			object value2 = ((DependencyObject)item3).GetValue(bubbleProperty);
			TextCompositionEventHandler val3 = (TextCompositionEventHandler)((value2 is TextCompositionEventHandler) ? value2 : null);
			if (val3 != null)
			{
				val3.Invoke(sender, e);
			}
			if (e.Handled)
			{
				break;
			}
		}
	}

	private void ProcessMouseEvent(object sender, MouseEventArgs e, DependencyProperty tunnelProperty, DependencyProperty bubbleProperty)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!EnableEventRouting)
		{
			return;
		}
		MouseEventHandled = false;
		MouseEventArgs activeMouseEvent = MouseHelper.ActiveMouseEvent;
		MouseHelper.ActiveMouseEvent = e;
		UIPosition position = new UIPosition((FrameworkElement)(object)this, e);
		UIElement val = null;
		try
		{
			IEnumerable<UIElement> enumerable = null;
			Point position2 = e.GetPosition(UIHelpers.RootVisual);
			if (position2.X == 0.0 && position2.Y == 0.0 && activeMouseEvent != null)
			{
				position = new UIPosition((FrameworkElement)(object)this, activeMouseEvent);
			}
			enumerable = VisualTreeWalker.GetElementsAtCoordinates(position, _eventRoot);
			using (IEnumerator<UIElement> enumerator = enumerable.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					UIElement current = enumerator.Current;
					OriginalSource = current;
				}
			}
			val = enumerable.FirstOrDefault();
			LastMouseHitTest = enumerable;
		}
		catch (ArgumentException)
		{
			OriginalSource = null;
			return;
		}
		if (Captured != null)
		{
			val = Captured;
		}
		if (val != null)
		{
			List<UIElement> list = new List<UIElement>();
			while (val != null)
			{
				list.Add(val);
				if (val == _eventRoot)
				{
					break;
				}
				DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)val);
				val = (UIElement)(object)((parent is UIElement) ? parent : null);
			}
			SendMouseEvent(list, sender, e, tunnelProperty, bubbleProperty);
		}
		OriginalSource = null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SendMouseEvent(IEnumerable<UIElement> hitTestResult, object sender, MouseEventArgs e, DependencyProperty tunnelProperty, DependencyProperty bubbleProperty)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		IEnumerable<UIElement> enumerable = hitTestResult.Reverse();
		foreach (UIElement item in enumerable)
		{
			object value = ((DependencyObject)item).GetValue(tunnelProperty);
			if (value is MouseButtonEventHandler)
			{
				MouseButtonEventHandler val = (MouseButtonEventHandler)value;
				val.Invoke(sender, (MouseButtonEventArgs)e);
			}
			else if (value != null)
			{
				MouseEventHandler val2 = (MouseEventHandler)value;
				val2.Invoke(sender, e);
			}
			if (MouseEventHandled)
			{
				break;
			}
		}
		if (MouseEventHandled)
		{
			return;
		}
		foreach (UIElement item2 in hitTestResult)
		{
			object value2 = ((DependencyObject)item2).GetValue(bubbleProperty);
			if (value2 is MouseButtonEventHandler)
			{
				MouseButtonEventHandler val3 = (MouseButtonEventHandler)value2;
				val3.Invoke(sender, (MouseButtonEventArgs)e);
			}
			else if (value2 != null)
			{
				MouseEventHandler val4 = (MouseEventHandler)value2;
				val4.Invoke(sender, e);
			}
			if (MouseEventHandled)
			{
				break;
			}
		}
	}

	private void DesigntimeCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		// Mouse.LeftButton = MouseButtonState.Released;  // OpenSilver Mouse is read-only
		ProcessMouseEvent(sender, (MouseEventArgs)(object)e, PreviewMouseLeftButtonUpProperty, MouseLeftButtonUpProperty);
	}

	private void DesigntimeCanvas_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (!_isMouseOverUs)
		{
			DesigntimeCanvas_MouseEnter(sender, e);
		}
		_lastMoveEvent = e;
		if (_customCursor != null)
		{
			Point position = _lastMoveEvent.GetPosition((UIElement)(object)_cursorAdorner.Canvas);
			UIElement customCursor = _customCursor;
			double x = position.X;
			Point cursorOffset = _cursorAdorner.CursorOffset;
			Canvas.SetLeft(customCursor, x - cursorOffset.X);
			UIElement customCursor2 = _customCursor;
			double y = position.Y;
			Point cursorOffset2 = _cursorAdorner.CursorOffset;
			Canvas.SetTop(customCursor2, y - cursorOffset2.Y);
		}
	}

	private void OnMoveTimer(object sender, EventArgs e)
	{
		if (_currentMoveTimerSkip < _moveTimeSkipCount)
		{
			_currentMoveTimerSkip++;
			return;
		}
		_currentMoveTimerSkip = 0;
		int tickCount = Environment.TickCount;
		DoMouseMove();
		int tickCount2 = Environment.TickCount;
		if (tickCount2 - _lastMoveTimeSkipCountUpdate > 1000)
		{
			_moveTimeSkipCount = 0;
		}
		int val = Math.Max(_moveTimeSkipCount, (int)(((double)tickCount2 - (double)tickCount) / 15.0 + 0.5));
		val = Math.Min(val, 6);
		if (val != _moveTimeSkipCount)
		{
			_moveTimeSkipCount = val;
		}
	}

	private void StopMouseTimerIfNeeded()
	{
		if (_moveTimer != null && Captured == null && !_isMouseOverUs)
		{
			_lastMoveEvent = null;
			_moveTimer.Stop();
			_moveTimer = null;
		}
	}

	private void DoMouseMove()
	{
		if (_lastMoveEvent == null)
		{
			return;
		}
		if (EnableEventRouting)
		{
			IEnumerable<UIElement> lastMouseHitTest = LastMouseHitTest;
			ProcessMouseEvent(this, _lastMoveEvent, PreviewMouseMoveProperty, MouseMoveProperty);
			List<UIElement> bothElemsOnly = lastMouseHitTest.Intersect(LastMouseHitTest).ToList();
			List<UIElement> hitTestResult = LastMouseHitTest.Where((UIElement s) => !bothElemsOnly.Contains(s)).ToList();
			List<UIElement> hitTestResult2 = lastMouseHitTest.Where((UIElement s) => !bothElemsOnly.Contains(s)).ToList();
			OriginalSource = LastMouseHitTest.FirstOrDefault();
			MouseEventHandled = false;
			SendMouseEvent(hitTestResult, this, _lastMoveEvent, PreviewMouseEnterProperty, MouseEnterProperty);
			MouseEventHandled = false;
			SendMouseEvent(hitTestResult2, this, _lastMoveEvent, PreviewMouseLeaveProperty, MouseLeaveProperty);
			OriginalSource = null;
		}
		_lastMoveEvent = null;
	}

	private void DesigntimeCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		((Control)DesignerEditControl.GetDesigner((DependencyObject)(object)this)).Focus();
		int tickCount = Environment.TickCount;
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
		if (tickCount - _lastMouseLeftButtonTime < 400)
		{
			if (!_didMouseDoubleClick && _lastMouseLeftButtonPosition.HasValue)
			{
				_didMouseDoubleClick = true;
				double x = position.X;
				Point value = _lastMouseLeftButtonPosition.Value;
				if (Math.Abs(x - value.X) <= 4.0)
				{
					double y = position.Y;
					Point value2 = _lastMouseLeftButtonPosition.Value;
					if (Math.Abs(y - value2.Y) <= 4.0)
					{
						ProcessMouseEvent(sender, (MouseEventArgs)(object)e, PreviewMouseDoubleClickProperty, MouseDoubleClickProperty);
						if (!UIHelpers.IsRooted((DependencyObject)(object)this))
						{
							return;
						}
					}
				}
				e.Handled = false;
			}
		}
		else
		{
			_didMouseDoubleClick = false;
		}
		// Mouse.LeftButton = MouseButtonState.Pressed;  // OpenSilver Mouse is read-only
		ProcessMouseEvent(sender, (MouseEventArgs)(object)e, PreviewMouseLeftButtonDownProperty, MouseLeftButtonDownProperty);
		_lastMouseLeftButtonTime = tickCount;
		_lastMouseLeftButtonPosition = position;
	}

	private void DesigntimeCanvas_MouseEnter(object sender, MouseEventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		if (UIHelpers.IsRooted((DependencyObject)(object)this))
		{
			if (_customCursor != null)
			{
				_customCursor.Visibility = (Visibility)0;
			}
			if (_moveTimer == null)
			{
				_moveTimer = new DispatcherTimer();
				_moveTimer.Interval = UIHelpers.FrameRateTimerSpan;
				_moveTimer.Tick += OnMoveTimer;
				_moveTimer.Start();
			}
			_isMouseOverUs = true;
			ProcessMouseEvent(sender, e, PreviewMouseEnterProperty, MouseEnterProperty);
		}
	}

	private void DesigntimeCanvas_MouseLeave(object sender, MouseEventArgs e)
	{
		if (UIHelpers.IsRooted((DependencyObject)(object)this))
		{
			if (_customCursor != null)
			{
				_customCursor.Visibility = (Visibility)1;
			}
			ProcessMouseEvent(sender, e, PreviewMouseLeaveProperty, MouseLeaveProperty);
			_isMouseOverUs = false;
			StopMouseTimerIfNeeded();
		}
	}

	private void HandleTextInput(object sender, TextCompositionEventArgs e)
	{
	}

	static DesigntimeCanvas()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected Obj, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected Obj, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected Obj, but got Unknown
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected Obj, but got Unknown
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected Obj, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected Obj, but got Unknown
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Expected Obj, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Expected Obj, but got Unknown
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected Obj, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Expected Obj, but got Unknown
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected Obj, but got Unknown
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Expected Obj, but got Unknown
	}
}
