using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
[TemplatePart(Name = "PART_InputPlotArea", Type = typeof(PlotArea))]
public class WritableGraph : Graph, IWritableGraph, IGraphComponentManagerTarget, IRenderableGraph, IQueryableGraph, IGraphBase
{
	private sealed class WritableGraphProxy : DependencyObject, IDefaultDataProcessorTarget, IGraphComponentManagerTarget, IRenderableGraph, IQueryableGraph, IGraphBase
	{
		private readonly WritableGraph _graph;

		private readonly DataCollection _data = new DataCollection();

		private IQueryableGraph QueryableGraph => _graph;

		public RenderMode ActualRenderMode => _graph.ActualRenderMode;

		public DataCollection Data => _data;

		public object DataSource
		{
			get
			{
				return null;
			}
			set
			{
				throw ExceptionBuilderBase.NotSupported();
			}
		}

		public PlotObserverCollection AllPlots => _graph.WritableGraphComponentManager.AllPlots;

		public ScaleObserverCollection AllScales => _graph.WritableGraphComponentManager.AllScales;

		public PlotRendererCollection DefaultPlotRenderers
		{
			get
			{
				return _defaultPlotRenderers;
			}
			set
			{
				throw ExceptionBuilderBase.NotSupported();
			}
		}

		public bool IsInputPlotsProcessor => true;

		public event EventHandler<DataProcessedEventArgs> DataProcessed
		{
			add
			{
				_graph.DataProcessed += value;
			}
			remove
			{
				_graph.DataProcessed -= value;
			}
		}

		public WritableGraphProxy(WritableGraph graph)
		{
			_graph = graph;
		}

		public Size GetPlotAreaSize()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _graph.GetPlotAreaSize();
		}

		public IScaleObserver GetAxis(IPlot plot, Orientation orientation)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return _graph.GetWritableAxis(plot.Index, orientation);
		}

		public Orientation GetOrientation(IScale axis)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return TryGetOrientation(axis) ?? QueryableGraph.GetOrientation(axis);
		}

		public bool ContainsAxis(IScale axis)
		{
			if (!TryGetOrientation(axis).HasValue)
			{
				return QueryableGraph.ContainsAxis(axis);
			}
			return true;
		}

		public bool ContainsScale(IScale scale)
		{
			if (!TryGetOrientation(scale).HasValue)
			{
				return QueryableGraph.ContainsScale(scale);
			}
			return true;
		}

		private Orientation? TryGetOrientation(IScale scale)
		{
			int num = AllScales.IndexOf(scale);
			return (num >= 0) ? AllScales[num].AssertType<CartesianScaleObserver>(new string[0]).ActualOrientation : ((Orientation?)null);
		}

		void IDefaultDataProcessorTarget.UpdatePlotScales(int plotIndex, IList<IScale> scales)
		{
			_graph.WritableGraphComponentManager.UpdatePlotScales(plotIndex, scales);
		}

		void IDefaultDataProcessorTarget.ReceiveData(IDictionary<int, RelativeDataCollection> data)
		{
			foreach (int key in data.Keys)
			{
				_graph.CacheInputData(key, data[key]);
			}
			InputPlotArea inputPlotArea = _graph.InputPlotArea;
			bool flag = data.Count > 1;
			if (inputPlotArea == null)
			{
				return;
			}
			if (flag)
			{
				_graph.InputPlotArea.SuspendRendering = true;
			}
			foreach (int key2 in data.Keys)
			{
				Plot plot = _graph.WritableGraphComponentManager.GetPlot(key2);
				inputPlotArea.SetData(key2, plot, data[key2]);
			}
			if (flag)
			{
				_graph.InputPlotArea.SuspendRendering = false;
				_graph.InputPlotArea.Refresh();
			}
			else
			{
				_graph.RenderInputData();
			}
		}

		void IGraphComponentManagerTarget.InvalidatePipeline()
		{
			if (_graph.InputDataProcessor.Invalidate())
			{
				_graph.RenderInputData();
			}
		}

		void IGraphComponentManagerTarget.InvalidateVisuals(IEnumerable<int> plotIndices)
		{
			InputPlotArea inputPlotArea = _graph.InputPlotArea;
			if (inputPlotArea != null)
			{
				int[] array = plotIndices.ToArray();
				array.ForEach(inputPlotArea.ClearData);
				_graph.ProcessInputData(array);
			}
		}

		void IGraphComponentManagerTarget.OnPlotVisualChange(int plotIndex)
		{
			if (_graph._relativeInputData.ContainsKey(plotIndex))
			{
				_graph.ProcessInputData(new int[1] { plotIndex });
			}
		}

		void IGraphComponentManagerTarget.OnScaleDataChange(IScale scale)
		{
			int[] plotIndices = (from r in AllPlots
				where ShouldInvalidate(r, scale)
				select r.Index).ToArray();
			_graph.ReprocessInputData(plotIndices);
		}

		void IGraphComponentManagerTarget.OnScaleVisualChange(IScale scale, bool add)
		{
		}

		private bool ShouldInvalidate(IPlotObserver plotObserver, IScale scale)
		{
			RelativeDataCollection value;
			if (scale == null || plotObserver.Scales.Contains(scale))
			{
				return _graph._relativeInputData.TryGetValue(plotObserver.Index, out value);
			}
			return false;
		}

		public double DataToRelative(IScale scale, object value)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public Point DataToRelative(IPlot plot, IList value)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public Point DataToScreen(IPlot plot, IList value)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public object RelativeToData(IScale scale, double relativeValue)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public IList RelativeToData(IPlot plot, Point relativePosition)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public Point RelativeToScreen(Point relativePosition)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public IList ScreenToData(IPlot plot, Point screenPosition)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public Point ScreenToRelative(Point screenPosition)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public PlotValue GetValue(IPlot plot, int dataIndex)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public IList<IBuffer> FindValues(IPlot plot, IRange horizontalRange, IRange verticalRange, bool isInclusive)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public PlotValue FindNearestValue(IPlot startingPlot, Point relativePosition, GraphQueryArgs args)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public IEnumerable<PlotValue> FindNearestValues(IScale axis, double relativeValue, GraphQueryArgs args)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public IEnumerable<IPlotObserver> GetPlots(IScale axis)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public IScaleObserver GetDefaultAxis(Orientation orientation)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public IPlotObserver GetDefaultPlot()
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public bool ContainsPlot(IPlot plot)
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	private static readonly PlotRendererCollection _defaultPlotRenderers;

	private readonly Dictionary<int, RelativeDataCollection> _relativeInputData = new Dictionary<int, RelativeDataCollection>();

	private Plot _selectedPlot;

	private readonly InputDataCollection _privateBackingFieldForProperty_InputData;

	private WritableGraphProxy _privateBackingFieldForProperty_Target;

	private DataProcessorBase _privateBackingFieldForProperty_InputDataProcessor;

	private WritableGraphComponentManager _privateBackingFieldForProperty_WritableGraphComponentManager;

	private InputPlotArea _privateBackingFieldForProperty_InputPlotArea;

	private EventHandler _privateBackingFieldForEvent_InputDataChanged;

	public PlotCollection InputPlots => WritableGraphComponentManager.CartesianPlots;

	[Category("Graph")]
	public Plot SelectedPlot
	{
		get
		{
			return _selectedPlot;
		}
		set
		{
			value.GuardParam("value").Satisfies(value == null || WritableGraphComponentManager.AllPlots.Contains(value), "Value must be from InputPlots collection.", new object[0]);
			_selectedPlot = value;
		}
	}

	public InputDataCollection InputData => _privateBackingFieldForProperty_InputData;

	private WritableGraphProxy Target
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_Target, null))
			{
				Target = new WritableGraphProxy(this);
			}
			return _privateBackingFieldForProperty_Target;
		}
		set
		{
			if (!EqualityComparer<WritableGraphProxy>.Default.Equals(_privateBackingFieldForProperty_Target, value))
			{
				_privateBackingFieldForProperty_Target = value;
			}
		}
	}

	private DataProcessorBase InputDataProcessor
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_InputDataProcessor, null))
			{
				InputDataProcessor = new DefaultPipelineDataProcessor(CoordinateSystemTrait.Cartesian)
				{
					Owner = Target
				};
			}
			return _privateBackingFieldForProperty_InputDataProcessor;
		}
		set
		{
			if (!EqualityComparer<DataProcessorBase>.Default.Equals(_privateBackingFieldForProperty_InputDataProcessor, value))
			{
				_privateBackingFieldForProperty_InputDataProcessor = value;
			}
		}
	}

	private WritableGraphComponentManager WritableGraphComponentManager
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_WritableGraphComponentManager, null))
			{
				WritableGraphComponentManager = new WritableGraphComponentManager(Target, Axes);
			}
			return _privateBackingFieldForProperty_WritableGraphComponentManager;
		}
		set
		{
			if (!EqualityComparer<WritableGraphComponentManager>.Default.Equals(_privateBackingFieldForProperty_WritableGraphComponentManager, value))
			{
				_privateBackingFieldForProperty_WritableGraphComponentManager = value;
			}
		}
	}

	internal InputPlotArea InputPlotArea => _privateBackingFieldForProperty_InputPlotArea;

	internal event EventHandler InputDataChanged
	{
		add
		{
			_privateBackingFieldForEvent_InputDataChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_InputDataChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_InputDataChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_InputDataChanged, value);
		}
	}

	public WritableGraph()
		: this(Graph.CreateGraphDataProcessor())
	{
		OnInteractionFinished += OnOnInteractionFinished;
	}

	private void OnOnInteractionFinished(object sender, EventArgs eventArgs)
	{
		if (InputPlotArea != null && DefaultInteraction == GraphEditInteraction.EditWaveform)
		{
			InputPlotArea.Refresh();
		}
	}

	private void InitializeInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += OnGraphLoaded;
		InputData.CollectionChanging += OnInputDataCollectionChanging;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeInputPlotArea(InputPlotArea oldInputPlotArea, InputPlotArea newInputPlotArea)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (oldInputPlotArea != null)
		{
			oldInputPlotArea.RedrawNeeded -= OnInputPlotAreaRedrawNeeded;
			((FrameworkElement)oldInputPlotArea).SizeChanged -= OnInputPlotAreaSizeChanged;
		}
		if (newInputPlotArea != null)
		{
			newInputPlotArea.RedrawNeeded += OnInputPlotAreaRedrawNeeded;
			((FrameworkElement)newInputPlotArea).SizeChanged += OnInputPlotAreaSizeChanged;
		}
	}

	private void OnInputPlotAreaSizeChanged(object sender, SizeChangedEventArgs e)
	{
		OnInputPlotAreaRedrawNeeded(null, null);
	}

	private void OnInputPlotAreaRedrawNeeded(object sender, EventArgs e)
	{
		InputPlotArea.SuspendRendering = true;
		Enumerable.Range(0, InputData.Count).ForEach((int i) =>
		{
			RefreshData(InputData[i]);
		});
		InputPlotArea.SuspendRendering = false;
		InputPlotArea.Refresh();
	}

	private void OnGraphLoaded(object sender, RoutedEventArgs e)
	{
		if (InputData.Count <= 0)
		{
			return;
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			foreach (InputData inputDatum in InputData)
			{
				RefreshData(inputDatum);
			}
		}));
	}

	protected override void OnRenderModeChanged()
	{
		base.OnRenderModeChanged();
	}

	public IScaleObserver GetWritableAxis(int plotIndex, Orientation orientation)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Plot inputPlot = GetInputPlot(plotIndex);
		IScale item = (((int)orientation == 1) ? inputPlot.HorizontalScale : inputPlot.VerticalScale);
		return item.GetValueOrDefault(WritableGraphComponentManager.GetOrCreateScaleObserver) ?? GetDefaultAxisCore(orientation);
	}

	public Plot GetInputPlot(int plotIndex)
	{
		return WritableGraphComponentManager.GetOrCreatePlot(plotIndex);
	}

	public virtual InputData GetInputDataAt(Point screenPoint)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (InputData.IsEmpty())
		{
			return null;
		}
		Size plotAreaSize = GetPlotAreaSize();
		double num = screenPoint.X / plotAreaSize.Width;
		double num2 = 1.0 - screenPoint.Y / plotAreaSize.Height;
		double num3 = double.PositiveInfinity;
		InputData result = InputData[0];
		for (int i = 0; i < InputData.Count; i++)
		{
			Plot inputPlot = GetInputPlot(i);
			if ((int)inputPlot.Visibility != 0)
			{
				continue;
			}
			IList<IBuffer> decimatedData = InputData[i].GetDecimatedData();
			IScale writableAxis = GetWritableAxis(i, (Orientation)1);
			IScale writableAxis2 = GetWritableAxis(i, (Orientation)0);
			IDataMapper<double> dataMapper = writableAxis.GetDataMapper(this).AssertType<IDataMapper<double>>(new string[0]);
			IDataMapper<double> dataMapper2 = writableAxis2.GetDataMapper(this).AssertType<IDataMapper<double>>(new string[0]);
			int num4 = Math.Min(decimatedData[0].Size, decimatedData[1].Size);
			for (int j = 0; j < num4; j++)
			{
				double value = ((Buffer<double>)decimatedData[0])[j];
				double value2 = ((Buffer<double>)decimatedData[1])[j];
				double num5 = dataMapper.Map(value);
				double num6 = dataMapper2.Map(value2);
				double num7 = Math.Sqrt(Math.Pow(num5 - num, 2.0) + Math.Pow(num6 - num2, 2.0));
				if (num7 < num3)
				{
					num3 = num7;
					result = InputData[i];
				}
			}
		}
		return result;
	}

	public void RefreshData(InputData data)
	{
		if (data != null)
		{
			int num = InputData.IndexOf(data);
			ProcessInputData(new int[1] { num });
		}
		OnInputDataChanged(EventArgs.Empty);
	}

	internal bool TryGetRelativeInputData(int plotIndex, out RelativeDataCollection data)
	{
		return _relativeInputData.TryGetValue(plotIndex, out data);
	}

	internal override IEnumerable<UIElement> GetHitTestResults(Point point)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!((UIElement)InputPlotArea).IsHitTestVisible)
		{
			((UIElement)InputPlotArea).IsHitTestVisible = true;
			UIElement[] result = base.GetHitTestResults(point).ToArray();
			((UIElement)InputPlotArea).IsHitTestVisible = false;
			return result;
		}
		return base.GetHitTestResults(point).ToArray();
	}

	internal override IEnumerable<IPlot> GetPlotsAtCore(IEnumerable<UIElement> hitTestResults, Point relativePoint, Point plotPoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (MathUtility.IsVisible(relativePoint) && HitTestMode == PlotHitTestMode.RenderedInterpolation)
		{
			IList<IPlot> list = new List<IPlot>();
			HitTestInterpolatedPlots(AllPlots, RelativeData, relativePoint, list);
			HitTestInterpolatedPlots(Target.AllPlots, _relativeInputData, relativePoint, list);
			return list;
		}
		return base.GetPlotsAtCore(hitTestResults, relativePoint, plotPoint);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void HitTestInterpolatedPlots(IList plotsToSearch, Dictionary<int, RelativeDataCollection> plotData, Point relativePoint, IList<IPlot> foundPlots)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Size plotAreaSize = GetPlotAreaSize();
		double num = plotAreaSize.Height - relativePoint.Y * plotAreaSize.Height;
		bool flag = true;
		for (int i = 0; i < plotsToSearch.Count; i++)
		{
			if (!plotData.TryGetValue(i, out var value) || value.Count < 2 || value.Size <= 0)
			{
				continue;
			}
			Buffer<double> buffer = value[0];
			Buffer<double> buffer2 = value[1];
			if (buffer.Traits.GetTraits<NamedValueTrait>().Any((NamedValueTrait trait) => trait.Name == "Slice Taken" && (bool)trait.Value) && flag)
			{
				Refresh();
				if (!TryGetRelativeData(i, out value))
				{
					continue;
				}
				buffer = value[0];
				buffer2 = value[1];
				flag = false;
			}
			int num2 = buffer.BinarySearch(relativePoint.X, default(DoubleDescriptor), out var index);
			if (num2 > 0)
			{
				double num3 = plotAreaSize.Height - buffer2[index] * plotAreaSize.Height;
				if (Math.Abs(num3 - num) <= 5.0)
				{
					foundPlots.Add((IPlot)plotsToSearch[i]);
				}
			}
			else if (index > 0 && index < buffer.Size)
			{
				double num4 = (buffer[index] - buffer[index - 1]) * plotAreaSize.Width;
				int num5 = Math.Max(1, index - ((num4 < 5.0) ? ((int)(5.0 / num4)) : 0));
				int num6 = Math.Min(buffer.Size, index + ((!(num4 < 5.0)) ? 1 : ((int)(5.0 / num4))));
				for (int num7 = num5; num7 < num6; num7++)
				{
					double num8 = (buffer2[num7] - buffer2[num7 - 1]) / (buffer[num7] - buffer[num7 - 1]);
					double num9 = buffer2[num7] - num8 * buffer[num7];
					double num10 = ((num8 != 0.0) ? (-1.0 / num8) : 1.0);
					double num11 = relativePoint.Y - num10 * relativePoint.X;
					double num12 = (num11 - num9) / (num8 - num10);
					double num13 = num12 * num10 + num11;
					double num14 = num12 * plotAreaSize.Width;
					double num15 = num13 * plotAreaSize.Height;
					double num16 = relativePoint.X * plotAreaSize.Width;
					double num17 = relativePoint.Y * plotAreaSize.Height;
					if (num13 >= Math.Min(buffer2[num7], buffer2[num7 - 1]) && num13 <= Math.Max(buffer2[num7], buffer2[num7 - 1]))
					{
						double num18 = Math.Sqrt(Math.Pow(num17 - num15, 2.0) + Math.Pow(num16 - num14, 2.0));
						if (num18 <= 5.0)
						{
							foundPlots.Add((IPlot)plotsToSearch[i]);
							break;
						}
					}
				}
			}
			else if (index == 0 && buffer.Size > 1)
			{
				double num19 = buffer[0] * plotAreaSize.Width;
				double num20 = buffer2[0] * plotAreaSize.Height;
				double num21 = relativePoint.X * plotAreaSize.Width;
				double num22 = relativePoint.Y * plotAreaSize.Height;
				double num23 = Math.Sqrt(Math.Pow(num22 - num20, 2.0) + Math.Pow(num21 - num19, 2.0));
				if (num23 <= 5.0)
				{
					foundPlots.Add((IPlot)plotsToSearch[i]);
					break;
				}
			}
			else if (index == buffer.Size && buffer.Size > 1)
			{
				double num24 = buffer[buffer.Size - 1] * plotAreaSize.Width;
				double num25 = buffer2[buffer2.Size - 1] * plotAreaSize.Height;
				double num26 = relativePoint.X * plotAreaSize.Width;
				double num27 = relativePoint.Y * plotAreaSize.Height;
				double num28 = Math.Sqrt(Math.Pow(num27 - num25, 2.0) + Math.Pow(num26 - num24, 2.0));
				if (num28 <= 5.0)
				{
					foundPlots.Add((IPlot)plotsToSearch[i]);
					break;
				}
			}
		}
	}

	private void OnInputDataCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		OnGraphChildrenChanging(sender, e);
		int index = e.StartingIndex;
		int updateCount = Math.Max(e.NewItems.Count, e.OldItems.Count);
		e.AddChangeCompleteCallback(() =>
		{
			ProcessInputData(Enumerable.Range(index, updateCount));
		});
	}

	private void CacheInputData(int plotIndex, RelativeDataCollection data)
	{
		if (_relativeInputData.TryGetValue(plotIndex, out var value) && !object.ReferenceEquals(value, data))
		{
			value.DisposeAll();
		}
		if (data == null)
		{
			_relativeInputData.Remove(plotIndex);
			if (InputPlotArea != null)
			{
				InputPlotArea.SetData(plotIndex, WritableGraphComponentManager.GetPlot(plotIndex), data);
			}
		}
		else
		{
			_relativeInputData[plotIndex] = data;
		}
	}

	private void RenderInputData()
	{
		InputPlotArea.IfNotNull((InputPlotArea pa) =>
		{
			pa.RenderData();
		});
	}

	private void ReprocessInputData(IEnumerable<int> plotIndices)
	{
		foreach (int plotIndex in plotIndices)
		{
			InputData inputData = InputData[plotIndex];
			inputData.Refresh();
		}
		ProcessInputData(plotIndices);
	}

	private void ProcessInputData(IEnumerable<int> plotIndices)
	{
		Dictionary<int, object> dictionary = new Dictionary<int, object>();
		foreach (int plotIndex in plotIndices)
		{
			WritableGraphComponentManager.GetOrCreatePlot(plotIndex);
			InputData item = InputData.ElementAtOrDefault(plotIndex);
			ReadOnlyCollection<IBuffer> valueOrDefault = item.GetValueOrDefault((InputData i) => i.GetDecimatedData());
			object value = ((valueOrDefault == null) ? null : ((object)new WritableGraphDataSource(valueOrDefault)));
			dictionary.Add(plotIndex, value);
		}
		InputDataProcessor.ProcessData(dictionary);
	}

	public override void ZoomToFit()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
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
		for (int num3 = 0; num3 < InputPlots.Count; num3++)
		{
			Plot plot2 = InputPlots[num3];
			IBuffer item2 = InputData[num3].GetData()[0];
			IBuffer item3 = InputData[num3].GetData()[1];
			List<IBuffer> list2 = new List<IBuffer>();
			list2.Add(item2);
			list2.Add(item3);
			IList<IBuffer> list3 = list2;
			list.AddRange(list3);
			for (int num4 = 0; num4 < QueryableGraphHelper.CoordinateDimensionCount && num4 < list3.Count; num4++)
			{
				IDataMapper dataMapper2 = GetAxisCore(plot2, QueryableGraphHelper.CoordinateDimensions[num4]).GetDataMapper(this);
				IBuffer item4 = list3[num4];
				lazyMap[dataMapper2].Add(item4);
			}
		}
		foreach (IDataMapper currentKey in lazyMap.CurrentKeys)
		{
			Type dataType = currentKey.DataType;
			IList<IBuffer> arg = lazyMap[currentKey];
			Func<IList<IBuffer>, IDataMapper, object> func = Graph.ZoomToFitHelperMaker.Make(dataType);
			func(arg, Proxy.Unwrap(currentKey));
		}
		list.DisposeAll();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static WritableGraph()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		_defaultPlotRenderers = new PlotRendererCollection
		{
			new LinePlotRenderer
			{
				Stroke = (Brush)new SolidColorBrush(Colors.Red)
			}
		}.SafeFreeze();
	}

	protected WritableGraph(DataProcessorBase dataProcessor)
		: base(dataProcessor)
	{
		_privateBackingFieldForProperty_InputData = new InputDataCollection();
		base.DefaultStyleKey = typeof(WritableGraph);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		InputPlotArea inputPlotArea = InputPlotArea;
		_privateBackingFieldForProperty_InputPlotArea = base.GetTemplateChild("PART_InputPlotArea") as InputPlotArea;
		InitializeInputPlotArea(inputPlotArea, InputPlotArea);
	}

	protected virtual void OnInputDataChanged(EventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_InputDataChanged, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
