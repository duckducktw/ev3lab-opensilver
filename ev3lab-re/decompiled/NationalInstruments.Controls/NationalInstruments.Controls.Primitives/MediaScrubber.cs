using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[TemplatePart(Name = "PART_Thumb", Type = typeof(ProgrammaticThumb))]
[TemplatePart(Name = "PART_OperateAreaRoot", Type = typeof(Grid))]
[TemplateVisualState(GroupName = "CommonStates", Name = "Normal")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Disabled")]
public class MediaScrubber : Control
{
	private const string CommonGroupName = "CommonStates";

	private const string NormalStateName = "Normal";

	private const string DisabledStateName = "Disabled";

	public static readonly DependencyProperty PositionProperty;

	public static readonly DependencyProperty MediaViewerProperty;

	private Grid _privateBackingFieldForProperty_OperateAreaRoot;

	private ProgrammaticThumb _privateBackingFieldForProperty_Thumb;

	private double _startPositionMilliseconds;

	private double _cumulativeChange;

	private bool _shouldPlayAfterScrub;

	public TimeSpan Position
	{
		get
		{
			return (TimeSpan)((DependencyObject)this).GetValue(PositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PositionProperty, (object)value);
		}
	}

	public MediaViewer MediaViewer
	{
		get
		{
			return (MediaViewer)((DependencyObject)this).GetValue(MediaViewerProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MediaViewerProperty, (object)value);
		}
	}

	private Grid OperateAreaRoot => _privateBackingFieldForProperty_OperateAreaRoot;

	private ProgrammaticThumb Thumb => _privateBackingFieldForProperty_Thumb;

	private double MillisecondsPerPixel
	{
		get
		{
			if (OperateAreaWidth == 0.0)
			{
				return 0.0;
			}
			return TotalMilliseconds / OperateAreaWidth;
		}
	}

	private double OperateAreaWidth
	{
		get
		{
			if (OperateAreaRoot != null)
			{
				return ((FrameworkElement)OperateAreaRoot).ActualWidth;
			}
			return 0.0;
		}
	}

	private double TotalMilliseconds
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			if (MediaViewer != null)
			{
				Duration duration = MediaViewer.Duration;
				if (duration.HasTimeSpan)
				{
					Duration duration2 = MediaViewer.Duration;
					return duration2.TimeSpan.TotalMilliseconds;
				}
			}
			return 0.0;
		}
	}

	private Range<double> PositionRange => Range.Create(0.0, Math.Max(TotalMilliseconds, double.Epsilon));

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static MediaScrubber()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		PositionProperty = DependencyProperty.Register("Position", typeof(TimeSpan), typeof(MediaScrubber), new PropertyMetadata((object)TimeSpan.Zero, (PropertyChangedCallback)PositionChangedShim));
		MediaViewerProperty = DependencyProperty.Register("MediaViewer", typeof(MediaViewer), typeof(MediaScrubber), new PropertyMetadata((object)null, (PropertyChangedCallback)MediaViewerChangedShim));
	}

	public MediaScrubber()
	{
		base.DefaultStyleKey = typeof(MediaScrubber);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Grid operateAreaRoot = OperateAreaRoot;
		DependencyObject templateChild = base.GetTemplateChild("PART_OperateAreaRoot");
		_privateBackingFieldForProperty_OperateAreaRoot = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		InitializeOperateAreaRoot(operateAreaRoot, OperateAreaRoot);
		ProgrammaticThumb thumb = Thumb;
		_privateBackingFieldForProperty_Thumb = base.GetTemplateChild("PART_Thumb") as ProgrammaticThumb;
		InitializeThumb(thumb, Thumb);
		InitializeTemplateParts();
	}

	private static void PositionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MediaScrubber mediaScrubber = (MediaScrubber)(object)d;
		mediaScrubber.OnPositionChanged();
	}

	private static void MediaViewerChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MediaScrubber mediaScrubber = (MediaScrubber)(object)d;
		mediaScrubber.OnMediaViewerChanged();
	}

	private void InitializeInstance()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		InitPlatformSpecific();
		((FrameworkElement)this).SizeChanged += OnSizeChanged;
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateTrackLayout();
	}

	private void OnPositionChanged()
	{
		UpdateTrackLayout();
	}

	private void OnMediaViewerChanged()
	{
		AttachMediaViewer();
	}

	private void AttachMediaViewer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (MediaViewer != null)
		{
			Binding val = new Binding("Position");
			val.Source = MediaViewer;
			val.Mode = (BindingMode)3;
			((FrameworkElement)this).SetBinding(PositionProperty, val);
		}
		else
		{
			Position = TimeSpan.Zero;
		}
	}

	private double MillisecondsFromPixels(double offset)
	{
		return MillisecondsPerPixel * offset;
	}

	private void InitializeTemplateParts()
	{
		UpdateTrackLayout();
		ApplyTemplatePlatformSpecific();
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeThumb(ProgrammaticThumb oldThumb, ProgrammaticThumb newThumb)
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
		if (oldThumb != null)
		{
			oldThumb.DragStarted -= HandleThumbDragStarted;
			oldThumb.DragDelta -= HandleThumbDragDelta;
			oldThumb.DragCompleted -= HandleThumbDragCompleted;
		}
		if (newThumb != null)
		{
			newThumb.DragStarted += HandleThumbDragStarted;
			newThumb.DragDelta += HandleThumbDragDelta;
			newThumb.DragCompleted += HandleThumbDragCompleted;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeOperateAreaRoot(Grid oldOperateAreaRoot, Grid newOperateAreaRoot)
	{
		oldOperateAreaRoot.IfNotNull((Grid o) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)o).MouseLeftButtonDown -= OnOperateAreaMouseDown;
		});
		newOperateAreaRoot.IfNotNull((Grid o) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)o).MouseLeftButtonDown += OnOperateAreaMouseDown;
		});
	}

	private void HandleThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		if (!e.Canceled)
		{
			UpdatePositionFromDrag();
		}
		else
		{
			Position = TimeSpan.FromMilliseconds(_startPositionMilliseconds);
		}
		if (MediaViewer != null && _shouldPlayAfterScrub)
		{
			MediaViewer.Play();
		}
		_shouldPlayAfterScrub = false;
	}

	private void HandleThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		if (MediaViewer != null && !_shouldPlayAfterScrub)
		{
			_shouldPlayAfterScrub = MediaViewer.IsPlaying;
		}
		PauseMedia();
		_startPositionMilliseconds = Position.TotalMilliseconds;
		_cumulativeChange = 0.0;
	}

	private void HandleThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		_cumulativeChange += e.HorizontalChange;
		UpdatePositionFromDrag();
	}

	private void UpdatePositionFromDrag()
	{
		double value = _startPositionMilliseconds + MillisecondsFromPixels(_cumulativeChange);
		value = PositionRange.Clip(value);
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(value);
		if (Position != timeSpan)
		{
			Position = timeSpan;
		}
	}

	private void OnOperateAreaMouseDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (MediaViewer != null)
		{
			_shouldPlayAfterScrub = MediaViewer.IsPlaying;
		}
		PauseMedia();
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)OperateAreaRoot);
		Position = TimeSpan.FromMilliseconds(MillisecondsFromPixels(position.X));
		if (!Thumb.AttachToMouse((MouseEventArgs)(object)e))
		{
			_shouldPlayAfterScrub = false;
		}
	}

	private void UpdateTrackLayout()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (OperateAreaRoot != null && OperateAreaRoot.ColumnDefinitions != null && ((PresentationFrameworkCollection<ColumnDefinition>)(object)OperateAreaRoot.ColumnDefinitions).Count == 3)
		{
			((PresentationFrameworkCollection<ColumnDefinition>)(object)OperateAreaRoot.ColumnDefinitions)[0].Width = new GridLength(GetPositionAsPercent() * OperateAreaWidth, (GridUnitType)1);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)OperateAreaRoot.ColumnDefinitions)[2].Width = new GridLength(1.0, (GridUnitType)2);
		}
	}

	private double GetPositionAsPercent()
	{
		if (TotalMilliseconds == 0.0)
		{
			return 0.0;
		}
		return PositionRange.Clip(Position.TotalMilliseconds) / TotalMilliseconds;
	}

	private void PauseMedia()
	{
		if (MediaViewer != null)
		{
			MediaViewer.Pause();
		}
	}

	private void InitPlatformSpecific()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((Control)this).IsEnabledChanged += OnIsEnabledChanged;
	}

	private void ApplyTemplatePlatformSpecific()
	{
		UpdateVisualState(useTransitions: false);
	}

	private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		UpdateVisualState(useTransitions: true);
	}

	private void UpdateVisualState(bool useTransitions)
	{
		if (((Control)this).IsEnabled)
		{
			GoToState("Normal", useTransitions);
		}
		else
		{
			GoToState("Disabled", useTransitions);
		}
	}

	private void GoToState(string stateName, bool useTransitions)
	{
		VisualStateManager.GoToState((Control)(object)this, stateName, useTransitions);
	}
}
