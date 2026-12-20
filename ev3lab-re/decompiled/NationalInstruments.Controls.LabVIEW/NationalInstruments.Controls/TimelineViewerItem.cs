using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_DraggingValueText", Type = typeof(TextBox))]
[TemplatePart(Name = "PART_Canvas", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_StartThumb", Type = typeof(TimelineViewerRangeSelectorThumb))]
[TemplatePart(Name = "PART_EndThumb", Type = typeof(TimelineViewerRangeSelectorThumb))]
[TemplatePart(Name = "PART_Track", Type = typeof(Line))]
[TemplatePart(Name = "PART_RangeLine", Type = typeof(TimelineViewerRangeSelectorLine))]
public class TimelineViewerItem : ItemsControl
{
	internal const double TopOffset = 5.0;

	private TimelineData _oldRange = new TimelineData();

	private bool _settingKeyFrameProperty;

	public static readonly DependencyProperty ScaleProperty;

	public static readonly DependencyProperty KeyFramesProperty;

	public static readonly DependencyProperty SupportsKeyFramesProperty;

	private EventHandler<TimelineThumbClickEventArgs> _privateBackingFieldForEvent_TimelineThumbClickEvent;

	private EventHandler<TimelineRangeChangedEventArgs> _privateBackingFieldForEvent_RangeChangedEvent;

	private EventHandler<TimelineRangeChangedEventArgs> _privateBackingFieldForEvent_RangeChangingEvent;

	private Canvas _privateBackingFieldForProperty_Canvas;

	private TimelineViewerRangeSelectorLine _privateBackingFieldForProperty_RangeLine;

	private TimelineViewerRangeSelectorThumb _privateBackingFieldForProperty_StartThumb;

	private TimelineViewerRangeSelectorThumb _privateBackingFieldForProperty_EndThumb;

	private Line _privateBackingFieldForProperty_Track;

	private TextBox _privateBackingFieldForProperty_DraggingValueText;

	internal List<TimelineViewerRangeSelectorThumb> KeyframeThumbs { get; set; }

	internal TimelineViewerRangeSelectorThumb DraggingThumb { get; set; }

	internal Collection<TimelineKeyFrameData> InternalKeyFrames { get; set; }

	internal bool Moved { get; set; }

	internal TimelineViewerItemInteractor Interactor { get; set; }

	public IDataMapper<double> Scale
	{
		get
		{
			return (IDataMapper<double>)((DependencyObject)this).GetValue(ScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO: -adove")]
	public Collection<TimelineKeyFrameData> KeyFrames
	{
		get
		{
			return (Collection<TimelineKeyFrameData>)((DependencyObject)this).GetValue(KeyFramesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(KeyFramesProperty, (object)value);
		}
	}

	public bool SupportsKeyFrames
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(SupportsKeyFramesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SupportsKeyFramesProperty, (object)value);
		}
	}

	internal Canvas Canvas => _privateBackingFieldForProperty_Canvas;

	internal TimelineViewerRangeSelectorLine RangeLine => _privateBackingFieldForProperty_RangeLine;

	internal TimelineViewerRangeSelectorThumb StartThumb => _privateBackingFieldForProperty_StartThumb;

	internal TimelineViewerRangeSelectorThumb EndThumb => _privateBackingFieldForProperty_EndThumb;

	internal Line Track => _privateBackingFieldForProperty_Track;

	private TextBox DraggingValueText => _privateBackingFieldForProperty_DraggingValueText;

	public event EventHandler<TimelineThumbClickEventArgs> TimelineThumbClickEvent
	{
		add
		{
			_privateBackingFieldForEvent_TimelineThumbClickEvent = (EventHandler<TimelineThumbClickEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_TimelineThumbClickEvent, value);
		}
		remove
		{
			_privateBackingFieldForEvent_TimelineThumbClickEvent = (EventHandler<TimelineThumbClickEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_TimelineThumbClickEvent, value);
		}
	}

	public event EventHandler<TimelineRangeChangedEventArgs> RangeChangedEvent
	{
		add
		{
			_privateBackingFieldForEvent_RangeChangedEvent = (EventHandler<TimelineRangeChangedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_RangeChangedEvent, value);
		}
		remove
		{
			_privateBackingFieldForEvent_RangeChangedEvent = (EventHandler<TimelineRangeChangedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_RangeChangedEvent, value);
		}
	}

	public event EventHandler<TimelineRangeChangedEventArgs> RangeChangingEvent
	{
		add
		{
			_privateBackingFieldForEvent_RangeChangingEvent = (EventHandler<TimelineRangeChangedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_RangeChangingEvent, value);
		}
		remove
		{
			_privateBackingFieldForEvent_RangeChangingEvent = (EventHandler<TimelineRangeChangedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_RangeChangingEvent, value);
		}
	}

	private void InitializeInstance()
	{
		Interactor = new TimelineViewerItemInteractor(this);
		KeyframeThumbs = new List<TimelineViewerRangeSelectorThumb>();
		InternalKeyFrames = new Collection<TimelineKeyFrameData>();
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeCanvas(Canvas oldCanvas, Canvas newCanvas)
	{
		oldCanvas.IfNotNull((Canvas c) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((FrameworkElement)c).SizeChanged -= CanvasSizeChanged;
		});
		newCanvas.IfNotNull((Canvas c) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((FrameworkElement)c).SizeChanged += CanvasSizeChanged;
		});
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeRangeLine(TimelineViewerRangeSelectorLine oldRangeLine, TimelineViewerRangeSelectorLine newRangeLine)
	{
		if (oldRangeLine != null)
		{
			oldRangeLine.TimelineViewerRangeLineClickEvent -= KeyFrameSelectorClick;
		}
		if (newRangeLine != null)
		{
			newRangeLine.TimelineViewerRangeLineClickEvent += KeyFrameSelectorClick;
			newRangeLine.SupportsKeyFrames = SupportsKeyFrames;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeStartThumb(TimelineViewerRangeSelectorThumb oldStartThumb, TimelineViewerRangeSelectorThumb newStartThumb)
	{
		if (oldStartThumb != null)
		{
			oldStartThumb.DragStarted -= StartThumbDragStarted;
			oldStartThumb.DragCompleted -= StartThumbDragCompleted;
			oldStartThumb.DragDelta -= StartThumbDragDelta;
		}
		if (newStartThumb != null)
		{
			newStartThumb.DragStarted += StartThumbDragStarted;
			newStartThumb.DragCompleted += StartThumbDragCompleted;
			newStartThumb.DragDelta += StartThumbDragDelta;
			UpdateStartTip();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeEndThumb(TimelineViewerRangeSelectorThumb oldEndThumb, TimelineViewerRangeSelectorThumb newEndThumb)
	{
		if (oldEndThumb != null)
		{
			oldEndThumb.DragStarted -= EndThumbDragStarted;
			oldEndThumb.DragCompleted -= EndThumbDragCompleted;
			oldEndThumb.DragDelta -= EndThumbDragDelta;
		}
		if (newEndThumb != null)
		{
			newEndThumb.DragStarted += EndThumbDragStarted;
			newEndThumb.DragCompleted += EndThumbDragCompleted;
			newEndThumb.DragDelta += EndThumbDragDelta;
			UpdateEndTip();
		}
	}

	private void InitializeTemplateParts()
	{
		SetKeyFrames();
		UpdateKeyFrameThumbPositions();
		SetStartAndEnd();
	}

	private void CanvasSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		TimelineViewerItemInteractor interactor = Interactor;
		Size newSize = e.NewSize;
		interactor.HandleCanvasSizeChanged(newSize.Width);
	}

	private void SetRange(double start, double end)
	{
		if (StartThumb != null && EndThumb != null && RangeLine != null)
		{
			Canvas.SetLeft((UIElement)(object)StartThumb, start - StartThumb.ThumbWidth / 2.0);
			Canvas.SetLeft((UIElement)(object)EndThumb, end - EndThumb.ThumbWidth / 2.0);
			UpdateLine(start, end);
			UpdateKeyFrameThumbPositions();
		}
	}

	private void UpdateLine(double start, double end)
	{
		Canvas.SetLeft((UIElement)(object)RangeLine, start + StartThumb.ThumbWidth / 2.0);
		double num = end - start - StartThumb.ThumbWidth / 2.0 - EndThumb.ThumbWidth / 2.0;
		if (num > 0.0)
		{
			((FrameworkElement)RangeLine).Width = num;
		}
	}

	public double TimeToPos(double newTime)
	{
		if (Scale != null && Canvas != null)
		{
			return Scale.Map(newTime / 1000.0) * ((FrameworkElement)Canvas).Width;
		}
		return 0.0;
	}

	internal double PosToTime(double newPos)
	{
		if (Scale != null && Canvas != null)
		{
			double value = 0.0;
			if (Scale.TryInverseMap(newPos / ((FrameworkElement)Canvas).Width, out value))
			{
				return value * 1000.0;
			}
		}
		return 0.0;
	}

	private static int SnapTime(int time)
	{
		double num = (double)time / 1000.0;
		double num2 = Math.Round(num, 0);
		double num3 = Math.Abs(num - num2);
		if (num3 < 0.01)
		{
			time = (int)(num2 * 1000.0);
		}
		return time;
	}

	internal void MoveThumb(TimelineViewerRangeSelectorThumb thumb, double x, int keyFrameIndex)
	{
		int time = (int)PosToTime(x + thumb.ThumbWidth / 2.0);
		time = SnapTime(time);
		double num = TimeToPos(time);
		Canvas.SetLeft((UIElement)(object)thumb, num - thumb.ThumbWidth / 2.0);
		UpdateLine(Canvas.GetLeft((UIElement)(object)StartThumb) + StartThumb.ThumbWidth / 2.0, Canvas.GetLeft((UIElement)(object)EndThumb) + EndThumb.ThumbWidth / 2.0);
		TimelineKeyFrameData value = new TimelineKeyFrameData(time, InternalKeyFrames[keyFrameIndex].Value);
		InternalKeyFrames[keyFrameIndex] = value;
		SetKeyFramesProperty();
		DraggingValueText.Text = ((double)time / 1000.0).ToString(CultureInfo.CurrentCulture);
		Canvas.SetLeft((UIElement)(object)DraggingValueText, Canvas.GetLeft((UIElement)(object)thumb) + thumb.ThumbWidth);
		RaiseRangeChanging();
	}

	private void StartThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		Interactor.HandleStartThumbDragDelta(e.HorizontalChange);
	}

	internal void CompleteThumb()
	{
		((UIElement)DraggingValueText).Visibility = (Visibility)1;
		if (DraggingThumb != null)
		{
			if (Moved)
			{
				RaiseRangeChanged();
			}
			else
			{
				RaiseTimelineThumbClick();
			}
			DraggingThumb = null;
		}
	}

	private void StartThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		Interactor.HandleStartThumbDragCompleted();
	}

	internal void StartMovingThumb(TimelineViewerRangeSelectorThumb thumb, int keyFrameIndex)
	{
		Moved = false;
		UpdateOldRange();
		DraggingThumb = thumb;
		DraggingValueText.Text = ((double)InternalKeyFrames[keyFrameIndex].Time / 1000.0).ToString(CultureInfo.CurrentCulture);
		((UIElement)DraggingValueText).Visibility = (Visibility)0;
		Canvas.SetLeft((UIElement)(object)DraggingValueText, Canvas.GetLeft((UIElement)(object)thumb) + StartThumb.ThumbWidth);
		Canvas.SetTop((UIElement)(object)DraggingValueText, Canvas.GetTop((UIElement)(object)thumb) + StartThumb.ThumbHeight / 2.0);
	}

	private void StartThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		Interactor.HandleStartThumbDragStarted();
	}

	private void EndThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		Interactor.HandleEndThumbDragDelta(e.HorizontalChange);
	}

	private void EndThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		Interactor.HandleEndThumbDragCompleted();
	}

	private void EndThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		Interactor.HandleEndThumbDragStarted();
	}

	private void KeyframeThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		Interactor.HandleKeyframeThumbDragDelta(e.HorizontalChange);
	}

	private void KeyframeThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		Interactor.HandleKeyframeThumbDragCompleted();
	}

	private void KeyframeThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		Interactor.HandleKeyframeThumbDragStarted(sender);
	}

	internal void RaiseRangeChanged()
	{
		TimelineRangeChangedEventArgs e = CreateRangeChangedEventArgs();
		OnRangeChangedEvent(e);
	}

	private void RaiseRangeChanging()
	{
		TimelineRangeChangedEventArgs e = CreateRangeChangedEventArgs();
		OnRangeChangingEvent(e);
	}

	private void RaiseTimelineThumbClick()
	{
		TimelineThumbClickEventArgs e = new TimelineThumbClickEventArgs();
		if (DraggingThumb == StartThumb)
		{
			e.KeyFrameIndex = 0;
		}
		else if (DraggingThumb == EndThumb)
		{
			e.KeyFrameIndex = InternalKeyFrames.Count - 1;
		}
		else
		{
			e.KeyFrameIndex = KeyframeThumbs.IndexOf(DraggingThumb) + 1;
		}
		e.CurrentTime = (int)PosToTime(Canvas.GetLeft((UIElement)(object)DraggingThumb));
		e.Thumb = (UIElement)(object)DraggingThumb;
		e.OriginalEventArgs = DraggingThumb.OriginalEventArgs;
		OnTimelineThumbClickEvent(e);
	}

	private TimelineRangeChangedEventArgs CreateRangeChangedEventArgs()
	{
		TimelineRangeChangedEventArgs e = new TimelineRangeChangedEventArgs();
		e.OldRange = _oldRange;
		e.NewRange = new TimelineData();
		e.NewRange.KeyFrames = new Collection<TimelineKeyFrameData>();
		foreach (TimelineKeyFrameData internalKeyFrame in InternalKeyFrames)
		{
			TimelineKeyFrameData item = new TimelineKeyFrameData(internalKeyFrame.Time, internalKeyFrame.Value);
			e.NewRange.KeyFrames.Add(item);
		}
		return e;
	}

	internal void ClearStartTip()
	{
		if (StartThumb != null)
		{
			ToolTipService.SetToolTip((DependencyObject)(object)StartThumb, (object)string.Empty);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Silverlight compatibility")]
	internal void UpdateStartTip()
	{
		if (StartThumb != null && InternalKeyFrames != null && InternalKeyFrames.Count > 0)
		{
			double num = (double)InternalKeyFrames[0].Time / 1000.0;
			_ = (string)((FrameworkElement)Canvas).Resources[(object)"ThumbToolTipFormat"];
			string text = string.Format(CultureInfo.CurrentCulture, num.ToString(CultureInfo.CurrentCulture), new object[1] { InternalKeyFrames[0].Value.ToString() });
			ToolTipService.SetToolTip((DependencyObject)(object)StartThumb, (object)text);
			AssignThumbValue(StartThumb, 0);
		}
	}

	private void AssignThumbValue(TimelineViewerRangeSelectorThumb thumb, int index)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if ((object)InternalKeyFrames[0].Value.GetType() == typeof(string))
		{
			thumb.Value = InternalKeyFrames[index].Value.ToString();
		}
		else if ((object)InternalKeyFrames[0].Value.GetType() == typeof(Color))
		{
			thumb.Value = (object)(Color)InternalKeyFrames[index].Value;
		}
	}

	internal void ClearEndTip()
	{
		ToolTipService.SetToolTip((DependencyObject)(object)EndThumb, (object)string.Empty);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Silverlight compatibility")]
	internal void UpdateEndTip()
	{
		if (EndThumb != null && InternalKeyFrames != null && InternalKeyFrames.Count > 0)
		{
			int count = InternalKeyFrames.Count;
			double num = (double)InternalKeyFrames[count - 1].Time / 1000.0;
			string format = (string)((FrameworkElement)Canvas).Resources[(object)"ThumbToolTipFormat"];
			string text = string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				num.ToString(CultureInfo.CurrentCulture),
				InternalKeyFrames[count - 1].Value.ToString()
			});
			ToolTipService.SetToolTip((DependencyObject)(object)EndThumb, (object)text);
			AssignThumbValue(EndThumb, count - 1);
		}
	}

	internal void ClearKeyframeTips()
	{
		if (InternalKeyFrames == null || InternalKeyFrames.Count <= 0)
		{
			return;
		}
		foreach (TimelineViewerRangeSelectorThumb keyframeThumb in KeyframeThumbs)
		{
			ToolTipService.SetToolTip((DependencyObject)(object)keyframeThumb, (object)string.Empty);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Silverlight compatibility")]
	internal void UpdateKeyframeTips()
	{
		if (InternalKeyFrames == null || InternalKeyFrames.Count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (TimelineViewerRangeSelectorThumb keyframeThumb in KeyframeThumbs)
		{
			double num2 = (double)InternalKeyFrames[num + 1].Time / 1000.0;
			string format = (string)((FrameworkElement)Canvas).Resources[(object)"ThumbToolTipFormat"];
			string text = string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				num2.ToString(CultureInfo.CurrentCulture),
				InternalKeyFrames[num + 1].Value.ToString()
			});
			ToolTipService.SetToolTip((DependencyObject)(object)keyframeThumb, (object)text);
			AssignThumbValue(keyframeThumb, num + 1);
			num++;
		}
	}

	private void KeyFrameSelectorClick(object sender, TimelineViewerRangeLineClickEventArgs e)
	{
		Interactor.HandleKeyFrameSelectorClick(e.Range);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Thumb is owned by control.")]
	internal void MakeKeyframeThumb(double x, int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		TimelineViewerRangeSelectorThumb timelineViewerRangeSelectorThumb = new TimelineViewerRangeSelectorThumb();
		timelineViewerRangeSelectorThumb.ThumbBrush = (Brush)new SolidColorBrush(Colors.Blue);
		timelineViewerRangeSelectorThumb.DragStarted += KeyframeThumbDragStarted;
		timelineViewerRangeSelectorThumb.DragCompleted += KeyframeThumbDragCompleted;
		timelineViewerRangeSelectorThumb.DragDelta += KeyframeThumbDragDelta;
		ToolTipService.SetPlacement((DependencyObject)(object)timelineViewerRangeSelectorThumb, (PlacementMode)2);
		Canvas.SetTop((UIElement)(object)timelineViewerRangeSelectorThumb, 5.0);
		Canvas.SetLeft((UIElement)(object)timelineViewerRangeSelectorThumb, x);
		int num = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)Canvas).Children).IndexOf((UIElement)(object)StartThumb);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)Canvas).Children).Insert(num - index + 1, (UIElement)(object)timelineViewerRangeSelectorThumb);
		KeyframeThumbs.Insert(index - 1, timelineViewerRangeSelectorThumb);
	}

	internal TimelineViewerRangeSelectorThumb NextThumb(TimelineViewerRangeSelectorThumb currentThumb)
	{
		if (currentThumb == StartThumb)
		{
			if (KeyframeThumbs.Count > 0)
			{
				return KeyframeThumbs[0];
			}
			return EndThumb;
		}
		int num = KeyframeThumbs.IndexOf(currentThumb);
		if (num == KeyframeThumbs.Count - 1)
		{
			return EndThumb;
		}
		return KeyframeThumbs[num + 1];
	}

	internal TimelineViewerRangeSelectorThumb PreviousThumb(TimelineViewerRangeSelectorThumb currentThumb)
	{
		if (currentThumb == EndThumb)
		{
			if (KeyframeThumbs.Count > 0)
			{
				return KeyframeThumbs[KeyframeThumbs.Count - 1];
			}
			return StartThumb;
		}
		int num = KeyframeThumbs.IndexOf(currentThumb);
		if (num == 0)
		{
			return StartThumb;
		}
		return KeyframeThumbs[num - 1];
	}

	internal void UpdateOldRange()
	{
		_oldRange.KeyFrames = new Collection<TimelineKeyFrameData>();
		foreach (TimelineKeyFrameData internalKeyFrame in InternalKeyFrames)
		{
			TimelineKeyFrameData item = new TimelineKeyFrameData(internalKeyFrame.Time, internalKeyFrame.Value);
			_oldRange.KeyFrames.Add(item);
		}
	}

	internal void UpdateKeyFrameThumbPositions()
	{
		if (KeyframeThumbs == null || InternalKeyFrames == null || KeyframeThumbs.Count <= 0 || KeyframeThumbs.Count != InternalKeyFrames.Count - 2)
		{
			return;
		}
		for (int i = 0; i < InternalKeyFrames.Count - 1; i++)
		{
			if (i != 0)
			{
				double num = TimeToPos(InternalKeyFrames[i].Time);
				Canvas.SetLeft((UIElement)(object)KeyframeThumbs[i - 1], num - KeyframeThumbs[i - 1].ThumbWidth / 2.0);
			}
		}
	}

	private void StartTimeChanged(int newStartTime)
	{
		if (StartThumb != null && EndThumb != null && DraggingThumb != StartThumb)
		{
			double num = TimeToPos(newStartTime);
			double num2 = Canvas.GetLeft((UIElement)(object)EndThumb) + EndThumb.ThumbWidth / 2.0;
			if (num > num2)
			{
				num2 = num;
			}
			SetRange(num, num2);
		}
	}

	private void EndTimeChanged(int newEndTime)
	{
		if (StartThumb != null && EndThumb != null && DraggingThumb == null)
		{
			double num = TimeToPos(newEndTime);
			double num2 = Canvas.GetLeft((UIElement)(object)StartThumb) + StartThumb.ThumbWidth / 2.0;
			if (num2 > num)
			{
				num = num2;
			}
			SetRange(num2, num);
		}
	}

	private void StartValueChanged()
	{
		UpdateStartTip();
	}

	private void EndValueChanged()
	{
		UpdateEndTip();
	}

	private void SetStartAndEnd()
	{
		if (KeyFrames != null)
		{
			double start = TimeToPos(KeyFrames[0].Time);
			double end = TimeToPos(InternalKeyFrames[InternalKeyFrames.Count - 1].Time);
			SetRange(start, end);
		}
	}

	private void OnScaleChanged()
	{
		SetStartAndEnd();
	}

	private void SetKeyFrames()
	{
		if (Canvas == null)
		{
			return;
		}
		int num = 1;
		foreach (TimelineViewerRangeSelectorThumb keyframeThumb in KeyframeThumbs)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)Canvas).Children).Remove((UIElement)(object)keyframeThumb);
			num++;
		}
		foreach (TimelineViewerRangeSelectorThumb keyframeThumb2 in KeyframeThumbs)
		{
			keyframeThumb2.DragStarted -= KeyframeThumbDragStarted;
			keyframeThumb2.DragCompleted -= KeyframeThumbDragCompleted;
			keyframeThumb2.DragDelta -= KeyframeThumbDragDelta;
		}
		KeyframeThumbs.Clear();
		InternalKeyFrames.Clear();
		if (KeyFrames == null)
		{
			return;
		}
		InternalKeyFrames = new Collection<TimelineKeyFrameData>();
		foreach (TimelineKeyFrameData keyFrame in KeyFrames)
		{
			InternalKeyFrames.Add(keyFrame);
		}
		for (int i = 0; i < InternalKeyFrames.Count; i++)
		{
			if (i == 0)
			{
				StartTimeChanged(KeyFrames[i].Time);
				continue;
			}
			if (i == InternalKeyFrames.Count - 1)
			{
				EndTimeChanged(KeyFrames[i].Time);
				continue;
			}
			double x = TimeToPos(KeyFrames[i].Time);
			MakeKeyframeThumb(x, i);
		}
		StartValueChanged();
		EndValueChanged();
		UpdateKeyframeTips();
		UpdateKeyFrameThumbPositions();
	}

	private void OnKeyFramesChanged()
	{
		if (!_settingKeyFrameProperty)
		{
			SetKeyFrames();
		}
	}

	internal void SetKeyFramesProperty()
	{
		_settingKeyFrameProperty = true;
		KeyFrames = new Collection<TimelineKeyFrameData>(InternalKeyFrames);
		_settingKeyFrameProperty = false;
	}

	private void OnSupportsKeyFramesChanged()
	{
		if (RangeLine != null)
		{
			RangeLine.SupportsKeyFrames = SupportsKeyFrames;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static TimelineViewerItem()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		ScaleProperty = DependencyProperty.Register("Scale", typeof(IDataMapper<double>), typeof(TimelineViewerItem), new PropertyMetadata((object)null, (PropertyChangedCallback)ScaleChangedShim));
		KeyFramesProperty = DependencyProperty.Register("KeyFrames", typeof(Collection<TimelineKeyFrameData>), typeof(TimelineViewerItem), new PropertyMetadata((object)null, (PropertyChangedCallback)KeyFramesChangedShim));
		SupportsKeyFramesProperty = DependencyProperty.Register("SupportsKeyFrames", typeof(bool), typeof(TimelineViewerItem), new PropertyMetadata((object)false, (PropertyChangedCallback)SupportsKeyFramesChangedShim));
	}

	public TimelineViewerItem()
	{
		base.DefaultStyleKey = typeof(TimelineViewerItem);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Canvas canvas = Canvas;
		DependencyObject templateChild = base.GetTemplateChild("PART_Canvas");
		_privateBackingFieldForProperty_Canvas = (Canvas)(object)((templateChild is Canvas) ? templateChild : null);
		InitializeCanvas(canvas, Canvas);
		TimelineViewerRangeSelectorLine rangeLine = RangeLine;
		_privateBackingFieldForProperty_RangeLine = base.GetTemplateChild("PART_RangeLine") as TimelineViewerRangeSelectorLine;
		InitializeRangeLine(rangeLine, RangeLine);
		TimelineViewerRangeSelectorThumb startThumb = StartThumb;
		_privateBackingFieldForProperty_StartThumb = base.GetTemplateChild("PART_StartThumb") as TimelineViewerRangeSelectorThumb;
		InitializeStartThumb(startThumb, StartThumb);
		TimelineViewerRangeSelectorThumb endThumb = EndThumb;
		_privateBackingFieldForProperty_EndThumb = base.GetTemplateChild("PART_EndThumb") as TimelineViewerRangeSelectorThumb;
		InitializeEndThumb(endThumb, EndThumb);
		_ = Track;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_Track");
		_privateBackingFieldForProperty_Track = (Line)(object)((templateChild2 is Line) ? templateChild2 : null);
		_ = DraggingValueText;
		DependencyObject templateChild3 = base.GetTemplateChild("PART_DraggingValueText");
		_privateBackingFieldForProperty_DraggingValueText = (TextBox)(object)((templateChild3 is TextBox) ? templateChild3 : null);
		InitializeTemplateParts();
	}

	private static void ScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewerItem timelineViewerItem = (TimelineViewerItem)(object)d;
		object objA = ((DependencyObject)timelineViewerItem).ReadLocalValue(ScaleProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(timelineViewerItem.ScaleSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(timelineViewerItem.ScaleSubpropertyChanged_SL, subscribe: true);
		timelineViewerItem.OnScaleChanged();
	}

	private void ScaleSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnScaleChanged();
	}

	private static void KeyFramesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewerItem timelineViewerItem = (TimelineViewerItem)(object)d;
		timelineViewerItem.OnKeyFramesChanged();
	}

	private static void SupportsKeyFramesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewerItem timelineViewerItem = (TimelineViewerItem)(object)d;
		timelineViewerItem.OnSupportsKeyFramesChanged();
	}

	protected virtual void OnTimelineThumbClickEvent(TimelineThumbClickEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<TimelineThumbClickEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_TimelineThumbClickEvent, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	protected virtual void OnRangeChangedEvent(TimelineRangeChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<TimelineRangeChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_RangeChangedEvent, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	protected virtual void OnRangeChangingEvent(TimelineRangeChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<TimelineRangeChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_RangeChangingEvent, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
