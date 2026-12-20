using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.SourceModel.Designer;

[TemplateVisualState(Name = "HardSelected", GroupName = "CommonStates")]
[TemplateVisualState(Name = "SoftSelected", GroupName = "CommonStates")]
public class MoveThumb : Control
{
	public static readonly DependencyProperty FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(MoveThumb), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(MoveThumb), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty HardSelectedProperty = DependencyProperty.Register("HardSelected", typeof(bool), typeof(MoveThumb), new PropertyMetadata((object)false, (PropertyChangedCallback)OnSelectedChanged));

	private DragCompletedEventHandler m_DragCompleted;

	private DragDeltaEventHandler m_DragDelta;

	private DragStartedEventHandler m_DragStarted;

	private bool _dragging;

	private Point _startPosition;

	private Point _lastMovePosition;

	private UIElement _rootParent;

	private DispatcherTimer _dragTimer;

	public Brush Fill
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillProperty, (object)value);
		}
	}

	public Brush Stroke
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(StrokeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeProperty, (object)value);
		}
	}

	public bool HardSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HardSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HardSelectedProperty, (object)value);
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
	public event EventHandler<EventArgs> DeleteRequested;

	public MoveThumb()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(MoveThumb);
		((UIElement)this).IsHitTestVisible = true;
		((UIElement)this).MouseLeftButtonDown += HandleMouseLeftButtonDown;
		((UIElement)this).MouseLeftButtonUp += HandleMouseLeftButtonUp;
		((UIElement)this).MouseMove += HandleMouseMove;
		((UIElement)this).LostMouseCapture += HandleLostMouseCapture;
	}

	public MoveThumb(Color fill, Color stroke)
		: this()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		Fill = (Brush)new SolidColorBrush(fill);
		Stroke = (Brush)new SolidColorBrush(stroke);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		UpdateSelectedState();
	}

	private void OnDragTimer(object sender, EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (_dragging && this.m_DragDelta != null)
		{
			Point lastMovePosition = _lastMovePosition;
			double num = lastMovePosition.X - _startPosition.X;
			double num2 = lastMovePosition.Y - _startPosition.Y;
			if (num != 0.0 || num2 != 0.0)
			{
				DragDeltaEventArgs e2 = new DragDeltaEventArgs(num, num2);
				this.m_DragDelta.Invoke((object)this, e2);
			}
			_startPosition = lastMovePosition;
		}
	}

	private void HandleMouseMove(object sender, MouseEventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		e.SetHandled(handled: true);
		if (_dragging)
		{
			((FrameworkElement)(object)this).PlatformRecordMouseEvent(e);
			_lastMovePosition = e.GetPosition(_rootParent);
		}
	}

	private void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		try
		{
			if ((((int)Keyboard.Modifiers) & 4) != 0 && DeleteRequested != null)
			{
				EventArgs e2 = new EventArgs();
				DeleteRequested(this, e2);
				return;
			}
			e.Handled = true;
			((UIElement)this).CaptureMouse();
			_dragging = true;
			((FrameworkElement)(object)this).PlatformRecordMouseEvent((MouseEventArgs)(object)e);
			if (this.m_DragStarted != null)
			{
				DragStartedEventArgs e3 = new DragStartedEventArgs(0.0, 0.0);
				this.m_DragStarted.Invoke((object)this, e3);
			}
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)this);
			UIElement val = (UIElement)(object)((parent is UIElement) ? parent : null);
			_rootParent = (UIElement)(object)this;
			while (val != null)
			{
				_rootParent = val;
				DependencyObject parent2 = VisualTreeWalker.GetParent((DependencyObject)(object)val);
				val = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
			}
			_startPosition = ((MouseEventArgs)e).GetPosition(_rootParent);
			_dragTimer = new DispatcherTimer();
			_dragTimer.Interval = UIHelpers.FrameRateTimerSpan;
			_dragTimer.Tick += OnDragTimer;
			_dragTimer.Start();
		}
		catch (ArgumentException)
		{
		}
	}

	private void HandleMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		((FrameworkElement)(object)this).PlatformRecordMouseEvent((MouseEventArgs)(object)e);
		if (_dragging)
		{
			e.Handled = true;
		}
		FinishDrag();
	}

	private void HandleLostMouseCapture(object sender, MouseEventArgs e)
	{
		FinishDrag();
	}

	private void FinishDrag()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		if (_dragging)
		{
			_dragging = false;
			if (_dragTimer != null)
			{
				_dragTimer.Stop();
				_dragTimer = null;
			}
			((UIElement)this).ReleaseMouseCapture();
			if (this.m_DragCompleted != null)
			{
				DragCompletedEventArgs e = new DragCompletedEventArgs(0.0, 0.0, false);
				this.m_DragCompleted.Invoke((object)this, e);
			}
		}
	}

	private static void OnSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((MoveThumb)(object)d).UpdateSelectedState();
	}

	private void UpdateSelectedState()
	{
		VisualStateManager.GoToState((Control)(object)this, HardSelected ? "HardSelected" : "SoftSelected", true);
	}

	static MoveThumb()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
	}
}
