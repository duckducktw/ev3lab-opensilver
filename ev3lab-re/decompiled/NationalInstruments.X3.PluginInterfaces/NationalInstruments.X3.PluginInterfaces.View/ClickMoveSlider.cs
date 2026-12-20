using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;

namespace NationalInstruments.X3.PluginInterfaces.View;

[TemplatePart(Name = "_rightRect", Type = typeof(Rectangle))]
[TemplatePart(Name = "_bottomRect", Type = typeof(Rectangle))]
[TemplatePart(Name = "_topRect", Type = typeof(Rectangle))]
[TemplatePart(Name = "_horizontalThumb", Type = typeof(Thumb))]
[TemplatePart(Name = "_leftRect", Type = typeof(Rectangle))]
[TemplatePart(Name = "_verticalThumb", Type = typeof(Thumb))]
public class ClickMoveSlider : Slider
{
	private bool _isDragging;

	private Thumb _horizontalThumb;

	private Thumb _verticalThumb;

	private Rectangle _leftRect;

	private Rectangle _rightRect;

	private Rectangle _topRect;

	private Rectangle _bottomRect;

	private DragStartedEventHandler m_ThumbDragStarted;

	private DragCompletedEventHandler m_ThumbDragCompleted;

	public bool IsDragging => _isDragging;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<SliderClickMovedEventArgs> ClickMoved;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event DragStartedEventHandler ThumbDragStarted
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragStartedEventHandler val = this.m_ThumbDragStarted;
			DragStartedEventHandler val2;
			do
			{
				val2 = val;
				DragStartedEventHandler value2 = (DragStartedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_ThumbDragStarted, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragStartedEventHandler val = this.m_ThumbDragStarted;
			DragStartedEventHandler val2;
			do
			{
				val2 = val;
				DragStartedEventHandler value2 = (DragStartedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_ThumbDragStarted, value2, val2);
			}
			while (val != val2);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event DragCompletedEventHandler ThumbDragCompleted
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragCompletedEventHandler val = this.m_ThumbDragCompleted;
			DragCompletedEventHandler val2;
			do
			{
				val2 = val;
				DragCompletedEventHandler value2 = (DragCompletedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_ThumbDragCompleted, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragCompletedEventHandler val = this.m_ThumbDragCompleted;
			DragCompletedEventHandler val2;
			do
			{
				val2 = val;
				DragCompletedEventHandler value2 = (DragCompletedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_ThumbDragCompleted, value2, val2);
			}
			while (val != val2);
		}
	}

	public ClickMoveSlider()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(ClickMoveSlider);
		((FrameworkElement)this).Loaded += ClickMoveSlider_Loaded;
	}

	private void ClickMoveSlider_Loaded(object sender, RoutedEventArgs e)
	{
		((Control)this).ApplyTemplate();
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_horizontalThumb = (Thumb)base.GetTemplateChild("HorizontalThumb");
		_verticalThumb = (Thumb)base.GetTemplateChild("VerticalThumb");
		_leftRect = (Rectangle)base.GetTemplateChild("_leftRect");
		_rightRect = (Rectangle)base.GetTemplateChild("_rightRect");
		_topRect = (Rectangle)base.GetTemplateChild("_topRect");
		_bottomRect = (Rectangle)base.GetTemplateChild("_bottomRect");
		_horizontalThumb.DragStarted += Thumb_DragStarted;
		_horizontalThumb.DragCompleted += Thumb_DragCompleted;
		_verticalThumb.DragStarted += Thumb_DragStarted;
		_verticalThumb.DragCompleted += Thumb_DragCompleted;
		((UIElement)_leftRect).MouseLeftButtonDown += InvisRectHorizontal_MouseLeftButtonDown;
		((UIElement)_rightRect).MouseLeftButtonDown += InvisRectHorizontal_MouseLeftButtonDown;
		((UIElement)_topRect).MouseLeftButtonDown += InvisRectVertical_MouseLeftButtonDown;
		((UIElement)_bottomRect).MouseLeftButtonDown += InvisRectVertical_MouseLeftButtonDown;
	}

	private void Thumb_DragCompleted(object sender, DragCompletedEventArgs e)
	{
		_isDragging = false;
		if (this.m_ThumbDragCompleted != null)
		{
			this.m_ThumbDragCompleted.Invoke(sender, e);
		}
	}

	private void Thumb_DragStarted(object sender, DragStartedEventArgs e)
	{
		_isDragging = true;
		if (this.m_ThumbDragStarted != null)
		{
			this.m_ThumbDragStarted.Invoke(sender, e);
		}
	}

	private void InvisRectHorizontal_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
		double value = (position.X - ((FrameworkElement)_horizontalThumb).ActualWidth / 2.0) / (((FrameworkElement)this).ActualWidth - ((FrameworkElement)_horizontalThumb).ActualWidth) * ((RangeBase)this).Maximum;
		((RangeBase)this).Value = value;
		FireClickMoved(new SliderClickMovedEventArgs(((RangeBase)this).Value));
	}

	private void InvisRectVertical_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
		double value = (((FrameworkElement)this).ActualHeight - position.Y - ((FrameworkElement)_verticalThumb).ActualHeight / 2.0) / (((FrameworkElement)this).ActualHeight - ((FrameworkElement)_verticalThumb).ActualHeight) * ((RangeBase)this).Maximum;
		((RangeBase)this).Value = value;
		FireClickMoved(new SliderClickMovedEventArgs(((RangeBase)this).Value));
	}

	private void FireClickMoved(SliderClickMovedEventArgs e)
	{
		if (ClickMoved != null)
		{
			ClickMoved(this, e);
		}
	}
}
