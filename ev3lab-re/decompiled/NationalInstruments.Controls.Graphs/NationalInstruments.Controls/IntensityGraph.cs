using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class IntensityGraph : LayeredGraph, IDefaultDataProcessorTarget, IGraphComponentManagerTarget, IRenderableGraph, IQueryableGraph, IGraphBase
{
	private static readonly DataProcessedEventArgs _dataProcessedArgs;

	private readonly ScopedFlag _updatingAxes = new ScopedFlag("Intensity Graph Updating Axes");

	private RelativeDataCollection _relativePlotData;

	public static readonly DependencyProperty HorizontalAxisProperty;

	public static readonly DependencyProperty VerticalAxisProperty;

	public static readonly DependencyProperty ColorDataScaleProperty;

	public static readonly DependencyProperty ColorScaleVisibilityProperty;

	public static readonly DependencyProperty DefaultHorizontalIntervalProperty;

	public static readonly DependencyProperty DefaultVerticalIntervalProperty;

	private IntensityPlotRenderer _privateBackingFieldForProperty_IntensityRenderer;

	private IntensityGraphComponentManager _privateBackingFieldForProperty_GraphComponentManager;

	private QueryableGraphCartesianHelper _privateBackingFieldForProperty_QueryableGraphHelper;

	private RenderablePlotHitTestHelper _privateBackingFieldForProperty_PlotHitTestHelper;

	private DefaultPipelineDataProcessor CartesianDataProcessor => DataProcessor.AssertType<DefaultPipelineDataProcessor>(new string[0]);

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Member not supported.")]
	PlotRendererCollection IRenderableGraph.DefaultPlotRenderers
	{
		get
		{
			PlotRendererCollection plotRendererCollection = new PlotRendererCollection();
			plotRendererCollection.Add(new IntensityPlotRenderer());
			return plotRendererCollection.SafeFreeze();
		}
		set
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	public override PlotObserverCollection AllPlots => GraphComponentManager.AllPlots;

	public override ScaleObserverCollection AllScales => GraphComponentManager.AllScales;

	public bool IsInputPlotsProcessor => false;

	[Category("Graph")]
	public ICartesianAxis HorizontalAxis
	{
		get
		{
			return (ICartesianAxis)((DependencyObject)this).GetValue(HorizontalAxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HorizontalAxisProperty, (object)value);
		}
	}

	[Category("Graph")]
	public ICartesianAxis VerticalAxis
	{
		get
		{
			return (ICartesianAxis)((DependencyObject)this).GetValue(VerticalAxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalAxisProperty, (object)value);
		}
	}

	[Category("Graph")]
	public ColorDataScale ColorDataScale
	{
		get
		{
			return (ColorDataScale)((DependencyObject)this).GetValue(ColorDataScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColorDataScaleProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Visibility ColorScaleVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ColorScaleVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ColorScaleVisibilityProperty, (object)value);
		}
	}

	[Category("Graph")]
	public object DefaultHorizontalInterval
	{
		get
		{
			return ((DependencyObject)this).GetValue(DefaultHorizontalIntervalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefaultHorizontalIntervalProperty, value);
		}
	}

	[Category("Graph")]
	public object DefaultVerticalInterval
	{
		get
		{
			return ((DependencyObject)this).GetValue(DefaultVerticalIntervalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefaultVerticalIntervalProperty, value);
		}
	}

	private IntensityPlotRenderer IntensityRenderer
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_IntensityRenderer, null))
			{
				IntensityRenderer = CreateIntensityRenderer();
			}
			return _privateBackingFieldForProperty_IntensityRenderer;
		}
		set
		{
			if (!EqualityComparer<IntensityPlotRenderer>.Default.Equals(_privateBackingFieldForProperty_IntensityRenderer, value))
			{
				_privateBackingFieldForProperty_IntensityRenderer = value;
			}
		}
	}

	private IntensityGraphComponentManager GraphComponentManager
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_GraphComponentManager, null))
			{
				GraphComponentManager = new IntensityGraphComponentManager(this, GetPlots());
			}
			return _privateBackingFieldForProperty_GraphComponentManager;
		}
		set
		{
			if (!EqualityComparer<IntensityGraphComponentManager>.Default.Equals(_privateBackingFieldForProperty_GraphComponentManager, value))
			{
				_privateBackingFieldForProperty_GraphComponentManager = value;
			}
		}
	}

	private QueryableGraphCartesianHelper QueryableGraphHelper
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

	public IntensityGraph()
		: this(CreateGraphDataProcessor())
	{
	}

	private static DataProcessorBase CreateGraphDataProcessor()
	{
		return new DefaultPipelineDataProcessor(CoordinateSystemTrait.Cartesian);
	}

	private IntensityPlotRenderer CreateIntensityRenderer()
	{
		IntensityPlotRenderer intensityPlotRenderer = new IntensityPlotRenderer();
		Binding val = this.CreateBinding(ColorDataScaleProperty);
		((BindingBase)val).TargetNullValue = new ColorDataScale
		{
			Orientation = (Orientation)0,
			Location = RelativeLocation.Far
		};
		BindingOperations.SetBinding((DependencyObject)(object)intensityPlotRenderer, IntensityPlotRenderer.ColorScaleProperty, (BindingBase)(object)val);
		BindingOperations.SetBinding((DependencyObject)(object)intensityPlotRenderer, IntensityPlotRenderer.DefaultHorizontalIntervalProperty, (BindingBase)(object)this.CreateBinding(DefaultHorizontalIntervalProperty));
		BindingOperations.SetBinding((DependencyObject)(object)intensityPlotRenderer, IntensityPlotRenderer.DefaultVerticalIntervalProperty, (BindingBase)(object)this.CreateBinding(DefaultVerticalIntervalProperty));
		return intensityPlotRenderer;
	}

	private PlotCollection GetPlots()
	{
		Plot plot = new Plot("Intensity Plot");
		plot.Renderer = IntensityRenderer;
		Plot plot2 = plot;
		BindingOperations.SetBinding((DependencyObject)(object)plot2, Plot.HorizontalScaleProperty, (BindingBase)(object)this.CreateBinding(HorizontalAxisProperty));
		BindingOperations.SetBinding((DependencyObject)(object)plot2, Plot.VerticalScaleProperty, (BindingBase)(object)this.CreateBinding(VerticalAxisProperty));
		PlotCollection plotCollection = new PlotCollection();
		plotCollection.Add(plot2);
		return plotCollection;
	}

	protected override IEnumerable<IPlot> GetHitTestedPlotsWithRenderedInterpolation(IEnumerable<UIElement> hitTestResults, Point plotPoint)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PlotHitTestHelper.GetHitTestedPlotsWithRenderedInterpolation(hitTestResults, plotPoint);
	}

	protected override void PrepareForData(int plotIndex)
	{
		if (plotIndex > 0)
		{
			Log.Warning(typeof(IntensityGraph).Name, "Ignoring additional data at index {0}.", plotIndex);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (PlotArea != null)
		{
			PlotArea.RenderMode = RenderMode.Raster;
		}
		RemapData();
	}

	private void RemapData()
	{
		RemapData(_dataProcessedArgs.UpdatedPlots);
	}

	private static void OnScaleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		IntensityGraph intensityGraph = d.AssertType<IntensityGraph>(new string[0]);
		ICartesianAxis cartesianAxis = e.OldValue.AssertTypeOrNull<ICartesianAxis>(new string[0]);
		ICartesianAxis cartesianAxis2 = e.NewValue.AssertTypeOrNull<ICartesianAxis>(new string[0]);
		if (!object.ReferenceEquals(cartesianAxis, cartesianAxis2))
		{
			intensityGraph.UpdateAxes(cartesianAxis, add: false);
			intensityGraph.UpdateAxes(cartesianAxis2, add: true);
		}
	}

	void IDefaultDataProcessorTarget.UpdatePlotScales(int plotIndex, IList<IScale> scales)
	{
		if (plotIndex == 0)
		{
			GraphComponentManager.UpdatePlotScales(plotIndex, scales);
		}
	}

	void IDefaultDataProcessorTarget.ReceiveData(IDictionary<int, RelativeDataCollection> data)
	{
		if (data.ContainsKey(0))
		{
			_relativePlotData = data[0];
			PlotArea plotArea = PlotArea;
			if (_relativePlotData != null && plotArea != null)
			{
				Plot plot = AllPlots[0].Value.AssertType<Plot>(new string[0]);
				plotArea.SetData(0, plot, _relativePlotData);
				plotArea.RenderData();
			}
		}
		OnDataProcessed(_dataProcessedArgs);
	}

	void IGraphComponentManagerTarget.InvalidatePipeline()
	{
		if (CartesianDataProcessor.Invalidate())
		{
			Refresh();
		}
	}

	void IGraphComponentManagerTarget.InvalidateVisuals(IEnumerable<int> plotIndices)
	{
	}

	void IGraphComponentManagerTarget.OnPlotVisualChange(int plotIndex)
	{
		ReprocessData(_dataProcessedArgs.UpdatedPlots);
	}

	void IGraphComponentManagerTarget.OnScaleDataChange(IScale scale)
	{
		RemapData();
	}

	void IGraphComponentManagerTarget.OnScaleVisualChange(IScale scale, bool add)
	{
		if (!_updatingAxes.IsSet && Proxy.TryUnwrapTo<ICartesianAxis>(scale, out var result) && !object.ReferenceEquals(result, HorizontalAxis) && !object.ReferenceEquals(result, VerticalAxis) && !object.ReferenceEquals(result, ColorDataScale))
		{
			UpdateAxes(result, add);
		}
	}

	private void UpdateAxes(ICartesianAxis axis, bool add)
	{
		using (_updatingAxes.SetFlag())
		{
			AxisCollection cartesianAxes = GraphComponentManager.CartesianAxes;
			if (!add)
			{
				cartesianAxes.Remove(axis);
			}
			else if (!cartesianAxes.Contains(axis))
			{
				cartesianAxes.Add(axis);
			}
		}
	}

	internal override bool TryGetRelativeData(int plotIndex, out RelativeDataCollection data)
	{
		data = _relativePlotData;
		if (plotIndex == 0)
		{
			return data != null;
		}
		return false;
	}

	protected override bool ContainsAxisCore(IScale axis)
	{
		ColorDataScale result;
		if (TryGetOrientation(axis).HasValue)
		{
			return !Proxy.TryUnwrapTo<ColorDataScale>(axis, out result);
		}
		return false;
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

	private Orientation? TryGetOrientation(IScale axis)
	{
		int num = AllScales.IndexOf(axis);
		return (num < 0) ? ((Orientation?)null) : AllScales[num].AssertType<CartesianScaleObserver>(new string[0]).ActualOrientation;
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
	static IntensityGraph()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		int[] updatedPlots = new int[1];
		_dataProcessedArgs = new DataProcessedEventArgs(updatedPlots);
		ColorScaleVisibilityProperty = DependencyProperty.Register("ColorScaleVisibility", typeof(Visibility), typeof(IntensityGraph), new PropertyMetadata((object)(Visibility)0));
		DefaultHorizontalIntervalProperty = DependencyProperty.Register("DefaultHorizontalInterval", typeof(object), typeof(IntensityGraph), new PropertyMetadata((object)1.0));
		DefaultVerticalIntervalProperty = DependencyProperty.Register("DefaultVerticalInterval", typeof(object), typeof(IntensityGraph), new PropertyMetadata((object)1.0));
		HorizontalAxisProperty = DependencyProperty.Register("HorizontalAxis", typeof(ICartesianAxis), typeof(IntensityGraph), new PropertyMetadata((object)null, (PropertyChangedCallback)HorizontalAxisChangedShim));
		VerticalAxisProperty = DependencyProperty.Register("VerticalAxis", typeof(ICartesianAxis), typeof(IntensityGraph), new PropertyMetadata((object)null, (PropertyChangedCallback)VerticalAxisChangedShim));
		ColorDataScaleProperty = DependencyProperty.Register("ColorDataScale", typeof(ColorDataScale), typeof(IntensityGraph), new PropertyMetadata((object)null, (PropertyChangedCallback)ColorDataScaleChangedShim));
	}

	protected IntensityGraph(DataProcessorBase dataProcessor)
		: base(dataProcessor)
	{
		base.DefaultStyleKey = typeof(IntensityGraph);
	}

	private static void HorizontalAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IntensityGraph intensityGraph = (IntensityGraph)(object)d;
		object objA = ((DependencyObject)intensityGraph).ReadLocalValue(HorizontalAxisProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		OnScaleChanged((DependencyObject)(object)intensityGraph, e);
	}

	private static void VerticalAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IntensityGraph intensityGraph = (IntensityGraph)(object)d;
		object objA = ((DependencyObject)intensityGraph).ReadLocalValue(VerticalAxisProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		OnScaleChanged((DependencyObject)(object)intensityGraph, e);
	}

	private static void ColorDataScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IntensityGraph intensityGraph = (IntensityGraph)(object)d;
		object objA = ((DependencyObject)intensityGraph).ReadLocalValue(ColorDataScaleProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		OnScaleChanged((DependencyObject)(object)intensityGraph, e);
	}
}
