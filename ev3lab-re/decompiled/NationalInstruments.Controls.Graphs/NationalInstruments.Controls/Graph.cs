using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_Root", Type = typeof(RegionPanel))]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class Graph : LayeredGraph, IGraphScrollBarInteractorTarget, IDefaultDataProcessorTarget, IGraphComponentManagerTarget, IRenderableGraph, IQueryableGraph, IGraphBase
{
	private const int HorizontalDimension = 0;

	private const int VerticalDimension = 1;

	private const int DefaultInteractionHistoryCount = 200;

	private const int RefreshPriority = 2;

	private const int ReprocessInvalidatedPlotsPriority = 1;

	private const int RedrawInvalidatedPlotsPriority = 0;

	private EventHandler<EventArgs> _privateBackingFieldForEvent_OnInteractionFinished;

	protected static readonly IGenericMaker<Func<IList<IBuffer>, IDataMapper, object>> ZoomToFitHelperMaker;

	private LazyMap<ICartesianAxis, AxisPresenterGroup> _axisPresenterCache;

	private static readonly IGenericMaker<Func<IBuffer, IDataMapper, Range<double>>> _getMappedDataRangeHelperMaker;

	private GraphScrollBarInteractor[] _scrollBarInteractors;

	private Point _mouseDragStart;

	private Point _mouseDragEnd;

	private Point _mousePoint;

	private bool _mouseLeftButtonPressed;

	private FrameworkElement _interationVisual;

	private GraphInteraction _currentInteraction;

	private ZoomPanInfo _localZoomPan = ZoomPanInfo.Identity;

	private readonly LimitedStack<ZoomPanInfo> _zoomPanStack = new LimitedStack<ZoomPanInfo>(200);

	private readonly Dictionary<int, RelativeDataCollection> _relativePlotData = new Dictionary<int, RelativeDataCollection>();

	private readonly GraphUpdateAction _pendingOperation = new GraphUpdateAction();

	private readonly GraphInteractionCollection _privateBackingFieldForProperty_GraphInteractions;

	public static readonly DependencyProperty DefaultInteractionProperty;

	public static readonly DependencyProperty InteractionHistoryCountProperty;

	public static readonly DependencyProperty ZoomFactorProperty;

	public static readonly DependencyProperty DefaultPlotRenderersProperty;

	public static readonly DependencyProperty TargetLocationProperty;

	public static readonly DependencyProperty PhosphorModeProperty;

	public static readonly DependencyProperty PhosphorColorRampProperty;

	public static readonly DependencyProperty HorizontalScrollBarPositionProperty;

	public static readonly DependencyProperty VerticalScrollBarPositionProperty;

	public static readonly DependencyProperty HorizontalScrollBarVisibilityProperty;

	public static readonly DependencyProperty VerticalScrollBarVisibilityProperty;

	public static readonly DependencyProperty ScrollBarStyleProperty;

	private RegionPanel _privateBackingFieldForProperty_Root;

	private CartesianGraphComponentManager _privateBackingFieldForProperty_GraphComponentManager;

	private QueryableGraphCartesianHelper _privateBackingFieldForProperty_QueryableGraphHelper;

	private RenderablePlotHitTestHelper _privateBackingFieldForProperty_PlotHitTestHelper;

	private bool _privateBackingFieldForProperty_DefaultPlotRenderers_RevertingDependencyPropertyChange_SL;

	public PlotCollection Plots => GraphComponentManager.CartesianPlots;

	public AxisCollection Axes => GraphComponentManager.CartesianAxes;

	public override PlotObserverCollection AllPlots => GraphComponentManager.AllPlots;

	public override ScaleObserverCollection AllScales => GraphComponentManager.AllScales;

	protected Dictionary<int, RelativeDataCollection> RelativeData => _relativePlotData;

	protected DefaultPipelineDataProcessor CartesianDataProcessor => DataProcessor.AssertType<DefaultPipelineDataProcessor>(new string[0]);

	private LazyMap<ICartesianAxis, AxisPresenterGroup> AxisPresenterCache
	{
		get
		{
			if (_axisPresenterCache == null)
			{
				_axisPresenterCache = new LazyMap<ICartesianAxis, AxisPresenterGroup>((ICartesianAxis axis) => new AxisPresenterGroup(axis, this, Root));
			}
			return _axisPresenterCache;
		}
	}

	public bool IsInputPlotsProcessor => false;

	[Category("Graph")]
	public GraphInteractionCollection GraphInteractions => _privateBackingFieldForProperty_GraphInteractions;

	[Category("Graph")]
	public GraphInteraction DefaultInteraction
	{
		get
		{
			return (GraphInteraction)((DependencyObject)this).GetValue(DefaultInteractionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefaultInteractionProperty, (object)value);
		}
	}

	[Category("Graph")]
	public int InteractionHistoryCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(InteractionHistoryCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionHistoryCountProperty, (object)value);
		}
	}

	[Category("Graph")]
	public double ZoomFactor
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ZoomFactorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ZoomFactorProperty, (object)value);
		}
	}

	[Category("Graph")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
	public PlotRendererCollection DefaultPlotRenderers
	{
		get
		{
			return (PlotRendererCollection)((DependencyObject)this).GetValue(DefaultPlotRenderersProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefaultPlotRenderersProperty, (object)value);
		}
	}

	[Category("Graph")]
	public ColorRamp PhosphorColorRamp
	{
		get
		{
			return (ColorRamp)((DependencyObject)this).GetValue(PhosphorColorRampProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PhosphorColorRampProperty, (object)value);
		}
	}

	[Category("Graph")]
	public RelativePosition HorizontalScrollBarPosition
	{
		get
		{
			return (RelativePosition)((DependencyObject)this).GetValue(HorizontalScrollBarPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HorizontalScrollBarPositionProperty, (object)value);
		}
	}

	[Category("Graph")]
	public RelativePosition VerticalScrollBarPosition
	{
		get
		{
			return (RelativePosition)((DependencyObject)this).GetValue(VerticalScrollBarPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalScrollBarPositionProperty, (object)value);
		}
	}

	[Category("Graph")]
	public GraphScrollBarVisibility HorizontalScrollBarVisibility
	{
		get
		{
			return (GraphScrollBarVisibility)((DependencyObject)this).GetValue(HorizontalScrollBarVisibilityProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HorizontalScrollBarVisibilityProperty, (object)value);
		}
	}

	[Category("Graph")]
	public GraphScrollBarVisibility VerticalScrollBarVisibility
	{
		get
		{
			return (GraphScrollBarVisibility)((DependencyObject)this).GetValue(VerticalScrollBarVisibilityProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalScrollBarVisibilityProperty, (object)value);
		}
	}

	[Category("Graph")]
	public Style ScrollBarStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Style)((DependencyObject)this).GetValue(ScrollBarStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScrollBarStyleProperty, (object)value);
		}
	}

	protected RegionPanel Root => _privateBackingFieldForProperty_Root;

	private CartesianGraphComponentManager GraphComponentManager
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_GraphComponentManager, null))
			{
				GraphComponentManager = new CartesianGraphComponentManager(this);
			}
			return _privateBackingFieldForProperty_GraphComponentManager;
		}
		set
		{
			if (!EqualityComparer<CartesianGraphComponentManager>.Default.Equals(_privateBackingFieldForProperty_GraphComponentManager, value))
			{
				_privateBackingFieldForProperty_GraphComponentManager = value;
			}
		}
	}

	protected QueryableGraphCartesianHelper QueryableGraphHelper
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_QueryableGraphHelper, null))
			{
				QueryableGraphHelper = new QueryableGraphCartesianHelper(this, (DefaultPipelineDataProcessor)DataProcessor);
			}
			return _privateBackingFieldForProperty_QueryableGraphHelper;
		}
		set
		{
			if (!EqualityComparer<QueryableGraphCartesianHelper>.Default.Equals(_privateBackingFieldForProperty_QueryableGraphHelper, value))
			{
				_privateBackingFieldForProperty_QueryableGraphHelper = value;
			}
		}
	}

	private RenderablePlotHitTestHelper PlotHitTestHelper
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_PlotHitTestHelper, null))
			{
				PlotHitTestHelper = new RenderablePlotHitTestHelper(this);
			}
			return _privateBackingFieldForProperty_PlotHitTestHelper;
		}
		set
		{
			if (!EqualityComparer<RenderablePlotHitTestHelper>.Default.Equals(_privateBackingFieldForProperty_PlotHitTestHelper, value))
			{
				_privateBackingFieldForProperty_PlotHitTestHelper = value;
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "OK")]
	public event EventHandler<EventArgs> OnInteractionFinished
	{
		add
		{
			_privateBackingFieldForEvent_OnInteractionFinished = (EventHandler<EventArgs>)Delegate.Combine(_privateBackingFieldForEvent_OnInteractionFinished, value);
		}
		remove
		{
			_privateBackingFieldForEvent_OnInteractionFinished = (EventHandler<EventArgs>)Delegate.Remove(_privateBackingFieldForEvent_OnInteractionFinished, value);
		}
	}

	public Graph()
		: this(CreateGraphDataProcessor())
	{
	}

	public Point GetPlotAreaPosition(MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return e.GetPosition((UIElement)(object)PlotArea);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "'Plot' type is appropriate")]
	public void ZoomToFit(Plot plot)
	{
		GuardPlot(plot);
		if (_relativePlotData.TryGetValue(plot.Index, out var value) && value.Size != 0)
		{
			Buffer<double> source = value[0];
			Buffer<double> source2 = value[1];
			double num = source.Where((double v) => !v.IsSpecialValue()).Min();
			double num2 = source.Where((double v) => !v.IsSpecialValue()).Max();
			double num3 = source2.Where((double v) => !v.IsSpecialValue()).Min();
			double num4 = source2.Where((double v) => !v.IsSpecialValue()).Max();
			GetAxisCore(plot, (Orientation)1).GetDataMapper(this).Transform(0.0 - num, num2 - num);
			GetAxisCore(plot, (Orientation)0).GetDataMapper(this).Transform(num3, num4 - num3);
		}
	}

	public virtual void ZoomToFit()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		List<IBuffer> list = new List<IBuffer>();
		LazyMap<IDataMapper, IList<IBuffer>> lazyMap = new LazyMap<IDataMapper, IList<IBuffer>>((IDataMapper _) => new List<IBuffer>());
		for (int num = 0; num < AllPlots.Count; num++)
		{
			IPlotObserver plot = AllPlots[num];
			IList<IBuffer> rawData = CartesianDataProcessor.GetRawData(num);
			list.AddRange(rawData);
			for (int num2 = 0; num2 < QueryableGraphHelper.CoordinateDimensionCount && num2 < rawData.Count; num2++)
			{
				IDataMapper dataMapper = GetAxisCore(plot, QueryableGraphHelper.CoordinateDimensions[num2]).GetDataMapper(this);
				IBuffer item = rawData[num2];
				lazyMap[dataMapper].Add(item);
			}
		}
		foreach (IDataMapper currentKey in lazyMap.CurrentKeys)
		{
			Type dataType = currentKey.DataType;
			IList<IBuffer> arg = lazyMap[currentKey];
			Func<IList<IBuffer>, IDataMapper, object> func = ZoomToFitHelperMaker.Make(dataType);
			func(arg, Proxy.Unwrap(currentKey));
		}
		list.DisposeAll();
	}

	public void Zoom(double relativeX, double relativeY, double relativeWidth, double relativeHeight)
	{
		_zoomPanStack.Push(new ZoomPanInfo(relativeX, relativeY, relativeWidth, relativeHeight));
		TransformAxes(relativeX, relativeY, relativeWidth, relativeHeight);
	}

	public void ZoomInOnPoint(Point screenPoint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Size plotAreaSize = GetPlotAreaSize();
		Zoom((screenPoint.X - plotAreaSize.Width / 4.0) / plotAreaSize.Width, (plotAreaSize.Height - screenPoint.Y - plotAreaSize.Height / 4.0) / plotAreaSize.Height, 1.0 / ZoomFactor, 1.0 / ZoomFactor);
	}

	public void ZoomOutOnPoint(Point screenPoint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Size plotAreaSize = GetPlotAreaSize();
		Zoom((0.0 - (plotAreaSize.Width - screenPoint.X)) / plotAreaSize.Width, 0.0 - screenPoint.Y / plotAreaSize.Height, ZoomFactor, ZoomFactor);
	}

	public void Pan(double xFactor, double yFactor)
	{
		_localZoomPan = new ZoomPanInfo(_localZoomPan.PanX + xFactor, _localZoomPan.PanY + yFactor, 1.0, 1.0);
		if (!_localZoomPan.IsIdentity() && _currentInteraction == null)
		{
			_zoomPanStack.Push(_localZoomPan);
			_localZoomPan = ZoomPanInfo.Identity;
		}
		TransformAxes(xFactor, yFactor, 1.0, 1.0);
	}

	public void UndoZoomPan()
	{
		ResetZoomPan(all: false);
	}

	public void ResetZoomPan()
	{
		ResetZoomPan(all: true);
	}

	public ICartesianAxis GetXAxisAt(Point point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return (ICartesianAxis)SearchAllAxesForScaleAtPoint(point, (Orientation)1);
	}

	public ICartesianAxis GetYAxisAt(Point point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return (ICartesianAxis)SearchAllAxesForScaleAtPoint(point, (Orientation)0);
	}

	private void RaiseInteractionFinished()
	{
		if (_privateBackingFieldForEvent_OnInteractionFinished != null)
		{
			_privateBackingFieldForEvent_OnInteractionFinished(this, EventArgs.Empty);
		}
	}

	protected override IScale SearchAllAxesForScaleAtPoint(Point point, Orientation? orientation)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<ICartesianAxis, AxisPresenterGroup> currentItem in AxisPresenterCache.CurrentItems)
		{
			ICartesianAxis key = currentItem.Key;
			if (!orientation.HasValue || orientation == (Orientation?)GetOrientationCore(key))
			{
				AxisPresenterGroup value = currentItem.Value;
				Point relativePosition = value.FarEdgeDefinition.Geometry.ScreenToRelative(point);
				Point relativePosition2 = value.NearEdgeDefinition.Geometry.ScreenToRelative(point);
				if (MathUtility.IsVisible(relativePosition) || MathUtility.IsVisible(relativePosition2))
				{
					return key;
				}
			}
		}
		return null;
	}

	protected override IEnumerable<IPlot> GetHitTestedPlotsWithRenderedInterpolation(IEnumerable<UIElement> hitTestResults, Point plotPoint)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PlotHitTestHelper.GetHitTestedPlotsWithRenderedInterpolation(hitTestResults, plotPoint);
	}

	protected override void PrepareForData(int plotIndex)
	{
		GraphComponentManager.GetOrCreatePlot(plotIndex);
	}

	protected override void OnPlotAreaChanged(PlotArea oldPlotArea, PlotArea newPlotArea)
	{
		base.OnPlotAreaChanged(oldPlotArea, newPlotArea);
		if (newPlotArea != null)
		{
			(newPlotArea as CartesianPlotArea).PhosphorColorRamp = PhosphorColorRamp;
			SetPlotAreaData(newPlotArea, _relativePlotData);
		}
	}

	internal override bool TryGetRelativeData(int plotIndex, out RelativeDataCollection data)
	{
		return _relativePlotData.TryGetValue(plotIndex, out data);
	}

	private Orientation? TryGetOrientation(IScale scale)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		int num = AllScales.IndexOf(scale);
		if (num >= 0)
		{
			return AllScales[num].AssertType<CartesianScaleObserver>(new string[0]).ActualOrientation;
		}
		ICartesianAxis result;
		return (!Proxy.TryUnwrapTo<ICartesianAxis>(scale, out result) || !GetDefaultAxisCore(result.Orientation).Equals(result)) ? ((Orientation?)null) : result.Orientation;
	}

	protected override Point DataToRelativeCore(IPlot plot, IList value)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return QueryableGraphHelper.DataToRelative(plot, value);
	}

	protected override double DataToRelativeCore(IScale axis, object value)
	{
		return QueryableGraphHelper.DataToRelative(axis, value);
	}

	protected override IList RelativeToDataCore(IPlot plot, Point relativePosition)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return QueryableGraphHelper.RelativeToData(plot, relativePosition);
	}

	protected override object RelativeToDataCore(IScale axis, double relativeValue)
	{
		return QueryableGraphHelper.RelativeToData(axis, relativeValue);
	}

	protected override PlotValue GetValueCore(IPlotObserver plot, int dataIndex)
	{
		return QueryableGraphHelper.GetValue(plot, dataIndex);
	}

	protected override IList<IBuffer> FindValuesCore(IPlot plot, IRange horizontalRange, IRange verticalRange, bool isInclusive)
	{
		return QueryableGraphHelper.FindValues(plot, horizontalRange, verticalRange, isInclusive);
	}

	protected override PlotValue FindNearestValueCore(IPlotObserver startingPlot, Point relativePosition, GraphQueryArgs args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return QueryableGraphHelper.FindNearestValue(startingPlot, relativePosition, args);
	}

	protected override IEnumerable<PlotValue> FindNearestValuesCore(IScale axis, double relativeValue, GraphQueryArgs args)
	{
		return QueryableGraphHelper.FindNearestValues(axis, relativeValue, args);
	}

	protected override Orientation GetOrientationCore(IScale axis)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return TryGetOrientation(axis).Value;
	}

	protected override bool ContainsAxisCore(IScale axis)
	{
		return TryGetOrientation(axis).HasValue;
	}

	protected override bool ContainsScaleCore(IScale scale)
	{
		if (!ContainsAxisCore(scale))
		{
			return base.ContainsScaleCore(scale);
		}
		return true;
	}

	protected override IEnumerable<IPlotObserver> GetPlotsCore(IScale axis)
	{
		return QueryableGraphHelper.GetPlots(axis);
	}

	protected override IScaleObserver GetDefaultAxisCore(Orientation orientation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GraphComponentManager.GetDefaultScaleObserver(orientation);
	}

	protected override IScaleObserver GetAxisCore(IPlot plot, Orientation orientation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Plot plot2 = Proxy.UnwrapTo<Plot>(plot);
		IScale item = (((int)orientation == 1) ? plot2.HorizontalScale : plot2.VerticalScale);
		return item.GetValueOrDefault(GraphComponentManager.GetOrCreateScaleObserver) ?? GetDefaultAxisCore(orientation);
	}

	protected override IPlotObserver GetDefaultPlotCore()
	{
		return GraphComponentManager.DefaultPlotObserver;
	}

	internal static DataProcessorBase CreateGraphDataProcessor()
	{
		return new DefaultPipelineDataProcessor(CoordinateSystemTrait.Cartesian);
	}

	private void InitializeInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += OnGraphLoaded;
		PlotAreaMouseLeftButtonDown += InternalPlotAreaMouseLeftButtonDown;
		PlotAreaMouseMove += InternalPlotAreaMouseMove;
		PlotAreaMouseLeftButtonUp += InternalPlotAreaMouseLeftButtonUp;
		PlotAreaMouseRightButtonUp += InternalPlotAreaMouseRightButtonUp;
		Plots.CollectionChanging += Plots_CollectionChanging;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeRoot(RegionPanel oldRoot, RegionPanel newRoot)
	{
		foreach (AxisPresenterGroup currentValue in AxisPresenterCache.CurrentValues)
		{
			currentValue.Move(oldRoot, newRoot);
		}
		_scrollBarInteractors = null;
		InitializeScrollBars();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "d", Justification = "Boilen generated signature")]
	private static object DefaultInteractionCoerce(DependencyObject d, object baseValue)
	{
		return (baseValue as GraphInteraction) ?? GraphInteraction.None;
	}

	private static bool DefaultPlotRenderersValidate(object value)
	{
		PlotRendererCollection plotRendererCollection = (PlotRendererCollection)value;
		if (plotRendererCollection != null)
		{
			return !plotRendererCollection.IsEmpty();
		}
		return false;
	}

	private void OnDefaultPlotRenderersChanged(PlotRendererCollection oldRenderers, PlotRendererCollection newRenderers)
	{
		GraphComponentManager.MonitorDefaultPlotRenderers(oldRenderers, newRenderers);
	}

	private void OnGraphLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (Orientation coordinateDimension in QueryableGraphHelper.CoordinateDimensions)
		{
			GraphComponentManager.GetDefaultScaleObserver(coordinateDimension);
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)Refresh);
	}

	private static string GetEdgeDefinitionName(Orientation orientation, RelativePosition position)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return position.ToString() + ((object)orientation).ToString();
	}

	private void UpdateAxisPresenters(ICartesianAxis axis, bool add)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		AxisPresenterGroup axisPresenterGroup;
		if (add)
		{
			axisPresenterGroup = AxisPresenterCache[axis];
			Orientation orientation = TryGetOrientation(axis) ?? axis.Orientation;
			axisPresenterGroup.NearEdgeDefinition.Parent = GetEdgeDefinitionName(orientation, RelativePosition.Near);
			axisPresenterGroup.FarEdgeDefinition.Parent = GetEdgeDefinitionName(orientation, RelativePosition.Far);
		}
		else if (AxisPresenterCache.TryRemoveCurrent(axis, out axisPresenterGroup))
		{
			axisPresenterGroup.Clean(Root);
		}
	}

	private static object ZoomToFitHelper<TData>(IList<IBuffer> plotData, IRangeDataMapper<TData> rangeDataMapper)
	{
		BufferCollection<TData> data = new BufferCollection<TData>(plotData.Cast<Buffer<TData>>());
		Range<TData> adjustedRange = RangeAdjuster.FitLoosely.GetAdjustedRange(data, rangeDataMapper);
		rangeDataMapper.Range = adjustedRange;
		return null;
	}

	private void TransformAxes(double panFactorX, double panFactorY, double zoomFactorX, double zoomFactorY)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		foreach (CartesianScaleObserver allScale in AllScales)
		{
			System.Windows.Controls.Orientation? actualOrientation = allScale.ActualOrientation;
			if ((int?)actualOrientation == 1)
			{
				IDataMapper dataMapper = allScale.GetDataMapper();
				dataMapper.Transform(panFactorX, zoomFactorX);
				continue;
			}
			System.Windows.Controls.Orientation? val = actualOrientation;
			if ((int)val.GetValueOrDefault() == 0 && val.HasValue)
			{
				IDataMapper dataMapper2 = allScale.GetDataMapper();
				dataMapper2.Transform(panFactorY, zoomFactorY);
			}
		}
	}

	private void ResetZoomPan(bool all)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 1.0;
		double num4 = 1.0;
		bool flag = false;
		ZoomPanInfo poppedVal;
		while ((!flag || all) && _zoomPanStack.TryPop(out poppedVal))
		{
			flag = true;
			num3 *= 1.0 / poppedVal.ZoomX;
			num4 *= 1.0 / poppedVal.ZoomY;
			num += poppedVal.PanX * num3;
			num2 += poppedVal.PanY * num4;
		}
		if (flag)
		{
			TransformAxes(0.0 - num, 0.0 - num2, num3, num4);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "These listeners won't keep anything alive that wouldn't be alive in the first place.")]
	private void InitializeScrollBars()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		if (_scrollBarInteractors != null || Root == null || (HorizontalScrollBarVisibility == GraphScrollBarVisibility.Hidden && VerticalScrollBarVisibility == GraphScrollBarVisibility.Hidden))
		{
			return;
		}
		Binding val = this.CreateBinding(ScrollBarStyleProperty);
		_scrollBarInteractors = new GraphScrollBarInteractor[QueryableGraphHelper.CoordinateDimensionCount];
		for (int i = 0; i < _scrollBarInteractors.Length; i++)
		{
			Orientation orientation = QueryableGraphHelper.CoordinateDimensions[i];
			ScrollBar val2 = new ScrollBar();
			val2.Orientation = (Orientation)1;
			ScrollBar val3 = val2;
			GraphScrollBarInteractor interactor = new GraphScrollBarInteractor(this, new GraphScrollBarAdapter(val3, orientation));
			_scrollBarInteractors[i] = interactor;
			((FrameworkElement)val3).SetBinding(FrameworkElement.StyleProperty, val);
			RegionPanel.SetRelativeWidth((UIElement)(object)val3, 1.0);
			val3.Scroll += (object o, ScrollEventArgs ev) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				interactor.ReceiveScrollEvent(ev.ScrollEventType, ev.NewValue);
			};
		}
		UpdateScrollBars();
	}

	private void UpdateScrollBars()
	{
		if (_scrollBarInteractors == null)
		{
			return;
		}
		for (int i = 0; i < _scrollBarInteractors.Length; i++)
		{
			GraphScrollBarInteractor graphScrollBarInteractor = _scrollBarInteractors[i];
			if (graphScrollBarInteractor.IsVisible)
			{
				Range<double> mappedDataRange = GetMappedDataRange(i);
				graphScrollBarInteractor.UpdateScrollBar(mappedDataRange);
			}
		}
	}

	private Range<double> GetMappedDataRange(int dimension)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (IPlotObserver allPlot in AllPlots)
		{
			IList<IBuffer> rawData = CartesianDataProcessor.GetRawData(allPlot.Index);
			if (rawData.Count > dimension)
			{
				IBuffer buffer = rawData[dimension];
				if (buffer.Size == 0)
				{
					continue;
				}
				Type dataType = buffer.DataType;
				Func<IBuffer, IDataMapper, Range<double>> func = _getMappedDataRangeHelperMaker.Make(dataType);
				IDataMapper dataMapper = GetAxisCore(allPlot, QueryableGraphHelper.CoordinateDimensions[dimension]).GetDataMapper(this);
				Range<double> range = func(buffer, dataMapper);
				if (!double.IsInfinity(range.Minimum))
				{
					num = Math.Min(num, range.Minimum);
				}
				if (!double.IsInfinity(range.Maximum))
				{
					num2 = Math.Max(num2, range.Maximum);
				}
			}
			rawData.DisposeAll();
		}
		if (!(num <= num2))
		{
			return default;
		}
		return new Range<double>(num, num2);
	}

	private static Range<double> GetMappedDataRangeHelper<TData>(Buffer<TData> buffer, IDataMapper<TData> mapper)
	{
		TraitQueryOptions query = TraitQueryOptions.CreateTrait<ExtremeSamplesTrait>();
		ExtremeSamplesTrait extremeSamplesTrait = buffer.Traits.GetTraits(query).Cast<ExtremeSamplesTrait>().First();
		TData value = buffer[extremeSamplesTrait.MinimumIndices.First()];
		TData value2 = buffer[extremeSamplesTrait.MaximumIndices.First()];
		double num = mapper.Map(value);
		double num2 = mapper.Map(value2);
		if (num2 < num)
		{
			double num3 = num2;
			num2 = num;
			num = num3;
		}
		return new Range<double>(num, num2);
	}

	void IGraphScrollBarInteractorTarget.AddBar(IGraphScrollBar bar, Orientation orientation, RelativePosition position)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (Root != null && bar.IsBarVisible)
		{
			UIElementHost item = (UIElementHost)(bar.Tag = bar.Tag.AssertTypeOrNull<UIElementHost>(new string[0]) ?? new UIElementHost((UIElement)(object)bar.Bar));
			string edgeDefinitionName = GetEdgeDefinitionName(orientation, position);
			RegionPanel.SetRegion((UIElement)(object)bar.Bar, edgeDefinitionName);
			Root.RegionChildren.Add(item);
		}
	}

	void IGraphScrollBarInteractorTarget.RemoveBar(IGraphScrollBar bar, Orientation orientation, RelativePosition position)
	{
		UIElementHost uIElementHost = bar.Tag.AssertTypeOrNull<UIElementHost>(new string[0]);
		if (uIElementHost != null && Root != null)
		{
			Root.RegionChildren.Remove(uIElementHost);
		}
	}

	private void OnHorizontalScrollBarVisibilityChanged(GraphScrollBarVisibility oldValue, GraphScrollBarVisibility newValue)
	{
		InitializeScrollBars();
		_scrollBarInteractors.IfNotNull((GraphScrollBarInteractor[] i) =>
		{
			i[0].ScrollBarVisibilityChanged(oldValue, newValue);
		});
	}

	private void OnVerticalScrollBarVisibilityChanged(GraphScrollBarVisibility oldValue, GraphScrollBarVisibility newValue)
	{
		InitializeScrollBars();
		_scrollBarInteractors.IfNotNull((GraphScrollBarInteractor[] i) =>
		{
			i[1].ScrollBarVisibilityChanged(oldValue, newValue);
		});
	}

	private void OnHorizontalScrollBarPositionChanged()
	{
		_scrollBarInteractors.IfNotNull((GraphScrollBarInteractor[] i) =>
		{
			i[0].ScrollBarPositionChanged(HorizontalScrollBarPosition);
		});
	}

	private void OnVerticalScrollBarPositionChanged()
	{
		_scrollBarInteractors.IfNotNull((GraphScrollBarInteractor[] i) =>
		{
			i[1].ScrollBarPositionChanged(VerticalScrollBarPosition);
		});
	}

	private void OnInteractionHistoryCountChanged()
	{
		_zoomPanStack.MaxItems = InteractionHistoryCount;
	}

	private GraphInteractionArgs GetGraphInteractionArgs(PlotAreaMouseAction mouseAction)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		if (_interationVisual == null)
		{
			Rectangle val = new Rectangle();
			((Shape)val).Fill = (Brush)new SolidColorBrush(Color.FromArgb((byte)220, (byte)200, (byte)200, (byte)40));
			((Shape)val).Stroke = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)0));
			_interationVisual = (FrameworkElement)(object)val;
		}
		return new GraphInteractionArgs(mouseAction, _interationVisual, GetPlotAreaSize(), _mouseDragStart, _mouseDragEnd, _mousePoint);
	}

	private void InternalPlotAreaMouseMove(object sender, MouseEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (_mouseLeftButtonPressed)
		{
			Graph graph = sender.AssertType<Graph>(new string[0]);
			PlotArea plotArea = graph.PlotArea;
			_mouseDragEnd = e.GetPosition((UIElement)(object)plotArea);
			GraphInteractionArgs graphInteractionArgs = GetGraphInteractionArgs(PlotAreaMouseAction.Move);
			_currentInteraction = _currentInteraction ?? DefaultInteraction;
			if (_currentInteraction.Trigger.HasFlag(GraphInteractionTrigger.MouseMove))
			{
				_currentInteraction.Execute(this, graphInteractionArgs);
			}
			_mousePoint = _mouseDragEnd;
		}
	}

	internal virtual void InternalPlotAreaMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Graph graph = sender.AssertType<Graph>(new string[0]);
		PlotArea plotArea = graph.PlotArea;
		((UIElement)plotArea).CaptureMouse();
		_mouseDragStart = ((MouseEventArgs)e).GetPosition((UIElement)(object)plotArea);
		_mouseDragEnd = _mouseDragStart;
		_mousePoint = _mouseDragStart;
		_mouseLeftButtonPressed = true;
		_currentInteraction = GraphInteractions.FirstOrDefault((GraphInteraction gi) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return gi.AcceptsModifier(Keyboard.Modifiers);
		}) ?? DefaultInteraction;
		if (_currentInteraction.Trigger.HasFlag(GraphInteractionTrigger.MouseDown))
		{
			GraphInteractionArgs graphInteractionArgs = GetGraphInteractionArgs(PlotAreaMouseAction.Click);
			_currentInteraction.Execute(this, graphInteractionArgs);
		}
	}

	private void InternalPlotAreaMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (_zoomPanStack.Count > 0)
		{
			UndoZoomPan();
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Windows.Rect", Justification = "TODO")]
	private void InternalPlotAreaMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		new Rect(_mouseDragStart, _mouseDragEnd);
		Graph graph = sender.AssertType<Graph>(new string[0]);
		PlotArea plotArea = graph.PlotArea;
		((UIElement)plotArea).ReleaseMouseCapture();
		_mouseLeftButtonPressed = false;
		GraphInteractionArgs graphInteractionArgs = GetGraphInteractionArgs(PlotAreaMouseAction.None);
		_mouseDragStart = _mouseDragEnd;
		_currentInteraction = _currentInteraction ?? DefaultInteraction;
		if (_currentInteraction.Trigger.HasFlag(GraphInteractionTrigger.MouseUp))
		{
			_currentInteraction.Execute(this, graphInteractionArgs);
		}
		if (!_localZoomPan.IsIdentity())
		{
			_zoomPanStack.Push(_localZoomPan);
			_localZoomPan = ZoomPanInfo.Identity;
		}
		RaiseInteractionFinished();
		_currentInteraction = null;
	}

	private void Plots_CollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		if (e.NewItems.Count > 0)
		{
			foreach (object newItem in e.NewItems)
			{
				((FrameworkElement)(object)this).AddLogicalChild(newItem);
			}
		}
		if (e.OldItems.Count <= 0)
		{
			return;
		}
		foreach (object oldItem in e.OldItems)
		{
			((FrameworkElement)(object)this).RemoveLogicalChild(oldItem);
		}
	}

	private void OnPhosphorColorRampChanged()
	{
		if (PlotArea != null)
		{
			(PlotArea as CartesianPlotArea).PhosphorColorRamp = PhosphorColorRamp;
		}
	}

	private void CacheData(int plotIndex, RelativeDataCollection data)
	{
		if (_relativePlotData.TryGetValue(plotIndex, out var value) && !object.ReferenceEquals(value, data))
		{
			value.DisposeAll();
		}
		_relativePlotData[plotIndex] = data ?? RelativeDataCollection.Empty;
	}

	private void SetPlotAreaData(PlotArea plotArea, IDictionary<int, RelativeDataCollection> data)
	{
		foreach (int key in data.Keys)
		{
			Plot plot = GraphComponentManager.GetPlot(key);
			RelativeDataCollection relativeDataCollection = data[key];
			relativeDataCollection = ((relativeDataCollection.Size != 0) ? new RelativeDataCollection(relativeDataCollection.Select((Buffer<double> d) => d.GetReadable())) : null);
			plotArea.SetData(key, plot, relativeDataCollection);
		}
		plotArea.RenderData();
	}

	void IDefaultDataProcessorTarget.UpdatePlotScales(int plotIndex, IList<IScale> scales)
	{
		GraphComponentManager.UpdatePlotScales(plotIndex, scales);
	}

	void IDefaultDataProcessorTarget.ReceiveData(IDictionary<int, RelativeDataCollection> data)
	{
		foreach (int key in data.Keys)
		{
			CacheData(key, data[key]);
		}
		PlotArea plotArea = PlotArea;
		if (plotArea != null)
		{
			SetPlotAreaData(plotArea, data);
			UpdateScrollBars();
		}
		DataProcessedEventArgs e = new DataProcessedEventArgs(data.Keys);
		OnDataProcessed(e);
	}

	void IGraphComponentManagerTarget.InvalidatePipeline()
	{
		if (DataProcessor.Invalidate())
		{
			ScheduleUpdate(Refresh, 2);
		}
	}

	void IGraphComponentManagerTarget.InvalidateVisuals(IEnumerable<int> plotIndices)
	{
		PlotArea plotArea = PlotArea;
		if (plotArea != null && plotArea.ActualRenderMode != RenderMode.Raster)
		{
			plotIndices.ForEach(plotArea.ClearData);
			InvalidatePlots();
		}
	}

	void IGraphComponentManagerTarget.OnPlotVisualChange(int plotIndex)
	{
		if (_pendingOperation.InvalidatedPlots.Add(plotIndex))
		{
			ScheduleUpdate(ReprocessInvalidatedPlots, 1);
		}
	}

	void IGraphComponentManagerTarget.OnScaleDataChange(IScale scale)
	{
		_ = from r in AllPlots
			where ShouldInvalidate(r, scale)
			select r.Index;
		InvalidatePlots();
	}

	void IGraphComponentManagerTarget.OnScaleVisualChange(IScale scale, bool add)
	{
		if (Proxy.TryUnwrapTo<ICartesianAxis>(scale, out var result))
		{
			UpdateAxisPresenters(result, add);
		}
	}

	private bool ShouldInvalidate(IPlotObserver plotObserver, IScale scale)
	{
		RelativeDataCollection value;
		if (scale == null || plotObserver.Scales.Contains(scale))
		{
			return _relativePlotData.TryGetValue(plotObserver.Index, out value);
		}
		return false;
	}

	private void InvalidatePlots()
	{
		_pendingOperation.InvalidatedPlots.Clear();
		_pendingOperation.InvalidatedPlots.AddRange(Enumerable.Range(0, AllPlots.Count));
		if (_pendingOperation.InvalidatedPlots.Count > 0)
		{
			ScheduleUpdate(RedrawInvalidatedPlots, 0);
		}
	}

	private void ReprocessInvalidatedPlots()
	{
		ReprocessData(_pendingOperation.InvalidatedPlots);
	}

	private void RedrawInvalidatedPlots()
	{
		RemapData(_pendingOperation.InvalidatedPlots);
	}

	internal virtual void ScheduleUpdate(Action update, int priority)
	{
		Action action = _pendingOperation.ChangeUpdateAction(update, priority);
		if (action != null)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke(action);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	static Graph()
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected Obj, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected Obj, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected Obj, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Expected Obj, but got Unknown
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected Obj, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected Obj, but got Unknown
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Expected Obj, but got Unknown
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Expected Obj, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Expected Obj, but got Unknown
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected Obj, but got Unknown
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Expected Obj, but got Unknown
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected Obj, but got Unknown
		ZoomToFitHelperMaker = GenericMemberUtility.CreateMethodMaker<IList<IBuffer>, IDataMapper, object>(new Expression<Func<object>>[1]
		{
			() => ZoomToFitHelper<double>(null, null)
		});
		_getMappedDataRangeHelperMaker = GenericMemberUtility.CreateMethodMaker<IBuffer, IDataMapper, Range<double>>(new Expression<Func<Range<double>>>[1]
		{
			() => GetMappedDataRangeHelper<double>(null, null)
		});
		ZoomFactorProperty = DependencyProperty.Register("ZoomFactor", typeof(double), typeof(Graph), new PropertyMetadata((object)2.0));
		PhosphorModeProperty = DependencyProperty.RegisterAttached("PhosphorMode", typeof(GraphPhosphorMode), typeof(Graph), new PropertyMetadata((object)GraphPhosphorMode.None));
		ScrollBarStyleProperty = DependencyProperty.Register("ScrollBarStyle", typeof(Style), typeof(Graph), new PropertyMetadata((object)null));
		DefaultInteractionProperty = DependencyProperty.Register("DefaultInteraction", typeof(GraphInteraction), typeof(Graph), new PropertyMetadata((object)GraphInteraction.None, (PropertyChangedCallback)DefaultInteractionChangedShim));
		InteractionHistoryCountProperty = DependencyProperty.Register("InteractionHistoryCount", typeof(int), typeof(Graph), new PropertyMetadata((object)200, (PropertyChangedCallback)InteractionHistoryCountChangedShim));
		DefaultPlotRenderersProperty = DependencyProperty.Register("DefaultPlotRenderers", typeof(PlotRendererCollection), typeof(Graph), new PropertyMetadata((object)LayeredGraph.CreateDefaultPlotRendererCollection().SafeFreeze(), (PropertyChangedCallback)DefaultPlotRenderersChangedShim));
		TargetLocationProperty = DependencyProperty.RegisterAttached("TargetLocation", typeof(RelativeLocation), typeof(Graph), new PropertyMetadata((object)RelativeLocation.None, (PropertyChangedCallback)TargetLocationChangedShim));
		PhosphorColorRampProperty = DependencyProperty.Register("PhosphorColorRamp", typeof(ColorRamp), typeof(Graph), new PropertyMetadata((object)null, (PropertyChangedCallback)PhosphorColorRampChangedShim));
		HorizontalScrollBarPositionProperty = DependencyProperty.Register("HorizontalScrollBarPosition", typeof(RelativePosition), typeof(Graph), new PropertyMetadata((object)RelativePosition.Near, (PropertyChangedCallback)HorizontalScrollBarPositionChangedShim));
		VerticalScrollBarPositionProperty = DependencyProperty.Register("VerticalScrollBarPosition", typeof(RelativePosition), typeof(Graph), new PropertyMetadata((object)RelativePosition.Far, (PropertyChangedCallback)VerticalScrollBarPositionChangedShim));
		HorizontalScrollBarVisibilityProperty = DependencyProperty.Register("HorizontalScrollBarVisibility", typeof(GraphScrollBarVisibility), typeof(Graph), new PropertyMetadata((object)GraphScrollBarVisibility.Hidden, (PropertyChangedCallback)HorizontalScrollBarVisibilityChangedShim));
		VerticalScrollBarVisibilityProperty = DependencyProperty.Register("VerticalScrollBarVisibility", typeof(GraphScrollBarVisibility), typeof(Graph), new PropertyMetadata((object)GraphScrollBarVisibility.Hidden, (PropertyChangedCallback)VerticalScrollBarVisibilityChangedShim));
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	protected Graph(DataProcessorBase dataProcessor)
		: base(dataProcessor)
	{
		_privateBackingFieldForProperty_GraphInteractions = new GraphInteractionCollection();
		base.DefaultStyleKey = typeof(Graph);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		RegionPanel root = Root;
		_privateBackingFieldForProperty_Root = base.GetTemplateChild("PART_Root") as RegionPanel;
		InitializeRoot(root, Root);
	}

	private static void DefaultInteractionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Graph graph = (Graph)(object)d;
		object newValue = e.NewValue;
		object obj = DefaultInteractionCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)graph).SetValue(DefaultInteractionProperty, obj);
		}
	}

	private static void InteractionHistoryCountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Graph graph = (Graph)(object)d;
		object newValue = e.NewValue;
		object obj = DependencyPropertyCallbacks.CoerceNonNegative<int>(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)graph).SetValue(InteractionHistoryCountProperty, obj);
		}
		else
		{
			graph.OnInteractionHistoryCountChanged();
		}
	}

	private static void DefaultPlotRenderersChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Graph graph = (Graph)(object)d;
		if (!graph._privateBackingFieldForProperty_DefaultPlotRenderers_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DefaultPlotRenderersValidate(newValue))
			{
				graph._privateBackingFieldForProperty_DefaultPlotRenderers_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)graph).SetValue(DefaultPlotRenderersProperty, e.OldValue);
				graph._privateBackingFieldForProperty_DefaultPlotRenderers_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'DefaultPlotRenderers'.", newValue);
			}
			object objA = ((DependencyObject)graph).ReadLocalValue(DefaultPlotRenderersProperty);
			if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
			{
				e.NewValue.SafeFreeze();
			}
			e.OldValue.SafeSubpropertyChanged(graph.DefaultPlotRenderersSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(graph.DefaultPlotRenderersSubpropertyChanged_SL, subscribe: true);
			graph.OnDefaultPlotRenderersChanged((PlotRendererCollection)e.OldValue, (PlotRendererCollection)e.NewValue);
		}
	}

	private void DefaultPlotRenderersSubpropertyChanged_SL(object sender, EventArgs e)
	{
		PlotRendererCollection defaultPlotRenderers = DefaultPlotRenderers;
		OnDefaultPlotRenderersChanged(defaultPlotRenderers, defaultPlotRenderers);
	}

	private static void PhosphorColorRampChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Graph graph = (Graph)(object)d;
		object objA = ((DependencyObject)graph).ReadLocalValue(PhosphorColorRampProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(graph.PhosphorColorRampSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(graph.PhosphorColorRampSubpropertyChanged_SL, subscribe: true);
		graph.OnPhosphorColorRampChanged();
	}

	private void PhosphorColorRampSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnPhosphorColorRampChanged();
	}

	private static void HorizontalScrollBarPositionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Graph graph = (Graph)(object)d;
		graph.OnHorizontalScrollBarPositionChanged();
	}

	private static void VerticalScrollBarPositionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Graph graph = (Graph)(object)d;
		graph.OnVerticalScrollBarPositionChanged();
	}

	private static void HorizontalScrollBarVisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Graph graph = (Graph)(object)d;
		graph.OnHorizontalScrollBarVisibilityChanged((GraphScrollBarVisibility)e.OldValue, (GraphScrollBarVisibility)e.NewValue);
	}

	private static void VerticalScrollBarVisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Graph graph = (Graph)(object)d;
		graph.OnVerticalScrollBarVisibilityChanged((GraphScrollBarVisibility)e.OldValue, (GraphScrollBarVisibility)e.NewValue);
	}

	public static RelativeLocation GetTargetLocation(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (RelativeLocation)((DependencyObject)element).GetValue(TargetLocationProperty);
	}

	public static void SetTargetLocation(ScalePresenter element, RelativeLocation value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(TargetLocationProperty, (object)value);
	}

	public static GraphPhosphorMode GetPhosphorMode(SolidColorBrush element)
	{
		element.GuardParam<SolidColorBrush>("element").NotNull();
		return (GraphPhosphorMode)((DependencyObject)element).GetValue(PhosphorModeProperty);
	}

	public static void SetPhosphorMode(SolidColorBrush element, GraphPhosphorMode value)
	{
		element.GuardParam<SolidColorBrush>("element").NotNull();
		((DependencyObject)element).SetValue(PhosphorModeProperty, (object)value);
	}

	private static void TargetLocationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		object newValue = e.NewValue;
		if (!DependencyPropertyCallbacks.IsValidEnum<RelativeLocation>(newValue))
		{
			d.SetValue(TargetLocationProperty, e.OldValue);
			newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'TargetLocation'.", newValue);
		}
	}
}
