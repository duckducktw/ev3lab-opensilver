using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Microsoft.Silverlight.Testing.Controls;

internal class DragValidator
{
	private UIElement _targetElement;

	private Point _start;

	private bool _draggingActive;

	public event EventHandler<DragStartedEventArgs> DragStartedEvent;

	public event EventHandler<DragCompletedEventArgs> DragCompletedEvent;

	public event EventHandler<DragDeltaEventArgs> DragDeltaEvent;

	public DragValidator(UIElement targetElement)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		_targetElement = targetElement;
		_targetElement.MouseLeftButtonDown += TargetElement_MouseLeftButtonDown;
		_targetElement.MouseLeftButtonUp += TargetElement_MouseLeftButtonUp;
		_targetElement.MouseMove += TargetElement_MouseMove;
	}

	private void TargetElement_MouseMove(object sender, MouseEventArgs e)
	{
		if (_draggingActive)
		{
			OnDragDelta(e);
		}
	}

	private void TargetElement_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		_targetElement.ReleaseMouseCapture();
		_draggingActive = false;
		OnDragCompleted((MouseEventArgs)(object)e, canceled: false);
	}

	private void TargetElement_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		_start = ((MouseEventArgs)e).GetPosition(_targetElement);
		if (_targetElement.RenderTransform != null)
		{
			_start = ((GeneralTransform)_targetElement.RenderTransform).Transform(_start);
		}
		_draggingActive = _targetElement.CaptureMouse();
		if (_draggingActive)
		{
			OnDragStarted();
		}
	}

	private void OnDragStarted()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		DragStartedEvent?.Invoke(_targetElement, new DragStartedEventArgs(0.0, 0.0));
	}

	private void OnDragDelta(MouseEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		EventHandler<DragDeltaEventArgs> dragDeltaEvent = DragDeltaEvent;
		if (dragDeltaEvent != null)
		{
			Point val = e.GetPosition(_targetElement);
			if (_targetElement.RenderTransform != null)
			{
				val = ((GeneralTransform)_targetElement.RenderTransform).Transform(val);
			}
			dragDeltaEvent(_targetElement, new DragDeltaEventArgs(val.X - _start.X, val.Y - _start.Y));
		}
	}

	private void OnDragCompleted(MouseEventArgs e, bool canceled)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		EventHandler<DragCompletedEventArgs> dragCompletedEvent = DragCompletedEvent;
		if (dragCompletedEvent == null)
		{
			return;
		}
		Point val;
		if (canceled)
		{
			val = default;
		}
		else
		{
			Point val2 = e.GetPosition(_targetElement);
			if (_targetElement.RenderTransform != null)
			{
				val2 = ((GeneralTransform)_targetElement.RenderTransform).Transform(val2);
			}
			val = new Point(val2.X - _start.X, val2.Y - _start.Y);
		}
		dragCompletedEvent(_targetElement, new DragCompletedEventArgs(val.X, val.Y, canceled));
	}
}
