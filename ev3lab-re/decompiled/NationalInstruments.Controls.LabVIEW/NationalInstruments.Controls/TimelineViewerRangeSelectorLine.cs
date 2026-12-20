using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_KeyFrameSelector", Type = typeof(Button))]
[TemplatePart(Name = "PART_HitArea", Type = typeof(Path))]
[TemplatePart(Name = "PART_Grid", Type = typeof(Grid))]
public class TimelineViewerRangeSelectorLine : Control
{
	private EventHandler<TimelineViewerRangeLineClickEventArgs> _privateBackingFieldForEvent_TimelineViewerRangeLineClickEvent;

	private Grid _privateBackingFieldForProperty_Grid;

	private Path _privateBackingFieldForProperty_HitArea;

	private Button _privateBackingFieldForProperty_KeyFrameSelector;

	internal TimelineViewerRangeSelectorLineInteractor Interactor { get; set; }

	public bool SupportsKeyFrames { get; set; }

	internal Grid Grid => _privateBackingFieldForProperty_Grid;

	internal Path HitArea => _privateBackingFieldForProperty_HitArea;

	internal Button KeyFrameSelector => _privateBackingFieldForProperty_KeyFrameSelector;

	public event EventHandler<TimelineViewerRangeLineClickEventArgs> TimelineViewerRangeLineClickEvent
	{
		add
		{
			_privateBackingFieldForEvent_TimelineViewerRangeLineClickEvent = (EventHandler<TimelineViewerRangeLineClickEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_TimelineViewerRangeLineClickEvent, value);
		}
		remove
		{
			_privateBackingFieldForEvent_TimelineViewerRangeLineClickEvent = (EventHandler<TimelineViewerRangeLineClickEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_TimelineViewerRangeLineClickEvent, value);
		}
	}

	private void InitializeInstance()
	{
		Interactor = new TimelineViewerRangeSelectorLineInteractor(this);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeHitArea(Path oldHitArea, Path newHitArea)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		if (oldHitArea != null)
		{
			((UIElement)oldHitArea).MouseEnter -= RangeLineMouseEnter;
			((UIElement)oldHitArea).MouseLeave -= RangeLineMouseLeave;
			((UIElement)oldHitArea).MouseMove -= RangeLineMouseMove;
		}
		if (newHitArea != null)
		{
			((UIElement)newHitArea).MouseEnter += RangeLineMouseEnter;
			((UIElement)newHitArea).MouseLeave += RangeLineMouseLeave;
			((UIElement)newHitArea).MouseMove += RangeLineMouseMove;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeKeyFrameSelector(Button oldKeyFrameSelector, Button newKeyFrameSelector)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (oldKeyFrameSelector != null)
		{
			((UIElement)oldKeyFrameSelector).MouseLeave -= KeyframeSelectorMouseLeave;
			((ButtonBase)oldKeyFrameSelector).Click -= KeyframeSelectorClick;
		}
		if (newKeyFrameSelector != null)
		{
			((UIElement)newKeyFrameSelector).MouseLeave += KeyframeSelectorMouseLeave;
			((ButtonBase)newKeyFrameSelector).Click += KeyframeSelectorClick;
			((UIElement)newKeyFrameSelector).Opacity = 0.0;
		}
	}

	private void RangeLineMouseEnter(object sender, MouseEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		TimelineViewerRangeSelectorLineInteractor interactor = Interactor;
		Point position = e.GetPosition((UIElement)(object)Grid);
		interactor.HandleRangeLineMouseEnter(position.X);
	}

	private void RangeLineMouseMove(object sender, MouseEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		TimelineViewerRangeSelectorLineInteractor interactor = Interactor;
		Point position = e.GetPosition((UIElement)(object)Grid);
		interactor.HandleRangeLineMouseMove(position.X);
	}

	private void RangeLineMouseLeave(object sender, MouseEventArgs e)
	{
		Interactor.HandleRangeLineMouseLeave();
	}

	private void KeyframeSelectorMouseLeave(object sender, MouseEventArgs e)
	{
		Interactor.HandleKeyframeSelectorMouseLeave();
	}

	private void KeyframeSelectorClick(object sender, RoutedEventArgs e)
	{
		Interactor.HandleKeyframeSelectorClick();
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Structured this way to enable automated testing")]
	internal void RaiseRangeLineClick(TimelineViewerRangeLineClickEventArgs args)
	{
		OnTimelineViewerRangeLineClickEvent(args);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static TimelineViewerRangeSelectorLine()
	{
	}

	public TimelineViewerRangeSelectorLine()
	{
		base.DefaultStyleKey = typeof(TimelineViewerRangeSelectorLine);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = Grid;
		DependencyObject templateChild = base.GetTemplateChild("PART_Grid");
		_privateBackingFieldForProperty_Grid = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		Path hitArea = HitArea;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_HitArea");
		_privateBackingFieldForProperty_HitArea = (Path)(object)((templateChild2 is Path) ? templateChild2 : null);
		InitializeHitArea(hitArea, HitArea);
		Button keyFrameSelector = KeyFrameSelector;
		DependencyObject templateChild3 = base.GetTemplateChild("PART_KeyFrameSelector");
		_privateBackingFieldForProperty_KeyFrameSelector = (Button)(object)((templateChild3 is Button) ? templateChild3 : null);
		InitializeKeyFrameSelector(keyFrameSelector, KeyFrameSelector);
	}

	protected virtual void OnTimelineViewerRangeLineClickEvent(TimelineViewerRangeLineClickEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<TimelineViewerRangeLineClickEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_TimelineViewerRangeLineClickEvent, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
