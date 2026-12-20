using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.Controls.Primitives;

[TemplateVisualState(Name = "Focused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Pressed", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Unfocused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
[TemplateVisualState(Name = "MouseOver", GroupName = "CommonStates")]
public sealed class ProgrammaticThumb : Control
{
	private const string DisabledStateName = "Disabled";

	private const string PressedStateName = "Pressed";

	private const string MouseOverStateName = "MouseOver";

	private const string NormalStateName = "Normal";

	private const string FocusedStateName = "Focused";

	private const string UnfocusedStateName = "Unfocused";

	private Point _originalPosition;

	private Point _lastPosition;

	private GeneralTransform _transformTopLevelToThumb;

	private DragStartedEventHandler _dragStarted;

	private DragDeltaEventHandler _dragDelta;

	private DragCompletedEventHandler _dragCompleted;

	private static readonly DependencyProperty _isDraggingKey = DependencyProperty.Register("IsDragging", typeof(bool), typeof(ProgrammaticThumb), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is ProgrammaticThumb programmaticThumb)
		{
			programmaticThumb.UpdateVisualState(useTransitions: true);
		}
	})));

	internal static readonly DependencyProperty IsDraggingProperty = _isDraggingKey;

	public bool IsDragging
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsDraggingProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(_isDraggingKey, (object)value);
		}
	}

	private bool IsMouseOver { get; set; }

	private bool IsFocused { get; set; }

	public event DragStartedEventHandler DragStarted
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_dragStarted = (DragStartedEventHandler)Delegate.Combine((Delegate?)(object)_dragStarted, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_dragStarted = (DragStartedEventHandler)Delegate.Remove((Delegate?)(object)_dragStarted, (Delegate?)(object)value);
		}
	}

	public event DragDeltaEventHandler DragDelta
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_dragDelta = (DragDeltaEventHandler)Delegate.Combine((Delegate?)(object)_dragDelta, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_dragDelta = (DragDeltaEventHandler)Delegate.Remove((Delegate?)(object)_dragDelta, (Delegate?)(object)value);
		}
	}

	public event DragCompletedEventHandler DragCompleted
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_dragCompleted = (DragCompletedEventHandler)Delegate.Combine((Delegate?)(object)_dragCompleted, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_dragCompleted = (DragCompletedEventHandler)Delegate.Remove((Delegate?)(object)_dragCompleted, (Delegate?)(object)value);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		UpdateVisualState(useTransitions: false);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		e.Handled = true;
		InitDrag((MouseEventArgs)(object)e);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		if (IsDragging)
		{
			Point val = _transformTopLevelToThumb.Transform(GetTopLevelPosition(e));
			if (val != _lastPosition)
			{
				RaiseDragDelta(new DragDeltaEventArgs(val.X - _lastPosition.X, val.Y - _lastPosition.Y));
				_lastPosition = val;
			}
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		base.OnMouseLeftButtonUp(e);
		if (IsDragging)
		{
			IsDragging = false;
			((UIElement)this).ReleaseMouseCapture();
			RaiseDragCompleted(new DragCompletedEventArgs(_lastPosition.X - _originalPosition.X, _lastPosition.Y - _originalPosition.Y, false));
			UpdateVisualState(useTransitions: true);
		}
	}

	protected override void OnLostMouseCapture(MouseEventArgs e)
	{
		base.OnLostMouseCapture(e);
		if (IsDragging)
		{
			CancelDrag();
		}
	}

	public bool AttachToMouse(MouseEventArgs e)
	{
		InitDrag(e);
		return IsDragging;
	}

	private void InitDrag(MouseEventArgs e)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		if (((Control)this).IsEnabled && !IsDragging && ((UIElement)this).CaptureMouse())
		{
			((Control)this).Focus();
			_transformTopLevelToThumb = GetTransformToTopLevel((UIElement)(object)this).Inverse;
			_originalPosition = (_lastPosition = _transformTopLevelToThumb.Transform(GetTopLevelPosition(e)));
			IsDragging = true;
			UpdateVisualState(useTransitions: true);
			RaiseDragStarted(new DragStartedEventArgs(_originalPosition.X, _originalPosition.Y));
		}
	}

	public void CancelDrag()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		((UIElement)this).ReleaseMouseCapture();
		IsDragging = false;
		RaiseDragCompleted(new DragCompletedEventArgs(_lastPosition.X - _originalPosition.X, _lastPosition.Y - _originalPosition.Y, true));
		UpdateVisualState(useTransitions: true);
	}

	private void RaiseDragCompleted(DragCompletedEventArgs e)
	{
		DragCompletedEventHandler dragCompleted = _dragCompleted;
		if (dragCompleted != null)
		{
			dragCompleted.Invoke((object)this, e);
		}
	}

	private void RaiseDragDelta(DragDeltaEventArgs e)
	{
		DragDeltaEventHandler dragDelta = _dragDelta;
		if (dragDelta != null)
		{
			dragDelta.Invoke((object)this, e);
		}
	}

	private void RaiseDragStarted(DragStartedEventArgs e)
	{
		DragStartedEventHandler dragStarted = _dragStarted;
		if (dragStarted != null)
		{
			dragStarted.Invoke((object)this, e);
		}
	}

	public ProgrammaticThumb()
	{
		base.DefaultStyleKey = typeof(ProgrammaticThumb);
	}

	private void UpdateVisualState(bool useTransitions)
	{
		if (!((Control)this).IsEnabled)
		{
			GoToState(useTransitions, "Disabled");
		}
		else if (IsDragging)
		{
			GoToState(useTransitions, "Pressed");
		}
		else if (IsMouseOver)
		{
			GoToState(useTransitions, "MouseOver");
		}
		else
		{
			GoToState(useTransitions, "Normal");
		}
		if (((Control)this).IsEnabled && IsFocused)
		{
			GoToState(useTransitions, "Focused");
		}
		else
		{
			GoToState(useTransitions, "Unfocused");
		}
	}

	private void GoToState(bool useTransitions, string stateName)
	{
		VisualStateManager.GoToState((Control)(object)this, stateName, useTransitions);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		IsFocused = true;
		UpdateVisualState(useTransitions: true);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		IsFocused = false;
		UpdateVisualState(useTransitions: true);
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		IsMouseOver = true;
		UpdateVisualState(useTransitions: true);
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		IsMouseOver = false;
		UpdateVisualState(useTransitions: true);
	}

	private static Point GetTopLevelPosition(MouseEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return e.GetPosition((UIElement)null);
	}

	private static GeneralTransform GetTransformToTopLevel(UIElement element)
	{
		return element.TransformToVisual((UIElement)null);
	}

	static ProgrammaticThumb()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
