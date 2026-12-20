using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_ValueColor", Type = typeof(Rectangle))]
[TemplatePart(Name = "PART_ValueText", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_Shape", Type = typeof(Shape))]
public class TimelineViewerRangeSelectorThumb : Control
{
	public static readonly DependencyProperty ThumbBrushProperty;

	public static readonly DependencyProperty ValueProperty;

	private EventHandler<DragCompletedEventArgs> _privateBackingFieldForEvent_DragCompleted;

	private EventHandler<DragDeltaEventArgs> _privateBackingFieldForEvent_DragDelta;

	private EventHandler<DragStartedEventArgs> _privateBackingFieldForEvent_DragStarted;

	private Shape _privateBackingFieldForProperty_Shape;

	private TextBlock _privateBackingFieldForProperty_ValueText;

	private Rectangle _privateBackingFieldForProperty_ValueColor;

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "APD Temporary")]
	public double ThumbWidth => 14.0;

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "APD Temporary")]
	public double ThumbHeight => 14.0;

	public MouseButtonEventArgs OriginalEventArgs { get; set; }

	internal TimelineViewerRangeSelectorThumbInteractor Interactor { get; set; }

	public Brush ThumbBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ThumbBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ThumbBrushProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "This is the value of the control; name is appropriate.")]
	public object Value
	{
		get
		{
			return ((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, value);
		}
	}

	private Shape Shape => _privateBackingFieldForProperty_Shape;

	private TextBlock ValueText => _privateBackingFieldForProperty_ValueText;

	private Rectangle ValueColor => _privateBackingFieldForProperty_ValueColor;

	public event EventHandler<DragCompletedEventArgs> DragCompleted
	{
		add
		{
			_privateBackingFieldForEvent_DragCompleted = (EventHandler<DragCompletedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_DragCompleted, value);
		}
		remove
		{
			_privateBackingFieldForEvent_DragCompleted = (EventHandler<DragCompletedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_DragCompleted, value);
		}
	}

	public event EventHandler<DragDeltaEventArgs> DragDelta
	{
		add
		{
			_privateBackingFieldForEvent_DragDelta = (EventHandler<DragDeltaEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_DragDelta, value);
		}
		remove
		{
			_privateBackingFieldForEvent_DragDelta = (EventHandler<DragDeltaEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_DragDelta, value);
		}
	}

	public event EventHandler<DragStartedEventArgs> DragStarted
	{
		add
		{
			_privateBackingFieldForEvent_DragStarted = (EventHandler<DragStartedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_DragStarted, value);
		}
		remove
		{
			_privateBackingFieldForEvent_DragStarted = (EventHandler<DragStartedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_DragStarted, value);
		}
	}

	private void InitializeInstance()
	{
		Interactor = new TimelineViewerRangeSelectorThumbInteractor(this);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeShape(Shape oldShape, Shape newShape)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		if (oldShape != null)
		{
			((UIElement)oldShape).MouseLeftButtonDown -= TimelineViewerRangeSelectorThumb_MouseLeftButtonDown;
			((UIElement)oldShape).MouseLeftButtonUp -= TimelineViewerRangeSelectorThumb_MouseLeftButtonUp;
			((UIElement)oldShape).MouseMove -= TimelineViewerRangeSelectorThumb_MouseMove;
			((UIElement)oldShape).LostMouseCapture -= TimelineViewerRangeSelectorThumb_LostCapture;
		}
		if (newShape != null)
		{
			((UIElement)newShape).MouseLeftButtonDown += TimelineViewerRangeSelectorThumb_MouseLeftButtonDown;
			((UIElement)newShape).MouseLeftButtonUp += TimelineViewerRangeSelectorThumb_MouseLeftButtonUp;
			((UIElement)newShape).MouseMove += TimelineViewerRangeSelectorThumb_MouseMove;
			((UIElement)newShape).LostMouseCapture += TimelineViewerRangeSelectorThumb_LostCapture;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeValueText(TextBlock oldValueText, TextBlock newValueText)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		if (oldValueText != null)
		{
			((UIElement)oldValueText).MouseLeftButtonDown -= TimelineViewerRangeSelectorThumb_MouseLeftButtonDown;
			((UIElement)oldValueText).MouseLeftButtonUp -= TimelineViewerRangeSelectorThumb_MouseLeftButtonUp;
			((UIElement)oldValueText).MouseMove -= TimelineViewerRangeSelectorThumb_MouseMove;
			((UIElement)oldValueText).LostMouseCapture -= TimelineViewerRangeSelectorThumb_LostCapture;
		}
		if (newValueText != null)
		{
			((UIElement)newValueText).MouseLeftButtonDown += TimelineViewerRangeSelectorThumb_MouseLeftButtonDown;
			((UIElement)newValueText).MouseLeftButtonUp += TimelineViewerRangeSelectorThumb_MouseLeftButtonUp;
			((UIElement)newValueText).MouseMove += TimelineViewerRangeSelectorThumb_MouseMove;
			((UIElement)newValueText).LostMouseCapture += TimelineViewerRangeSelectorThumb_LostCapture;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeValueColor(Rectangle oldValueColor, Rectangle newValueColor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		if (oldValueColor != null)
		{
			((UIElement)oldValueColor).MouseLeftButtonDown -= TimelineViewerRangeSelectorThumb_MouseLeftButtonDown;
			((UIElement)oldValueColor).MouseLeftButtonUp -= TimelineViewerRangeSelectorThumb_MouseLeftButtonUp;
			((UIElement)oldValueColor).MouseMove -= TimelineViewerRangeSelectorThumb_MouseMove;
			((UIElement)oldValueColor).LostMouseCapture -= TimelineViewerRangeSelectorThumb_LostCapture;
		}
		if (newValueColor != null)
		{
			((UIElement)newValueColor).MouseLeftButtonDown += TimelineViewerRangeSelectorThumb_MouseLeftButtonDown;
			((UIElement)newValueColor).MouseLeftButtonUp += TimelineViewerRangeSelectorThumb_MouseLeftButtonUp;
			((UIElement)newValueColor).MouseMove += TimelineViewerRangeSelectorThumb_MouseMove;
			((UIElement)newValueColor).LostMouseCapture += TimelineViewerRangeSelectorThumb_LostCapture;
		}
	}

	private void InitializeTemplateParts()
	{
		OnValueChanged();
	}

	private void TimelineViewerRangeSelectorThumb_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Interactor.HandleRangeSelectorThumbMouseMove(e.GetPosition((UIElement)(FrameworkElement)((FrameworkElement)this).Parent));
	}

	private void TimelineViewerRangeSelectorThumb_LostCapture(object sender, RoutedEventArgs e)
	{
		Interactor.HandleRangeSelectorThumbLostCapture();
	}

	private void TimelineViewerRangeSelectorThumb_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		OriginalEventArgs = e;
		Interactor.HandleRangeSelectorThumbMouseLeftButtonUp(sender);
	}

	private void TimelineViewerRangeSelectorThumb_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		e.Handled = true;
		Interactor.HandleRangeSelectorThumbMouseLeftButtonDown(sender, ((MouseEventArgs)e).GetPosition((UIElement)(FrameworkElement)((FrameworkElement)this).Parent));
	}

	private void OnValueChanged()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		if (Value != null)
		{
			if (ValueText != null && (object)Value.GetType() == typeof(string))
			{
				((UIElement)ValueColor).Visibility = (Visibility)1;
				((UIElement)ValueText).Visibility = (Visibility)0;
				ValueText.Text = Value as string;
			}
			else if (ValueColor != null && (object)Value.GetType() == typeof(Color))
			{
				((UIElement)ValueText).Visibility = (Visibility)1;
				((UIElement)ValueColor).Visibility = (Visibility)0;
				((Shape)ValueColor).Fill = (Brush)new SolidColorBrush((Color)Value);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Structured this way to enable automated testing")]
	internal void RaiseDragStarted(double horizontalOffset, double verticalOffset)
	{
		OnDragStarted(horizontalOffset, verticalOffset);
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Structured this way to enable automated testing")]
	internal void RaiseDragCompleted(double horizontalChange, double verticalChange, bool canceled)
	{
		OnDragCompleted(horizontalChange, verticalChange, canceled);
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Structured this way to enable automated testing")]
	internal void RaiseDragDelta(double horizontalChange, double verticalChange)
	{
		OnDragDelta(horizontalChange, verticalChange);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static TimelineViewerRangeSelectorThumb()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		ThumbBrushProperty = DependencyProperty.Register("ThumbBrush", typeof(Brush), typeof(TimelineViewerRangeSelectorThumb), new PropertyMetadata((object)new SolidColorBrush(Colors.Red)));
		ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(TimelineViewerRangeSelectorThumb), new PropertyMetadata((object)null, (PropertyChangedCallback)ValueChangedShim));
	}

	public TimelineViewerRangeSelectorThumb()
	{
		base.DefaultStyleKey = typeof(TimelineViewerRangeSelectorThumb);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Shape shape = Shape;
		DependencyObject templateChild = base.GetTemplateChild("PART_Shape");
		_privateBackingFieldForProperty_Shape = (Shape)(object)((templateChild is Shape) ? templateChild : null);
		InitializeShape(shape, Shape);
		TextBlock valueText = ValueText;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_ValueText");
		_privateBackingFieldForProperty_ValueText = (TextBlock)(object)((templateChild2 is TextBlock) ? templateChild2 : null);
		InitializeValueText(valueText, ValueText);
		Rectangle valueColor = ValueColor;
		DependencyObject templateChild3 = base.GetTemplateChild("PART_ValueColor");
		_privateBackingFieldForProperty_ValueColor = (Rectangle)(object)((templateChild3 is Rectangle) ? templateChild3 : null);
		InitializeValueColor(valueColor, ValueColor);
		InitializeTemplateParts();
	}

	private static void ValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewerRangeSelectorThumb timelineViewerRangeSelectorThumb = (TimelineViewerRangeSelectorThumb)(object)d;
		timelineViewerRangeSelectorThumb.OnValueChanged();
	}

	protected virtual void OnDragCompleted(DragCompletedEventArgs e)
	{
		e.GuardParam<DragCompletedEventArgs>("e").NotNull();
		EventHandler<DragCompletedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_DragCompleted, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the DragCompleted event.")]
	protected void OnDragCompleted(double horizontalChange, double verticalChange, bool canceled)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected Obj, but got Unknown
		DragCompletedEventArgs e = new DragCompletedEventArgs(horizontalChange, verticalChange, canceled);
		OnDragCompleted(e);
	}

	protected virtual void OnDragDelta(DragDeltaEventArgs e)
	{
		e.GuardParam<DragDeltaEventArgs>("e").NotNull();
		EventHandler<DragDeltaEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_DragDelta, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the DragDelta event.")]
	protected void OnDragDelta(double horizontalChange, double verticalChange)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected Obj, but got Unknown
		DragDeltaEventArgs e = new DragDeltaEventArgs(horizontalChange, verticalChange);
		OnDragDelta(e);
	}

	protected virtual void OnDragStarted(DragStartedEventArgs e)
	{
		e.GuardParam<DragStartedEventArgs>("e").NotNull();
		EventHandler<DragStartedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_DragStarted, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the DragStarted event.")]
	protected void OnDragStarted(double horizontalOffset, double verticalOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected Obj, but got Unknown
		DragStartedEventArgs e = new DragStartedEventArgs(horizontalOffset, verticalOffset);
		OnDragStarted(e);
	}
}
