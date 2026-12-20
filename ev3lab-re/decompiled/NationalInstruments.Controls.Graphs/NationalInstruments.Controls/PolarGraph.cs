using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_NearHorizontalRadiusDefinition", Type = typeof(EdgeDefinition))]
[TemplatePart(Name = "PART_FarHorizontalRadiusDefinition", Type = typeof(EdgeDefinition))]
[TemplatePart(Name = "PART_FarVerticalRadiusDefinition", Type = typeof(EdgeDefinition))]
[TemplatePart(Name = "PART_PolarContentDefinition", Type = typeof(ContentDefinition))]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
[TemplatePart(Name = "PART_NearVerticalRadiusDefinition", Type = typeof(EdgeDefinition))]
public class PolarGraph : LayeredGraph, IDefaultDataProcessorTarget, IGraphComponentManagerTarget, IRenderableGraph, IQueryableGraph, IGraphBase
{
	private readonly Dictionary<int, RelativeDataCollection> _relativePlotData = new Dictionary<int, RelativeDataCollection>();

	private readonly ScopedFlag _updatingAxes = new ScopedFlag("Polar Graph Updating Axes");

	public static readonly DependencyProperty RadiusAxisProperty;

	public static readonly DependencyProperty AngularAxisProperty;

	public static readonly DependencyProperty DefaultPlotRenderersProperty;

	private EdgeDefinition _privateBackingFieldForProperty_FarHorizontalRadiusDefinition;

	private EdgeDefinition _privateBackingFieldForProperty_NearHorizontalRadiusDefinition;

	private EdgeDefinition _privateBackingFieldForProperty_NearVerticalRadiusDefinition;

	private EdgeDefinition _privateBackingFieldForProperty_FarVerticalRadiusDefinition;

	private ContentDefinition _privateBackingFieldForProperty_PolarContentDefinition;

	private PolarGraphComponentManager _privateBackingFieldForProperty_GraphComponentManager;

	private QueryableGraphPolarHelper _privateBackingFieldForProperty_QueryableGraphHelper;

	private RenderablePlotHitTestHelper _privateBackingFieldForProperty_PlotHitTestHelper;

	private bool _privateBackingFieldForProperty_DefaultPlotRenderers_RevertingDependencyPropertyChange_SL;

	public PolarPlotCollection Plots => GraphComponentManager.PolarPlots;

	public override PlotObserverCollection AllPlots => GraphComponentManager.AllPlots;

	public override ScaleObserverCollection AllScales => GraphComponentManager.AllScales;

	public bool IsInputPlotsProcessor => false;

	[Category("Graph")]
	public PolarRadiusAxis RadiusAxis
	{
		get
		{
			return (PolarRadiusAxis)((DependencyObject)this).GetValue(RadiusAxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RadiusAxisProperty, (object)value);
		}
	}

	[Category("Graph")]
	public PolarAngularAxis AngularAxis
	{
		get
		{
			return (PolarAngularAxis)((DependencyObject)this).GetValue(AngularAxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AngularAxisProperty, (object)value);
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

	private EdgeDefinition FarHorizontalRadiusDefinition => _privateBackingFieldForProperty_FarHorizontalRadiusDefinition;

	private EdgeDefinition NearHorizontalRadiusDefinition => _privateBackingFieldForProperty_NearHorizontalRadiusDefinition;

	private EdgeDefinition NearVerticalRadiusDefinition => _privateBackingFieldForProperty_NearVerticalRadiusDefinition;

	private EdgeDefinition FarVerticalRadiusDefinition => _privateBackingFieldForProperty_FarVerticalRadiusDefinition;

	private ContentDefinition PolarContentDefinition => _privateBackingFieldForProperty_PolarContentDefinition;

	private PolarGraphComponentManager GraphComponentManager
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_GraphComponentManager, null))
			{
				GraphComponentManager = new PolarGraphComponentManager(this);
			}
			return _privateBackingFieldForProperty_GraphComponentManager;
		}
		set
		{
			if (!EqualityComparer<PolarGraphComponentManager>.Default.Equals(_privateBackingFieldForProperty_GraphComponentManager, value))
			{
				_privateBackingFieldForProperty_GraphComponentManager = value;
			}
		}
	}

	private QueryableGraphPolarHelper QueryableGraphHelper
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_QueryableGraphHelper, null))
			{
				QueryableGraphHelper = new QueryableGraphPolarHelper(this, (DefaultPipelineDataProcessor)DataProcessor);
			}
			return _privateBackingFieldForProperty_QueryableGraphHelper;
		}
		set
		{
			if (!EqualityComparer<QueryableGraphPolarHelper>.Default.Equals(_privateBackingFieldForProperty_QueryableGraphHelper, value))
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

	public PolarGraph()
		: this(CreateGraphDataProcessor())
	{
	}

	private void InitializeInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += OnGraphLoaded;
		Plots.CollectionChanging += Plots_CollectionChanging;
	}

	private static DataProcessorBase CreateGraphDataProcessor()
	{
		return new DefaultPipelineDataProcessor(CoordinateSystemTrait.Polar);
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

	protected override void OnPlotAreaChanged(PlotArea oldPlotArea, PlotArea newPlotArea)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		base.OnPlotAreaChanged(oldPlotArea, newPlotArea);
		if (oldPlotArea != null)
		{
			((FrameworkElement)oldPlotArea).SizeChanged -= OnPlotAreaSizeChanged;
		}
		if (newPlotArea == null)
		{
			return;
		}
		((FrameworkElement)newPlotArea).SizeChanged += OnPlotAreaSizeChanged;
		foreach (int key in _relativePlotData.Keys)
		{
			PolarPlot plot = GraphComponentManager.GetPlot(key);
			newPlotArea.SetData(key, plot, _relativePlotData[key]);
		}
		RenderData();
	}

	private void OnPlotAreaSizeChanged(object sender, SizeChangedEventArgs args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		Size newSize = args.NewSize;
		Size previousSize = args.PreviousSize;
		if (previousSize.Width != newSize.Width)
		{
			Rect screenLayoutBounds = PolarContentDefinition.Geometry.GetScreenLayoutBounds();
			double num = (screenLayoutBounds.Width - newSize.Width) / 2.0;
			((FrameworkElement)FarHorizontalRadiusDefinition).Margin = new Thickness(num, 0.0, num, 0.0);
			((FrameworkElement)NearHorizontalRadiusDefinition).Margin = new Thickness(num, 0.0, num, 0.0);
		}
		if (previousSize.Height != newSize.Height)
		{
			Rect screenLayoutBounds2 = PolarContentDefinition.Geometry.GetScreenLayoutBounds();
			double num2 = (screenLayoutBounds2.Height - newSize.Height) / 2.0;
			((FrameworkElement)FarVerticalRadiusDefinition).Margin = new Thickness(num2, 0.0, num2, 0.0);
			((FrameworkElement)NearVerticalRadiusDefinition).Margin = new Thickness(num2, 0.0, num2, 0.0);
		}
	}

	private static void OnAxisChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarGraph polarGraph = d.AssertType<PolarGraph>(new string[0]);
		IScale scale = e.OldValue.AssertTypeOrNull<IScale>(new string[0]);
		IScale scale2 = e.NewValue.AssertTypeOrNull<IScale>(new string[0]);
		if (!object.ReferenceEquals(scale, scale2))
		{
			polarGraph.UpdateAxes(scale, add: false);
			polarGraph.UpdateAxes(scale2, add: true);
		}
	}

	private void RefreshData()
	{
		if (_relativePlotData.Count > 0)
		{
			int[] plotIndices = _relativePlotData.Keys.Where((int i) => _relativePlotData[i] != null).ToArray();
			RemapData(plotIndices);
		}
	}

	void IGraphComponentManagerTarget.InvalidatePipeline()
	{
		if (DataProcessor.Invalidate())
		{
			Refresh();
		}
	}

	void IGraphComponentManagerTarget.InvalidateVisuals(IEnumerable<int> plotIndices)
	{
		PlotArea plotArea = PlotArea;
		if (plotArea != null && plotArea.ActualRenderMode != RenderMode.Raster)
		{
			int[] array = plotIndices.ToArray();
			array.ForEach(plotArea.ClearData);
			RemapData(array);
		}
	}

	void IGraphComponentManagerTarget.OnPlotVisualChange(int plotIndex)
	{
		if (_relativePlotData.ContainsKey(plotIndex))
		{
			ReprocessData(new int[1] { plotIndex });
		}
	}

	void IGraphComponentManagerTarget.OnScaleDataChange(IScale scale)
	{
		int[] plotIndices = (from r in AllPlots
			where ShouldInvalidate(r)
			select r.Index).ToArray();
		RemapData(plotIndices);
	}

	void IGraphComponentManagerTarget.OnScaleVisualChange(IScale scale, bool add)
	{
		if (!_updatingAxes.IsSet && Proxy.TryUnwrapTo<IScale>(scale, out var result) && !object.ReferenceEquals(result, AngularAxis) && !object.ReferenceEquals(result, RadiusAxis))
		{
			UpdateAxes(result, add);
		}
	}

	private void UpdateAxes(IScale axis, bool add)
	{
		using (_updatingAxes.SetFlag())
		{
			NotifyingCollection<IScale> polarAxes = GraphComponentManager.PolarAxes;
			if (!add)
			{
				polarAxes.Remove(axis);
			}
			else if (!polarAxes.Contains(axis))
			{
				polarAxes.Add(axis);
			}
		}
	}

	private bool ShouldInvalidate(IPlotObserver plotObserver)
	{
		if (_relativePlotData.TryGetValue(plotObserver.Index, out var value))
		{
			return value.Size > 0;
		}
		return false;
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
			foreach (int key2 in data.Keys)
			{
				PolarPlot plot = GraphComponentManager.GetPlot(key2);
				plotArea.SetData(key2, plot, data[key2]);
			}
			plotArea.RenderData();
		}
		DataProcessedEventArgs e = new DataProcessedEventArgs(data.Keys);
		OnDataProcessed(e);
	}

	private void CacheData(int plotIndex, RelativeDataCollection data)
	{
		if (_relativePlotData.TryGetValue(plotIndex, out var value) && !object.ReferenceEquals(value, data))
		{
			value.DisposeAll();
		}
		if (data == null)
		{
			_relativePlotData.Remove(plotIndex);
			if (PlotArea != null)
			{
				PlotArea.SetData(plotIndex, GraphComponentManager.GetPlot(plotIndex), data);
			}
		}
		else
		{
			_relativePlotData[plotIndex] = data;
		}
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

	protected override IEnumerable<IPlot> GetHitTestedPlotsWithRenderedInterpolation(IEnumerable<UIElement> hitTestResults, Point plotPoint)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PlotHitTestHelper.GetHitTestedPlotsWithRenderedInterpolation(hitTestResults, plotPoint);
	}

	protected override void PrepareForData(int plotIndex)
	{
		GraphComponentManager.GetOrCreatePlot(plotIndex);
	}

	public void Zoom(double relativeRadiusFactor)
	{
		GetAxisCore(GetDefaultPlotCore(), (Orientation)1).AssertType<PolarRadiusAxis>(new string[0]).Radius *= relativeRadiusFactor;
	}

	internal override bool TryGetRelativeData(int plotIndex, out RelativeDataCollection data)
	{
		return _relativePlotData.TryGetValue(plotIndex, out data);
	}

	protected override bool ContainsAxisCore(IScale axis)
	{
		return ContainsScaleCore(axis);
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
		IScale scale = Proxy.Unwrap(axis);
		if (scale is PolarAngularAxis)
		{
			return (Orientation)1;
		}
		return (Orientation)0;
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetDefaultAxisCore(orientation);
	}

	protected override IPlotObserver GetDefaultPlotCore()
	{
		return GraphComponentManager.DefaultPlotObserver;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PolarGraph()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		RadiusAxisProperty = DependencyProperty.Register("RadiusAxis", typeof(PolarRadiusAxis), typeof(PolarGraph), new PropertyMetadata((object)null, (PropertyChangedCallback)RadiusAxisChangedShim));
		AngularAxisProperty = DependencyProperty.Register("AngularAxis", typeof(PolarAngularAxis), typeof(PolarGraph), new PropertyMetadata((object)null, (PropertyChangedCallback)AngularAxisChangedShim));
		DefaultPlotRenderersProperty = DependencyProperty.Register("DefaultPlotRenderers", typeof(PlotRendererCollection), typeof(PolarGraph), new PropertyMetadata((object)LayeredGraph.CreateDefaultPlotRendererCollection().SafeFreeze(), (PropertyChangedCallback)DefaultPlotRenderersChangedShim));
	}

	protected PolarGraph(DataProcessorBase dataProcessor)
		: base(dataProcessor)
	{
		base.DefaultStyleKey = typeof(PolarGraph);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = FarHorizontalRadiusDefinition;
		_privateBackingFieldForProperty_FarHorizontalRadiusDefinition = base.GetTemplateChild("PART_FarHorizontalRadiusDefinition") as EdgeDefinition;
		_ = NearHorizontalRadiusDefinition;
		_privateBackingFieldForProperty_NearHorizontalRadiusDefinition = base.GetTemplateChild("PART_NearHorizontalRadiusDefinition") as EdgeDefinition;
		_ = NearVerticalRadiusDefinition;
		_privateBackingFieldForProperty_NearVerticalRadiusDefinition = base.GetTemplateChild("PART_NearVerticalRadiusDefinition") as EdgeDefinition;
		_ = FarVerticalRadiusDefinition;
		_privateBackingFieldForProperty_FarVerticalRadiusDefinition = base.GetTemplateChild("PART_FarVerticalRadiusDefinition") as EdgeDefinition;
		_ = PolarContentDefinition;
		_privateBackingFieldForProperty_PolarContentDefinition = base.GetTemplateChild("PART_PolarContentDefinition") as ContentDefinition;
	}

	private static void RadiusAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PolarGraph polarGraph = (PolarGraph)(object)d;
		object objA = ((DependencyObject)polarGraph).ReadLocalValue(RadiusAxisProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		OnAxisChanged((DependencyObject)(object)polarGraph, e);
	}

	private static void AngularAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PolarGraph polarGraph = (PolarGraph)(object)d;
		object objA = ((DependencyObject)polarGraph).ReadLocalValue(AngularAxisProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		OnAxisChanged((DependencyObject)(object)polarGraph, e);
	}

	private static void DefaultPlotRenderersChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarGraph polarGraph = (PolarGraph)(object)d;
		if (!polarGraph._privateBackingFieldForProperty_DefaultPlotRenderers_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DefaultPlotRenderersValidate(newValue))
			{
				polarGraph._privateBackingFieldForProperty_DefaultPlotRenderers_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarGraph).SetValue(DefaultPlotRenderersProperty, e.OldValue);
				polarGraph._privateBackingFieldForProperty_DefaultPlotRenderers_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'DefaultPlotRenderers'.", newValue);
			}
			object objA = ((DependencyObject)polarGraph).ReadLocalValue(DefaultPlotRenderersProperty);
			if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
			{
				e.NewValue.SafeFreeze();
			}
			e.OldValue.SafeSubpropertyChanged(polarGraph.DefaultPlotRenderersSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(polarGraph.DefaultPlotRenderersSubpropertyChanged_SL, subscribe: true);
			polarGraph.OnDefaultPlotRenderersChanged((PlotRendererCollection)e.OldValue, (PlotRendererCollection)e.NewValue);
		}
	}

	private void DefaultPlotRenderersSubpropertyChanged_SL(object sender, EventArgs e)
	{
		PlotRendererCollection defaultPlotRenderers = DefaultPlotRenderers;
		OnDefaultPlotRenderersChanged(defaultPlotRenderers, defaultPlotRenderers);
	}
}
