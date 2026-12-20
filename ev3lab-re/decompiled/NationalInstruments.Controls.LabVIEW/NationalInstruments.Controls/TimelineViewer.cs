using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_Axis", Type = typeof(TimelineViewerAxis))]
[TemplatePart(Name = "PART_ScrollViewer", Type = typeof(ScrollViewer))]
[TemplatePart(Name = "PART_Root", Type = typeof(RegionPanel))]
[TemplatePart(Name = "PART_Panel", Type = typeof(Panel))]
public class TimelineViewer : Control, ISupportChildren
{
	private const int EdgeRegion = 5;

	public static readonly DependencyProperty TimelineSourceProperty;

	public static readonly DependencyProperty TimelineItemTemplateProperty;

	public static readonly DependencyProperty ScrollOffsetProperty;

	private readonly NationalInstruments.Controls.Data.ObjectCollection _privateBackingFieldForProperty_Children;

	private EventHandler<TimelineDataSelectedEventArgs> _privateBackingFieldForEvent_TimelineDataSelectedEvent;

	private EventHandler<TimelineRangeChangedEventArgs> _privateBackingFieldForEvent_TimelineDataChanged;

	private EventHandler<PropertyChangedEventArgs> _privateBackingFieldForEvent_TimelineViewerScrolled;

	internal ScrollViewer ScrollViewer { get; set; }

	internal TimelineViewerAxis Axis { get; set; }

	internal Panel ItemsPanel { get; set; }

	internal RegionPanel Root { get; set; }

	internal CartesianRenderArea Area { get; set; }

	internal TimelineViewerInteractor Interactor { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO: -adove")]
	public ObservableCollection<TimelineData> TimelineSource
	{
		get
		{
			return (ObservableCollection<TimelineData>)((DependencyObject)this).GetValue(TimelineSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TimelineSourceProperty, (object)value);
		}
	}

	public DataTemplate TimelineItemTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(TimelineItemTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TimelineItemTemplateProperty, (object)value);
		}
	}

	public double ScrollOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScrollOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScrollOffsetProperty, (object)value);
		}
	}

	public NationalInstruments.Controls.Data.ObjectCollection Children => _privateBackingFieldForProperty_Children;

	public event EventHandler<TimelineDataSelectedEventArgs> TimelineDataSelectedEvent
	{
		add
		{
			_privateBackingFieldForEvent_TimelineDataSelectedEvent = (EventHandler<TimelineDataSelectedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_TimelineDataSelectedEvent, value);
		}
		remove
		{
			_privateBackingFieldForEvent_TimelineDataSelectedEvent = (EventHandler<TimelineDataSelectedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_TimelineDataSelectedEvent, value);
		}
	}

	public event EventHandler<TimelineRangeChangedEventArgs> TimelineDataChanged
	{
		add
		{
			_privateBackingFieldForEvent_TimelineDataChanged = (EventHandler<TimelineRangeChangedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_TimelineDataChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_TimelineDataChanged = (EventHandler<TimelineRangeChangedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_TimelineDataChanged, value);
		}
	}

	public event EventHandler<PropertyChangedEventArgs> TimelineViewerScrolled
	{
		add
		{
			_privateBackingFieldForEvent_TimelineViewerScrolled = (EventHandler<PropertyChangedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_TimelineViewerScrolled, value);
		}
		remove
		{
			_privateBackingFieldForEvent_TimelineViewerScrolled = (EventHandler<PropertyChangedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_TimelineViewerScrolled, value);
		}
	}

	private void InitializeInstance()
	{
		Interactor = new TimelineViewerInteractor(this);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are owned by the control.")]
	private void AddScrollBarEvent(DependencyObject parent)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(parent, i);
			ScrollBar val = (ScrollBar)(object)((child is ScrollBar) ? child : null);
			if (val == null)
			{
				AddScrollBarEvent(child);
				continue;
			}
			string name = ((FrameworkElement)val).Name;
			if (name == "HorizontalScrollBar")
			{
				((RangeBase)val).ValueChanged += ScrollChanged;
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are owned by the control.")]
	public override void OnApplyTemplate()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("PART_ScrollViewer");
		ScrollViewer = (ScrollViewer)(object)((templateChild is ScrollViewer) ? templateChild : null);
		if (ScrollViewer != null)
		{
			((Control)ScrollViewer).ApplyTemplate();
			AddScrollBarEvent((DependencyObject)(object)ScrollViewer);
			((FrameworkElement)ScrollViewer).SizeChanged += ScrollViewerSizeChanged;
		}
		Area = new CartesianRenderArea((Control)(object)this);
		RegionPanel.SetRegion((UIElement)(object)Area, "TimelineViewerContent");
		Root = base.GetTemplateChild("PART_Root") as RegionPanel;
		if (Root != null)
		{
			Root.RegionChildren.Add(Area);
		}
		Axis = base.GetTemplateChild("PART_Axis") as TimelineViewerAxis;
		if (Axis != null)
		{
			Axis.RegisterTimelineViewerParent(this);
		}
		DependencyObject templateChild2 = base.GetTemplateChild("PART_Panel");
		ItemsPanel = (Panel)(object)((templateChild2 is Panel) ? templateChild2 : null);
		if (ItemsPanel == null || TimelineSource == null || TimelineSource.Count <= 0)
		{
			return;
		}
		foreach (TimelineData item in TimelineSource)
		{
			FrameworkElement val = CreateTimelineFromTemplate(item);
			((PresentationFrameworkCollection<UIElement>)(object)ItemsPanel.Children).Add((UIElement)(object)val);
		}
	}

	private void ScrollViewerSizeChanged(object sender, SizeChangedEventArgs e)
	{
		Interactor.HandleScrollViewerSizeChanged();
	}

	private void OnItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		Interactor.HandleItemsChanged(e.Action, e.OldItems, e.OldStartingIndex, e.NewItems, e.NewStartingIndex);
	}

	private void ScrollChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		ScrollOffset = e.NewValue;
		OnTimelineViewerScrolled("ScrollOffset");
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "TimelineViewerItem is owned by control.")]
	internal FrameworkElement CreateTimelineFromTemplate(object item)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)TimelineItemTemplate.LoadContent();
		if (val is TimelineViewerItem timelineViewerItem)
		{
			timelineViewerItem.RangeChangingEvent += ItemRangeChanging;
			timelineViewerItem.TimelineThumbClickEvent += TimelineThumbClick;
			timelineViewerItem.RangeChangedEvent += ItemRangeChanged;
			timelineViewerItem.Scale = Axis.GetDataMapper();
			TimelineData timelineData = (TimelineData)item;
			int time = timelineData.KeyFrames[timelineData.KeyFrames.Count - 1].Time;
			UpdateAxisRange(time);
		}
		val.DataContext = item;
		return val;
	}

	internal double TimeToPos(double newTime)
	{
		if (Axis != null && ItemsPanel != null)
		{
			IDataMapper<double> dataMapper = Axis.GetDataMapper();
			return dataMapper.Map(newTime / 1000.0) * ((FrameworkElement)Root).Width;
		}
		return 0.0;
	}

	internal void UpdateScrollViewer(double xOffset)
	{
		if (ScrollViewer == null)
		{
			return;
		}
		double horizontalOffset = ScrollViewer.HorizontalOffset;
		double num = horizontalOffset + ((FrameworkElement)ScrollViewer).ActualWidth;
		if (xOffset > num - 5.0)
		{
			double num2;
			for (num2 = horizontalOffset; num2 + ((FrameworkElement)ScrollViewer).ActualWidth < xOffset; num2 += 5.0)
			{
			}
			ScrollViewer.ScrollToHorizontalOffset(num2);
		}
		else if (xOffset < horizontalOffset - 5.0)
		{
			double num3 = horizontalOffset;
			while (num3 > xOffset && num3 > 0.0)
			{
				num3 -= 5.0;
			}
			if (num3 < 5.0)
			{
				num3 = 0.0;
			}
			ScrollViewer.ScrollToHorizontalOffset(num3);
		}
	}

	internal void UpdateAxisRange(double endTime)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		double minimum = Axis.Range.Minimum;
		double maximum = Axis.Range.Maximum;
		if (!(endTime >= maximum * 1000.0))
		{
			return;
		}
		double num = maximum + 1.0;
		int num2 = 1;
		while (endTime > num * 1000.0)
		{
			num++;
			num2++;
		}
		RegionPanel root = Root;
		((FrameworkElement)root).Width = ((FrameworkElement)root).Width + (double)(num2 * 50);
		Axis.Range = new Range<double>(minimum, num);
		Axis.MajorDivisions.Mode = RangeDivisionsMode.CreateCountMode((int)(num - minimum) + 1);
		foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)ItemsPanel.Children)
		{
			FrameworkElement val = item;
			val.Width += (double)(num2 * 50);
		}
	}

	private void ItemRangeChanging(object sender, TimelineRangeChangedEventArgs e)
	{
		Interactor.HandleItemRangeChanging((TimelineViewerItem)sender, e.OldRange, e.NewRange);
	}

	private void ItemRangeChanged(object sender, TimelineRangeChangedEventArgs e)
	{
		Interactor.HandleItemRangeChanged((TimelineViewerItem)sender, e.OldRange, e.NewRange);
	}

	internal void RaiseTimelineDataChanged(TimelineRangeChangedEventArgs args)
	{
		OnTimelineDataChanged(args);
	}

	private void TimelineThumbClick(object sender, TimelineThumbClickEventArgs e)
	{
		Interactor.HandleThumbClick((TimelineViewerItem)sender, e.Thumb, e.KeyFrameIndex, e.OriginalEventArgs);
	}

	internal void RaiseTimelineDataSelectedEvent(TimelineDataSelectedEventArgs args)
	{
		OnTimelineDataSelectedEvent(args);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "TimelineSource is owned by control.")]
	private void OnTimelineSourceChanged()
	{
		TimelineSource.CollectionChanged += OnItemsChanged;
	}

	private void OnScrollOffsetChanged()
	{
		if (ScrollViewer != null)
		{
			double horizontalOffset = ScrollViewer.HorizontalOffset;
			if (horizontalOffset != ScrollOffset)
			{
				ScrollViewer.ScrollToHorizontalOffset(ScrollOffset);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Access restricted to interface.")]
	void ISupportChildren.AddDependentChild(object child)
	{
		Area.IfNotNull((CartesianRenderArea a) =>
		{
			a.RendererCollection.Add(child);
		});
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Access restricted to interface.")]
	void ISupportChildren.RemoveDependentChild(object child)
	{
		Area.IfNotNull((CartesianRenderArea a) =>
		{
			a.RendererCollection.Remove(child);
		});
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static TimelineViewer()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		TimelineItemTemplateProperty = DependencyProperty.Register("TimelineItemTemplate", typeof(DataTemplate), typeof(TimelineViewer), new PropertyMetadata((object)null));
		TimelineSourceProperty = DependencyProperty.Register("TimelineSource", typeof(ObservableCollection<TimelineData>), typeof(TimelineViewer), new PropertyMetadata((object)null, (PropertyChangedCallback)TimelineSourceChangedShim));
		ScrollOffsetProperty = DependencyProperty.Register("ScrollOffset", typeof(double), typeof(TimelineViewer), new PropertyMetadata((object)0.0, (PropertyChangedCallback)ScrollOffsetChangedShim));
	}

	public TimelineViewer()
	{
		_privateBackingFieldForProperty_Children = new NationalInstruments.Controls.Data.ObjectCollection();
		base.DefaultStyleKey = typeof(TimelineViewer);
		InitializeInstance();
	}

	private static void TimelineSourceChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewer timelineViewer = (TimelineViewer)(object)d;
		timelineViewer.OnTimelineSourceChanged();
	}

	private static void ScrollOffsetChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewer timelineViewer = (TimelineViewer)(object)d;
		timelineViewer.OnScrollOffsetChanged();
	}

	protected virtual void OnTimelineDataSelectedEvent(TimelineDataSelectedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<TimelineDataSelectedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_TimelineDataSelectedEvent, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	protected virtual void OnTimelineDataChanged(TimelineRangeChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<TimelineRangeChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_TimelineDataChanged, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	protected virtual void OnTimelineViewerScrolled(PropertyChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<PropertyChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_TimelineViewerScrolled, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the TimelineViewerScrolled event.")]
	protected void OnTimelineViewerScrolled(string propertyName)
	{
		PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
		OnTimelineViewerScrolled(e);
	}
}
