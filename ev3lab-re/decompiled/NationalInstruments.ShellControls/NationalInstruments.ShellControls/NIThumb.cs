using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace NationalInstruments.ShellControls;

public class NIThumb : Control
{
	private bool _dragging;

	private Point _originalPos;

	private Point _lastPos;

	private DragStartedEventHandler m_DragStarted;

	private DragCompletedEventHandler m_DragCompleted;

	private DragDeltaEventHandler m_DragDelta;

	public bool IsDragging => _dragging;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event DragStartedEventHandler DragStarted
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragStartedEventHandler val = this.m_DragStarted;
			DragStartedEventHandler val2;
			do
			{
				val2 = val;
				DragStartedEventHandler value2 = (DragStartedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DragStarted, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragStartedEventHandler val = this.m_DragStarted;
			DragStartedEventHandler val2;
			do
			{
				val2 = val;
				DragStartedEventHandler value2 = (DragStartedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DragStarted, value2, val2);
			}
			while (val != val2);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event DragCompletedEventHandler DragCompleted
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragCompletedEventHandler val = this.m_DragCompleted;
			DragCompletedEventHandler val2;
			do
			{
				val2 = val;
				DragCompletedEventHandler value2 = (DragCompletedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DragCompleted, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragCompletedEventHandler val = this.m_DragCompleted;
			DragCompletedEventHandler val2;
			do
			{
				val2 = val;
				DragCompletedEventHandler value2 = (DragCompletedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DragCompleted, value2, val2);
			}
			while (val != val2);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event DragDeltaEventHandler DragDelta
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragDeltaEventHandler val = this.m_DragDelta;
			DragDeltaEventHandler val2;
			do
			{
				val2 = val;
				DragDeltaEventHandler value2 = (DragDeltaEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DragDelta, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragDeltaEventHandler val = this.m_DragDelta;
			DragDeltaEventHandler val2;
			do
			{
				val2 = val;
				DragDeltaEventHandler value2 = (DragDeltaEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DragDelta, value2, val2);
			}
			while (val != val2);
		}
	}

	public NIThumb()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Unloaded += OnUnloaded;
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		CancelDrag();
	}

	private void NotifyDragStarted(double horizontalOffset, double verticalOffset)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		DragStartedEventHandler dragStarted = this.m_DragStarted;
		if (dragStarted != null)
		{
			dragStarted.Invoke((object)this, new DragStartedEventArgs(horizontalOffset, verticalOffset));
		}
	}

	protected override void OnLostMouseCapture(MouseEventArgs e)
	{
		base.OnLostMouseCapture(e);
		if (_dragging)
		{
			CancelDrag();
		}
	}

	private void NotifyDragCompleted(double horizontalChange, double verticalChange, bool canceled)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		DragCompletedEventHandler dragCompleted = this.m_DragCompleted;
		if (dragCompleted != null)
		{
			dragCompleted.Invoke((object)this, new DragCompletedEventArgs(horizontalChange, verticalChange, canceled));
		}
	}

	private void NotifyDragDelta(double horizontalChange, double verticalChange)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		DragDeltaEventHandler dragDelta = this.m_DragDelta;
		if (dragDelta != null)
		{
			dragDelta.Invoke((object)this, new DragDeltaEventArgs(horizontalChange, verticalChange));
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)this).CaptureMouse())
		{
			_lastPos = (_originalPos = ((MouseEventArgs)e).GetPosition((UIElement)(object)this));
			_dragging = true;
			Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
			NotifyDragStarted(position.X, position.Y);
		}
		base.OnMouseLeftButtonDown(e);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (_dragging)
		{
			Point position = e.GetPosition((UIElement)(object)this);
			if (position != _lastPos)
			{
				NotifyDragDelta(position.X - _lastPos.X, position.Y - _lastPos.Y);
				_lastPos = position;
			}
		}
		base.OnMouseMove(e);
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (_dragging)
		{
			_dragging = false;
			((UIElement)this).ReleaseMouseCapture();
			Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
			NotifyDragCompleted(position.X - _originalPos.X, position.Y - _originalPos.Y, canceled: false);
		}
		base.OnMouseLeftButtonUp(e);
	}

	public void CancelDrag()
	{
		if (_dragging)
		{
			NotifyDragCompleted(_lastPos.X - _originalPos.X, _lastPos.Y - _originalPos.Y, canceled: true);
			((UIElement)this).ReleaseMouseCapture();
			_dragging = false;
		}
	}
}
