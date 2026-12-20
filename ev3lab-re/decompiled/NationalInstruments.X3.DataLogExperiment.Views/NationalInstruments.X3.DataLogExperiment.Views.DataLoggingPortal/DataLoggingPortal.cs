using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ImageTools;
using ImageTools.IO.Png;
using NationalInstruments.ContextHelp;
using NationalInstruments.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Core;
using NationalInstruments.Core.Restricted;
using NationalInstruments.Data;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class DataLoggingPortal : UserControl, INotifyPropertyChanged, IWeakEventListener, IAsyncTransactionCreator
{
	public Border PrintConfigurationPalette => _printConfigurationPalette;
	public Border PrintLegend => _printLegend;
	public ItemsControl PrintLegendItemsControl => _printLegendItemsControl;

	private const double AcquiredPlotStrokeThickness = 2.0;

	private const double SelectedPlotStrokeThickness = 5.0;

	private const double PredictionPlotStrokeThickness = 2.0;

	private const double WireframePlotStrokeThickness = 1.0;

	private const double CalculatedPlotStrokeThickness = 2.0;

	private const double CurveFitPlotStrokeThickness = 1.0;

	private const double OscilloscopePlotStrokeThickness = 3.0;

	private const double PointPlotSize = 6.0;

	private const double PointPlotStrokeThickness = 2.0;

	private const double SelectedPointPlotSize = 9.0;

	private double _axisWidth = 35.0;

	private double _axisMargin = 5.0;

	private Dictionary<string, Plot> _viewPlotDictionary = new Dictionary<string, Plot>();

	private Dictionary<string, DoubleAxis> _viewAxisDictionary = new Dictionary<string, DoubleAxis>();

	private List<PencilPredictionInfo> _pencilPredictionInfoList = new List<PencilPredictionInfo>();

	private Dictionary<DatalogGraphChild, List<object>> _graphChildrenViewDictionary = new Dictionary<DatalogGraphChild, List<object>>();

	private MouseEventArgs _lastMoveEvent;

	private bool _isMouseOnGraphChildCache;

	private bool _isMouseLeftButtonDown;

	private bool _createPencilPredictionMode;

	public static readonly DependencyProperty DataContextProperty = DependencyProperty.Register("DataContext", typeof(object), typeof(DataLoggingPortal), new PropertyMetadata((PropertyChangedCallback)OnDataContextChanged));

	private bool _setPanMode;

	private UIElement _customCursor;

	private CustomCursorAdorner _cursorAdorner;



































	public bool CreatePencilPredictionMode
	{
		get
		{
			return _createPencilPredictionMode;
		}
		set
		{
			_createPencilPredictionMode = value;
			TogglePencilCursor(value);
		}
	}

	public bool EditPencilPredictionMode
	{
		get
		{
			return ViewModel.EditPencilPredictionMode;
		}
		set
		{
			ViewModel.EditPencilPredictionMode = value;
		}
	}

	public DataLogExperimentViewModel ViewModel => ((FrameworkElement)this).DataContext as DataLogExperimentViewModel;




	public DoubleAxis GraphXAxis => (DoubleAxis)MyGraph.Axes[0];

	[Import]
	public IClient Client { get; set; }

	public List<DatalogDataSetViewModel> PencilPredictionDatasets
	{
		get
		{
			IEnumerable<DatalogDataSetViewModel> source = ViewModel.DataSets.Where((DatalogDataSetViewModel d) => d.Source == DataSetSource.PencilPrediction);
			return source.ToList();
		}
	}

	private UIElement CustomCursor
	{
		get
		{
			return _customCursor;
		}
		set
		{
			_customCursor = value;
			if (_customCursor != null)
			{
				_customCursor.IsHitTestVisible = false;
			}
		}
	}

	ITransactionManager IAsyncTransactionCreator.TransactionManager => ViewModel.DataService.TransactionManager;

	public event PropertyChangedEventHandler PropertyChanged;

	private static void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected Obj, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		DataLoggingPortal dataLoggingPortal = (DataLoggingPortal)sender;
		if (dataLoggingPortal.ViewModel != null)
		{
			dataLoggingPortal.InitializeHorizontalAxisControl();
			dataLoggingPortal.CreatePencilPredictionMode = false;
			dataLoggingPortal.EditPencilPredictionMode = false;
			dataLoggingPortal.InitializeOscilloscopePlots();
			PropertyChangedEventManager.AddListener(dataLoggingPortal.ViewModel, dataLoggingPortal, string.Empty);
			dataLoggingPortal.ViewModel.DataSets.CollectionChanged += dataLoggingPortal.DataSets_CollectionChanged;
			dataLoggingPortal.ViewModel.OscilloscopeDataSetsChartCollection.CollectionChanged += dataLoggingPortal.OscilloscopeDataSetsChartCollection_CollectionChanged;
			dataLoggingPortal.ViewModel.GraphChildren.CollectionChanged += dataLoggingPortal.GraphChildren_CollectionChanged;
			dataLoggingPortal.ViewModel.AxisSets.CollectionChanged += dataLoggingPortal.AxisSets_CollectionChanged;
			dataLoggingPortal.MyGraph.PlotAreaMouseMove += dataLoggingPortal.PlotAreaMouseMove;
			dataLoggingPortal.MyGraph.PlotAreaMouseEnter += dataLoggingPortal.PlotAreaMouseEnter;
			dataLoggingPortal.MyGraph.PlotAreaMouseLeave += dataLoggingPortal.PlotAreaMouseLeave;
			dataLoggingPortal.OscilloscopeGraph.PlotAreaMouseMove += dataLoggingPortal.PlotAreaMouseMove;
			dataLoggingPortal.OscilloscopeGraph.PlotAreaMouseEnter += dataLoggingPortal.PlotAreaMouseEnter;
			dataLoggingPortal.OscilloscopeGraph.PlotAreaMouseLeave += dataLoggingPortal.PlotAreaMouseLeave;
			dataLoggingPortal.InitializeAxesFromViewModel();
			dataLoggingPortal.InitializeDatasetsFromViewModel();
			dataLoggingPortal.ViewModel.RefreshModel();
		}
	}

	private void InitializeDatasetsFromViewModel()
	{
		foreach (DatalogDataSetViewModel dataSet in ViewModel.DataSets)
		{
			NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, dataSet, 0);
			DataSets_CollectionChanged(null, e);
		}
	}

	private void InitializeOscilloscopePlots()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		for (int i = 0; i < 8; i++)
		{
			Plot plot = new Plot();
			LinePlotRenderer linePlotRenderer = new LinePlotRenderer();
			DoubleCollection val = new DoubleCollection();
			((PresentationFrameworkCollection<double>)(object)val).Add(0.5);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			linePlotRenderer.StrokeDashArray = val;
			linePlotRenderer.StrokeThickness = 3.0;
			linePlotRenderer.Stroke = (Brush)new SolidColorBrush(Colors.Black);
			plot.Renderer = linePlotRenderer;
			OscilloscopeGraph.Plots.Add(plot);
		}
		MyGraph.Refresh();
	}

	private void InitializeGraphChildrenFromViewModel()
	{
		foreach (DatalogGraphChild graphChild in ViewModel.GraphChildren)
		{
			NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, graphChild, 0);
			GraphChildren_CollectionChanged(null, e);
		}
	}

	private void OscilloscopeDataSetsChartCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (Tuple<string, ChartCollection<double, double>> newItem in e.NewItems)
			{
				DatalogDataSet datasetByID = ViewModel.DataService.GetDatasetByID(newItem.Item1);
				if (datasetByID != null && datasetByID.OscilloscopeIndex < OscilloscopeGraph.Plots.Count && _viewAxisDictionary.ContainsKey(datasetByID.VerticalAxisID))
				{
					Plot plot = OscilloscopeGraph.Plots[datasetByID.OscilloscopeIndex];
					((LinePlotRenderer)plot.Renderer).Stroke = (Brush)(object)ColorHelpers.ConvertHexStringToSolidColorBrush(datasetByID.Color);
					plot.VerticalScale = CloneDoubleAxis(_viewAxisDictionary[datasetByID.VerticalAxisID]);
					plot.Visibility = (Visibility)0;
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
		case NotifyCollectionChangedAction.Reset:
			break;
		}
	}

	private void DataSets_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			foreach (DatalogDataSetViewModel newItem in e.NewItems)
			{
				CreateDatasetPlot(newItem);
			}
			MyGraph.Refresh();
			break;
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (DatalogDataSetViewModel oldItem in e.OldItems)
			{
				RemoveDatasetPlot(oldItem);
			}
			break;
		}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
		case NotifyCollectionChangedAction.Reset:
			break;
		}
	}

	private void CreateDatasetPlot(DatalogDataSetViewModel dataset)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected Obj, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected Obj, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected Obj, but got Unknown
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		if (!_viewAxisDictionary.ContainsKey(dataset.VerticalAxisID))
		{
			return;
		}
		PropertyChangedEventManager.AddListener(dataset, this, string.Empty);
		Plot plot = new Plot();
		plot.Label = dataset.ID;
		LinePlotRenderer linePlotRenderer = new LinePlotRenderer();
		PointPlotRenderer item = CreatePointPlotRenderer(dataset.PlotPointShape, dataset.Color, 2.0, 6.0);
		PlotRendererGroup plotRendererGroup = new PlotRendererGroup();
		plotRendererGroup.PlotRenderers.Add(linePlotRenderer);
		plotRendererGroup.PlotRenderers.Add(item);
		plot.Renderer = plotRendererGroup;
		if (dataset.Source == DataSetSource.Oscilloscope)
		{
			DoubleCollection val = new DoubleCollection();
			((PresentationFrameworkCollection<double>)(object)val).Add(0.5);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			linePlotRenderer.StrokeDashArray = val;
			linePlotRenderer.StrokeThickness = 3.0;
			linePlotRenderer.Stroke = (Brush)(object)dataset.Color;
			plot.VerticalScale = CloneDoubleAxis(_viewAxisDictionary[dataset.VerticalAxisID]);
			OscilloscopeGraph.Plots.Add(plot);
			return;
		}
		linePlotRenderer.Stroke = (Brush)(object)dataset.Color;
		if (dataset.Source == DataSetSource.PencilPrediction)
		{
			linePlotRenderer.StrokeThickness = 2.0;
			DoubleCollection val2 = new DoubleCollection();
			((PresentationFrameworkCollection<double>)(object)val2).Add(5.0);
			((PresentationFrameworkCollection<double>)(object)val2).Add(2.0);
			linePlotRenderer.StrokeDashArray = val2;
			item = CreatePointPlotRenderer(DatalogPointShape.NoStyle, new SolidColorBrush(Colors.Transparent), 3.0, 13.0);
			plot.HorizontalScale = (DoubleAxis)MyGraph.Axes[0];
		}
		else if (dataset.Source == DataSetSource.FormulaPrediction)
		{
			linePlotRenderer.StrokeThickness = 2.0;
			DoubleCollection val3 = new DoubleCollection();
			((PresentationFrameworkCollection<double>)(object)val3).Add(5.0);
			((PresentationFrameworkCollection<double>)(object)val3).Add(2.0);
			linePlotRenderer.StrokeDashArray = val3;
		}
		else if (dataset.Source == DataSetSource.Calculated)
		{
			linePlotRenderer.StrokeThickness = 2.0;
			DoubleCollection val4 = new DoubleCollection();
			((PresentationFrameworkCollection<double>)(object)val4).Add(5.0);
			((PresentationFrameworkCollection<double>)(object)val4).Add(1.0);
			((PresentationFrameworkCollection<double>)(object)val4).Add(1.0);
			((PresentationFrameworkCollection<double>)(object)val4).Add(1.0);
			linePlotRenderer.StrokeDashArray = val4;
		}
		else if (dataset.Source == DataSetSource.CurveFit)
		{
			linePlotRenderer.StrokeThickness = 1.0;
			linePlotRenderer.Stroke = (Brush)new SolidColorBrush(Colors.Black);
		}
		else
		{
			linePlotRenderer.StrokeThickness = 2.0;
			linePlotRenderer.Stroke = (Brush)(object)dataset.Color;
		}
		plot.VerticalScale = _viewAxisDictionary[dataset.VerticalAxisID];
		if (dataset.PlotVisibility)
		{
			plot.Visibility = (Visibility)1;
		}
		switch (dataset.Source)
		{
		case DataSetSource.Acquired:
		case DataSetSource.Calculated:
		case DataSetSource.FormulaPrediction:
		case DataSetSource.CurveFit:
			_viewPlotDictionary.Add(dataset.ID, plot);
			MyGraph.Plots.Add(plot);
			break;
		case DataSetSource.PencilPrediction:
			if (!MyGraph.InputPlots.Any((Plot p) => (string)p.Label == dataset.Name))
			{
				MyGraph.InputPlots.Insert(dataset.PencilPredictionIndex, plot);
				IEnumerable<double> samples = dataset.DataPoints.Select((Point d) => d.X);
				IEnumerable<double> samples2 = dataset.DataPoints.Select((Point d) => d.Y);
				using (Buffer<double> xBuffer = BufferPool.Default.GetBuffer(samples, Unit.None))
				{
					using Buffer<double> yBuffer = BufferPool.Default.GetBuffer(samples2, Unit.None);
					WaveformInputData waveformInputData = new WaveformInputData();
					MyGraph.InputData.Insert(dataset.PencilPredictionIndex, waveformInputData);
					waveformInputData.InitializeInputData(xBuffer, yBuffer);
				}
				DatalogVerticalAxisViewModel datalogVerticalAxisViewModel = ViewModel.AxisSets.Where((DatalogVerticalAxisViewModel x) => x.ID == dataset.VerticalAxisID).SingleOrDefault();
				if (datalogVerticalAxisViewModel != null)
				{
					_pencilPredictionInfoList.Insert(dataset.PencilPredictionIndex, new PencilPredictionInfo
					{
						DatasetName = dataset.Name,
						Color = ((object)datalogVerticalAxisViewModel.TriggerColor.Color/*cast due to constrained. prefix*/).ToString(),
						VerticalAxisID = dataset.VerticalAxisID,
						SensorName = datalogVerticalAxisViewModel.Name,
						ToolTipDisplayName = datalogVerticalAxisViewModel.ToolTipDisplayName
					});
				}
				{
					foreach (InputData inputDatum in MyGraph.InputData)
					{
						MyGraph.RefreshData(inputDatum);
					}
					break;
				}
			}
			MyGraph.InputPlots[dataset.PencilPredictionIndex].Label = dataset.ID;
			break;
		case DataSetSource.Oscilloscope:
		case DataSetSource.Constant:
			break;
		}
	}

	private void RemoveDatasetPlot(DatalogDataSetViewModel dataset)
	{
		PropertyChangedEventManager.RemoveListener(dataset, this, string.Empty);
		if (_viewPlotDictionary.ContainsKey(dataset.ID))
		{
			MyGraph.Plots.Remove(_viewPlotDictionary[dataset.ID]);
			_viewPlotDictionary.Remove(dataset.ID);
		}
		else if (dataset.Source == DataSetSource.PencilPrediction && dataset.PencilPredictionIndex < MyGraph.InputData.Count)
		{
			MyGraph.InputData.RemoveAt(dataset.PencilPredictionIndex);
			MyGraph.InputPlots.RemoveAt(dataset.PencilPredictionIndex);
			_pencilPredictionInfoList.RemoveAt(dataset.PencilPredictionIndex);
		}
		MyGraph.Refresh();
	}

	private void GraphChildren_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (DatalogGraphChild newItem in e.NewItems)
			{
				AddGraphChild(newItem);
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (DatalogGraphChild oldItem in e.OldItems)
			{
				RemoveGraphChild(oldItem);
			}
			break;
		}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
		case NotifyCollectionChangedAction.Reset:
			break;
		}
	}

	private void AxisSets_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			foreach (DatalogVerticalAxisViewModel newItem in e.NewItems)
			{
				DoubleAxis doubleAxis = CreateDoubleAxis(newItem);
				if (!_viewAxisDictionary.ContainsKey(newItem.ID))
				{
					_viewAxisDictionary.Add(newItem.ID, doubleAxis);
					CreateVerticalAxisControl(newItem, doubleAxis);
				}
			}
			break;
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (DatalogVerticalAxisViewModel oldItem in e.OldItems)
			{
				RemoveVerticalAxisControl(oldItem);
			}
			int num = 0;
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children)
			{
				if ((object)typeof(DatalogVerticalAxisControl) == ((object)item).GetType())
				{
					((DatalogVerticalAxisControl)(object)item).TriggerTabPosition = num;
					num++;
				}
			}
			break;
		}
		}
		RefreshOscilloscopeMode();
	}

	private void InitializeAxesFromViewModel()
	{
		foreach (DatalogVerticalAxisViewModel axisSet in ViewModel.AxisSets)
		{
			DoubleAxis doubleAxis = CreateDoubleAxis(axisSet);
			if (!_viewAxisDictionary.ContainsKey(axisSet.ID))
			{
				_viewAxisDictionary.Add(axisSet.ID, doubleAxis);
				CreateVerticalAxisControl(axisSet, doubleAxis);
				RefreshOscilloscopeMode();
			}
		}
	}

	public DataLoggingPortal()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SetBinding(DataContextProperty, new Binding());
		((FrameworkElement)MainGraphGrid).SizeChanged += MainGraphGrid_SizeChanged;
		((FrameworkElement)this).Loaded += DataLoggingPortal_Loaded;
	}

	private void DataLoggingPortal_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			InitializeGraphChildrenFromViewModel();
			((FrameworkElement)this).Loaded -= DataLoggingPortal_Loaded;
		}
	}

	private void MainGraphGrid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		RectangleGeometry val = new RectangleGeometry();
		Size newSize = e.NewSize;
		val.Rect = new Rect(0.0, 0.0, newSize.Width, ((FrameworkElement)GraphPlaceHolderGrid).ActualHeight);
		((UIElement)CrosshairsCanvas).Clip = (Geometry)(object)val;
		Grid crosshairsGrid = CrosshairsGrid;
		Size newSize2 = e.NewSize;
		((FrameworkElement)crosshairsGrid).Width = newSize2.Width * 2.0;
		Grid crosshairsGrid2 = CrosshairsGrid;
		Size newSize3 = e.NewSize;
		((FrameworkElement)crosshairsGrid2).Height = newSize3.Height * 2.0;
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is DataLogExperimentViewModel)
			{
				ViewModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DatalogVerticalAxisViewModel)
			{
				AxesViewModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DatalogDataSetViewModel)
			{
				DatasetViewModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
		}
		return true;
	}

	private void DatasetViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSetViewModel datalogDataSetViewModel = (DatalogDataSetViewModel)sender;
		switch (e.PropertyName)
		{
		case "IsSelected":
			UpdatePlotAppearance(datalogDataSetViewModel);
			break;
		case "PlotVisibility":
		{
			Plot plot = GetPlot(datalogDataSetViewModel);
			bool flag = (int)plot.Visibility != 0;
			Visibility visibility = (Visibility)(datalogDataSetViewModel.PlotVisibility ? 1 : 0);
			if (flag != datalogDataSetViewModel.PlotVisibility)
			{
				plot.Visibility = visibility;
			}
			break;
		}
		case "Color":
		{
			Plot plot = GetPlot(datalogDataSetViewModel);
			if (plot != null)
			{
				((LinePlotRenderer)((PlotRendererGroup)plot.Renderer).PlotRenderers[0]).Stroke = (Brush)(object)datalogDataSetViewModel.Color;
				PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)((PlotRendererGroup)plot.Renderer).PlotRenderers[1];
				if (pointPlotRenderer.Stroke.Opacity > 0.0)
				{
					pointPlotRenderer.Stroke = (Brush)(object)datalogDataSetViewModel.Color;
					if (pointPlotRenderer.Fill != null)
					{
						pointPlotRenderer.Fill = (Brush)(object)datalogDataSetViewModel.Color;
					}
				}
			}
			if (datalogDataSetViewModel.Source == DataSetSource.PencilPrediction)
			{
				MyGraph.RefreshData(MyGraph.InputData[datalogDataSetViewModel.PencilPredictionIndex]);
			}
			else
			{
				MyGraph.Refresh();
			}
			break;
		}
		case "PlotPointShape":
		{
			Plot plot = GetPlot(datalogDataSetViewModel);
			if (plot != null)
			{
				PointPlotRenderer pointPlotRenderer2 = (PointPlotRenderer)((PlotRendererGroup)plot.Renderer).PlotRenderers[1];
				PointPlotRenderer pointPlotRenderer3 = CreatePointPlotRenderer(datalogDataSetViewModel.PlotPointShape, datalogDataSetViewModel.Color, 2.0, 6.0);
				pointPlotRenderer2.Shape = pointPlotRenderer3.Shape;
				pointPlotRenderer2.Stroke = pointPlotRenderer3.Stroke;
				pointPlotRenderer2.Fill = pointPlotRenderer3.Fill;
			}
			if (datalogDataSetViewModel.Source == DataSetSource.PencilPrediction)
			{
				MyGraph.RefreshData(MyGraph.InputData[datalogDataSetViewModel.PencilPredictionIndex]);
			}
			else
			{
				MyGraph.Refresh();
			}
			break;
		}
		case "VerticalAxisID":
		{
			Plot plot = GetPlot(datalogDataSetViewModel);
			if (plot != null)
			{
				plot.VerticalScale = _viewAxisDictionary[datalogDataSetViewModel.VerticalAxisID];
				if (datalogDataSetViewModel.Source == DataSetSource.PencilPrediction)
				{
					MyGraph.RefreshData(MyGraph.InputData[datalogDataSetViewModel.PencilPredictionIndex]);
				}
				else
				{
					MyGraph.Refresh();
				}
			}
			break;
		}
		case "Name":
			if (datalogDataSetViewModel.Source == DataSetSource.PencilPrediction && datalogDataSetViewModel.PencilPredictionIndex >= 0 && datalogDataSetViewModel.PencilPredictionIndex < _pencilPredictionInfoList.Count)
			{
				PencilPredictionInfo pencilPredictionInfo = _pencilPredictionInfoList[datalogDataSetViewModel.PencilPredictionIndex];
				pencilPredictionInfo.DatasetName = datalogDataSetViewModel.Name;
			}
			break;
		case "ReplaceDataPoints":
		{
			if (datalogDataSetViewModel.Source != DataSetSource.PencilPrediction || datalogDataSetViewModel.PencilPredictionIndex >= MyGraph.InputPlots.Count)
			{
				break;
			}
			MyGraph.InputData.RemoveAt(datalogDataSetViewModel.PencilPredictionIndex);
			IEnumerable<double> samples = datalogDataSetViewModel.DataPoints.Select((Point d) => d.X);
			IEnumerable<double> samples2 = datalogDataSetViewModel.DataPoints.Select((Point d) => d.Y);
			using (Buffer<double> xBuffer = BufferPool.Default.GetBuffer(samples, Unit.None))
			{
				using Buffer<double> yBuffer = BufferPool.Default.GetBuffer(samples2, Unit.None);
				WaveformInputData waveformInputData = new WaveformInputData();
				MyGraph.InputData.Insert(datalogDataSetViewModel.PencilPredictionIndex, waveformInputData);
				waveformInputData.InitializeInputData(xBuffer, yBuffer);
			}
			{
				foreach (InputData inputDatum in MyGraph.InputData)
				{
					MyGraph.RefreshData(inputDatum);
				}
				break;
			}
		}
		}
	}

	private void ViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		switch (e.PropertyName)
		{
		case "TakeSnapshot":
			ShowSnapshotDialogue();
			break;
		case "ShowPredictionDialogue":
			ShowPredictionDialogue(isEditPredictionMode: false);
			break;
		case "ShowEditPredictionDialogue":
			ShowPredictionDialogue(isEditPredictionMode: true);
			break;
		case "ToggleEditPredictionMode":
			ToggleEditPredictionMode();
			break;
		case "XAxisRange":
			GraphXAxis.Range = ViewModel.XAxisRange;
			break;
		case "Rate":
		case "RateMode":
			SetPencilPredictionSamplingInterval();
			break;
		case "IsGraphProgrammingDisabled":
			((IGraphProgrammingWindow)VisualTreeWalker.FindAncestorOfType<StudioWindow>((DependencyObject)(object)this))?.SetGraphProgrammingSheetVisibility(ViewModel.IsGraphProgrammingDisabled);
			break;
		case "ClearOscilloscopeData":
		{
			foreach (Plot plot in OscilloscopeGraph.Plots)
			{
				((LinePlotRenderer)plot.Renderer).Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
				plot.Visibility = (Visibility)1;
			}
			break;
		}
		case "ReplaceDataPoints":
			MyGraph.Refresh();
			break;
		case "EditPencilPredictionMode":
			RemoveUnneededPencilPredictionPlots();
			break;
		}
	}

	private void RemoveUnneededPencilPredictionPlots()
	{
		if (!ViewModel.EditPencilPredictionMode && MyGraph.InputPlots.Count > MyGraph.InputData.Count)
		{
			_pencilPredictionInfoList.RemoveAt(_pencilPredictionInfoList.Count - 1);
			MyGraph.InputPlots.RemoveAt(MyGraph.InputPlots.Count - 1);
			CreatePencilPredictionMode = false;
			MyGraph.DefaultInteraction = GraphInteraction.None;
			TogglePencilCursor(pencilOn: false);
		}
	}

	private void AxesViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "Range":
		case "Unit":
		case "TriggerColor":
		case "BlockDefinition":
		case "IsAutoScale":
			ModifyVerticalAxisControl((DatalogVerticalAxisViewModel)sender);
			RefreshOscilloscopeMode();
			break;
		}
	}

	private void RefreshOscilloscopeMode()
	{
		if (ViewModel.IsOscilloscopeMode)
		{
			ViewModel.DataService.StartOscilloscopeMode();
		}
	}

	private Plot GetPlot(DatalogDataSetViewModel dataset)
	{
		Plot result = null;
		if (dataset.Source == DataSetSource.PencilPrediction)
		{
			result = MyGraph.InputPlots[dataset.PencilPredictionIndex];
		}
		else if (_viewPlotDictionary.ContainsKey(dataset.ID))
		{
			result = _viewPlotDictionary[dataset.ID];
		}
		return result;
	}

	private void UpdatePlotAppearance(DatalogDataSetViewModel dataset)
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		DoubleCollection strokeDashArray = null;
		double size = ((!dataset.IsSelected) ? 6.0 : 9.0);
		double strokeThickness;
		switch (dataset.Source)
		{
		case DataSetSource.Acquired:
			if (dataset.IsSelected)
			{
				strokeThickness = 5.0;
				DoubleCollection val5 = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val5).Add(1.0);
				((PresentationFrameworkCollection<double>)(object)val5).Add(0.0);
				strokeDashArray = val5;
			}
			else
			{
				strokeThickness = 2.0;
				DoubleCollection val6 = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val6).Add(1.0);
				((PresentationFrameworkCollection<double>)(object)val6).Add(0.0);
				strokeDashArray = val6;
			}
			break;
		case DataSetSource.Calculated:
			if (dataset.IsSelected)
			{
				strokeThickness = 5.0;
				DoubleCollection val3 = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val3).Add(2.5);
				((PresentationFrameworkCollection<double>)(object)val3).Add(0.5);
				((PresentationFrameworkCollection<double>)(object)val3).Add(0.5);
				((PresentationFrameworkCollection<double>)(object)val3).Add(0.5);
				strokeDashArray = val3;
			}
			else
			{
				strokeThickness = 2.0;
				DoubleCollection val4 = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val4).Add(5.0);
				((PresentationFrameworkCollection<double>)(object)val4).Add(1.0);
				((PresentationFrameworkCollection<double>)(object)val4).Add(1.0);
				((PresentationFrameworkCollection<double>)(object)val4).Add(1.0);
				strokeDashArray = val4;
			}
			break;
		case DataSetSource.CurveFit:
		{
			strokeThickness = 1.0;
			DoubleCollection val7 = new DoubleCollection();
			((PresentationFrameworkCollection<double>)(object)val7).Add(1.0);
			((PresentationFrameworkCollection<double>)(object)val7).Add(0.0);
			strokeDashArray = val7;
			break;
		}
		case DataSetSource.FormulaPrediction:
		case DataSetSource.PencilPrediction:
			if (dataset.IsSelected)
			{
				strokeThickness = 5.0;
				DoubleCollection val = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val).Add(2.5);
				((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
				strokeDashArray = val;
			}
			else
			{
				strokeThickness = 2.0;
				DoubleCollection val2 = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val2).Add(5.0);
				((PresentationFrameworkCollection<double>)(object)val2).Add(2.0);
				strokeDashArray = val2;
			}
			break;
		default:
			strokeThickness = 0.0;
			break;
		}
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)GetPlotRenderer(dataset, 0);
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)GetPlotRenderer(dataset, 1);
		PointPlotRenderer pointPlotRenderer2 = CreatePointPlotRenderer(dataset.PlotPointShape, dataset.Color, 2.0, size);
		if (linePlotRenderer != null && pointPlotRenderer != null)
		{
			linePlotRenderer.StrokeThickness = strokeThickness;
			linePlotRenderer.StrokeDashArray = strokeDashArray;
			pointPlotRenderer.Shape = pointPlotRenderer2.Shape;
		}
		if (dataset.Source == DataSetSource.PencilPrediction)
		{
			MyGraph.RefreshData(MyGraph.InputData[dataset.PencilPredictionIndex]);
		}
	}

	private PlotRenderer GetPlotRenderer(DatalogDataSetViewModel dataset, int index)
	{
		PlotRendererGroup plotRendererGroup = null;
		if (dataset.Source == DataSetSource.PencilPrediction)
		{
			plotRendererGroup = (PlotRendererGroup)MyGraph.InputPlots[dataset.PencilPredictionIndex].Renderer;
		}
		else if (_viewPlotDictionary.ContainsKey(dataset.ID))
		{
			plotRendererGroup = (PlotRendererGroup)_viewPlotDictionary[dataset.ID].Renderer;
		}
		if (plotRendererGroup != null && index < plotRendererGroup.PlotRenderers.Count)
		{
			return plotRendererGroup.PlotRenderers[index];
		}
		return null;
	}

	private void SetPencilPredictionSamplingInterval()
	{
		double num = ConfiguredValueUtilities.DoubleParse(ViewModel.Rate);
		if (ViewModel.RateMode == DatalogRateMode.SamplesPerSecond)
		{
			InputData.SetDataInterval((DependencyObject)(object)GraphXAxis, 1.0 / num);
		}
		else
		{
			InputData.SetDataInterval((DependencyObject)(object)GraphXAxis, num);
		}
	}

	private static DoubleAxis CreateDoubleAxis(DatalogVerticalAxisViewModel axisViewModel)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		DoubleAxis doubleAxis = new DoubleAxis();
		doubleAxis.Range = axisViewModel.Range;
		doubleAxis.Adjuster = RangeAdjuster.None;
		doubleAxis.Orientation = axisViewModel.Orientation;
		doubleAxis.LabelVisibility = (Visibility)1;
		doubleAxis.Label = axisViewModel.ID;
		doubleAxis.MajorGridLines = new GridLines();
		doubleAxis.MajorGridLines.Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
		doubleAxis.MajorDivisions = new RangeLabeledDivisions
		{
			TickBrush = (Brush)(object)axisViewModel.TriggerColor,
			TickSize = new Size(2.0, 5.0)
		};
		doubleAxis.MajorDivisions.LabelPresenter = new MyLabelPresenter();
		doubleAxis.MinorDivisions = new RangeDivisions
		{
			TickBrush = (Brush)(object)axisViewModel.TriggerColor
		};
		doubleAxis.BaselineStroke = (Brush)(object)axisViewModel.TriggerColor;
		doubleAxis.BaselineStrokeThickness = 2.0;
		return doubleAxis;
	}

	private static DoubleAxis CloneDoubleAxis(DoubleAxis originalAxis)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		DoubleAxis doubleAxis = new DoubleAxis();
		doubleAxis.Range = originalAxis.Range;
		doubleAxis.Adjuster = RangeAdjuster.None;
		doubleAxis.Orientation = originalAxis.Orientation;
		doubleAxis.Label = originalAxis.Label;
		doubleAxis.MajorGridLines = originalAxis.MajorGridLines;
		doubleAxis.MajorDivisions = originalAxis.MajorDivisions;
		doubleAxis.MinorDivisions = originalAxis.MinorDivisions;
		doubleAxis.BaselineStroke = originalAxis.BaselineStroke;
		return doubleAxis;
	}

	private void CreateVerticalAxisControl(DatalogVerticalAxisViewModel verticalAxisViewModel, DoubleAxis axis)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		PropertyChangedEventManager.AddListener(verticalAxisViewModel, this, string.Empty);
		DatalogVerticalAxisControl datalogVerticalAxisControl = new DatalogVerticalAxisControl();
		datalogVerticalAxisControl.ParentGraph = MyGraph;
		datalogVerticalAxisControl.ViewModel = verticalAxisViewModel;
		datalogVerticalAxisControl.Axis = axis;
		datalogVerticalAxisControl.AxisID = verticalAxisViewModel.ID;
		((ToggleButton)datalogVerticalAxisControl.AutoScaleCheckBox).IsChecked = verticalAxisViewModel.IsAutoScale;
		((FrameworkElement)datalogVerticalAxisControl).Margin = new Thickness(0.0, 3.0, 0.0, 3.0);
		datalogVerticalAxisControl.TriggerTabPosition = ViewModel.VerticalAxesList.Count - 1;
		Binding val = new Binding("IsTrigger0Enabled");
		val.Source = verticalAxisViewModel;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.IsTrigger0EnabledProperty, val);
		val = new Binding("IsTrigger1Enabled");
		val.Source = verticalAxisViewModel;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.IsTrigger1EnabledProperty, val);
		val = new Binding("Trigger0Value");
		val.Source = verticalAxisViewModel;
		val.Mode = (BindingMode)3;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.Trigger0ValueProperty, val);
		val = new Binding("Trigger1Value");
		val.Source = verticalAxisViewModel;
		val.Mode = (BindingMode)3;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.Trigger1ValueProperty, val);
		val = new Binding("TriggerColor");
		val.Source = verticalAxisViewModel;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.TriggerColorProperty, val);
		val = new Binding("TriggerLock");
		val.Source = verticalAxisViewModel;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.TriggerLockProperty, val);
		val = new Binding("EnabledZoneSymbol0");
		val.Source = verticalAxisViewModel;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.EnabledZoneSymbol0Property, val);
		val = new Binding("EnabledZoneSymbol1");
		val.Source = verticalAxisViewModel;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.EnabledZoneSymbol1Property, val);
		val = new Binding("EnabledZoneSymbol2");
		val.Source = verticalAxisViewModel;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.EnabledZoneSymbol2Property, val);
		val = new Binding("ShowEnabledTriggers");
		val.Source = verticalAxisViewModel;
		((FrameworkElement)datalogVerticalAxisControl).SetBinding(DatalogVerticalAxisControl.ShowEnabledTriggersProperty, val);
		((FrameworkElement)datalogVerticalAxisControl).DataContext = verticalAxisViewModel;
		foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children)
		{
			FrameworkElement val2 = item;
			Thickness margin = val2.Margin;
			double num = margin.Left + _axisWidth + _axisMargin;
			Thickness margin2 = val2.Margin;
			double top = margin2.Top;
			Thickness margin3 = val2.Margin;
			double right = margin3.Right;
			Thickness margin4 = val2.Margin;
			val2.Margin = new Thickness(num, top, right, margin4.Bottom);
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children).Add((UIElement)(object)datalogVerticalAxisControl);
		if (_viewAxisDictionary.ContainsKey(verticalAxisViewModel.ID) && !MyGraph.Axes.Contains(_viewAxisDictionary[verticalAxisViewModel.ID]))
		{
			MyGraph.Axes.Add(_viewAxisDictionary[verticalAxisViewModel.ID]);
		}
	}

	private void RemoveVerticalAxisControl(DatalogVerticalAxisViewModel verticalAxisViewModel)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		string iD = verticalAxisViewModel.ID;
		int num = 0;
		bool flag = false;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children)
		{
			if ((object)((object)item).GetType() == typeof(DatalogVerticalAxisControl) && ((DatalogVerticalAxisControl)(object)item).AxisID == iD)
			{
				flag = true;
				break;
			}
			num++;
		}
		if (flag)
		{
			PropertyChangedEventManager.RemoveListener(verticalAxisViewModel, this, string.Empty);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children).RemoveAt(num);
			if (_viewAxisDictionary.ContainsKey(iD))
			{
				MyGraph.Axes.Remove(_viewAxisDictionary[iD]);
				_viewAxisDictionary.Remove(iD);
			}
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				Thickness margin = ((FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children)[num2]).Margin;
				((FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children)[num2]).Margin = new Thickness(margin.Left - (_axisWidth + _axisMargin), margin.Top, margin.Right, margin.Bottom);
			}
		}
	}

	private void ModifyVerticalAxisControl(DatalogVerticalAxisViewModel axisViewModel)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		DatalogVerticalAxisControl datalogVerticalAxisControl = null;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children)
		{
			if ((object)((object)item).GetType() == typeof(DatalogVerticalAxisControl) && ((DatalogVerticalAxisControl)(object)item).AxisID == axisViewModel.ID)
			{
				datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)item;
				break;
			}
		}
		if (datalogVerticalAxisControl != null)
		{
			datalogVerticalAxisControl.Axis.Range = axisViewModel.Range;
			datalogVerticalAxisControl.Axis.MajorDivisions = new RangeLabeledDivisions
			{
				TickBrush = (Brush)(object)axisViewModel.TriggerColor,
				TickSize = new Size(2.0, 5.0)
			};
			datalogVerticalAxisControl.Axis.MajorDivisions.LabelPresenter = new MyLabelPresenter();
			datalogVerticalAxisControl.Axis.MinorDivisions = new RangeDivisions
			{
				TickBrush = (Brush)(object)axisViewModel.TriggerColor
			};
			datalogVerticalAxisControl.Axis.BaselineStroke = (Brush)(object)axisViewModel.TriggerColor;
			datalogVerticalAxisControl.Axis.BaselineStrokeThickness = 2.0;
			((ToggleButton)datalogVerticalAxisControl.AutoScaleCheckBox).IsChecked = axisViewModel.IsAutoScale;
		}
	}

	private void InitializeHorizontalAxisControl()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		DoubleAxis graphXAxis = GraphXAxis;
		graphXAxis.Orientation = (Orientation)1;
		graphXAxis.Name = "xAxis";
		graphXAxis.Range = ViewModel.XAxisRange;
		graphXAxis.Adjuster = RangeAdjuster.None;
		graphXAxis.Orientation = (Orientation)1;
		graphXAxis.Label = "Label";
		graphXAxis.LabelVisibility = (Visibility)1;
		graphXAxis.MajorGridLines = new GridLines();
		graphXAxis.MajorGridLines.Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
		graphXAxis.MajorDivisions = new RangeLabeledDivisions
		{
			TickBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)77, (byte)99, (byte)99)),
			TickSize = new Size(2.0, 6.0)
		};
		graphXAxis.MinorDivisions = new RangeDivisions
		{
			TickBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)77, (byte)99, (byte)99)),
			TickSize = new Size(2.0, 4.0)
		};
		XAxis.Axis.MajorDivisions.LabelPresenter = new SecondsLabelPresenter();
		graphXAxis.BaselineStroke = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)77, (byte)99, (byte)99));
		graphXAxis.BaselineStrokeThickness = 2.0;
		SetPencilPredictionSamplingInterval();
		XAxis.Axis = graphXAxis;
		XAxis.ViewModel = ViewModel;
		((ScalePresenter)XAxis.ScaleRegionPanel.RegionChildren[0]).ToolTipMinimumValueLabel = Datalogging.TooltipMinimumValue;
		((ScalePresenter)XAxis.ScaleRegionPanel.RegionChildren[0]).ToolTipMaximumValueLabel = Datalogging.TooltipMaximumValue;
		((ScalePresenter)XAxis.ScaleRegionPanel.RegionChildren[0]).ContextHelpIdProperty = AttachedProperties.HelpIdProperty;
	}

	private LinePlotRenderer CreatePlotSelectionRenderer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		LinePlotRenderer linePlotRenderer = new LinePlotRenderer();
		linePlotRenderer.StrokeThickness = 12.0;
		linePlotRenderer.Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
		return linePlotRenderer;
	}

	public void CreatePencilPredictionPlot(string predictionName, DatalogVerticalAxisViewModel axisViewModel, bool createPencilPredictionMode)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		if (axisViewModel != null)
		{
			if (MyGraph.InputPlots.Count > MyGraph.InputData.Count)
			{
				_pencilPredictionInfoList.RemoveAt(_pencilPredictionInfoList.Count - 1);
				MyGraph.InputPlots.RemoveAt(MyGraph.InputPlots.Count - 1);
			}
			_pencilPredictionInfoList.Add(new PencilPredictionInfo
			{
				DatasetName = predictionName,
				Color = ((object)axisViewModel.TriggerColor.Color/*cast due to constrained. prefix*/).ToString(),
				VerticalAxisID = axisViewModel.ID,
				SensorName = axisViewModel.Name,
				ToolTipDisplayName = axisViewModel.ToolTipDisplayName
			});
			LinePlotRenderer linePlotRenderer = new LinePlotRenderer();
			linePlotRenderer.Stroke = (Brush)(object)axisViewModel.TriggerColor;
			linePlotRenderer.StrokeThickness = 2.0;
			DoubleCollection val = new DoubleCollection();
			((PresentationFrameworkCollection<double>)(object)val).Add(5.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(2.0);
			linePlotRenderer.StrokeDashArray = val;
			PointPlotRenderer item = CreatePointPlotRenderer(DatalogPointShape.NoStyle, new SolidColorBrush(Colors.Transparent), 3.0, 13.0);
			PlotRendererGroup plotRendererGroup = new PlotRendererGroup();
			plotRendererGroup.PlotRenderers.Add(linePlotRenderer);
			plotRendererGroup.PlotRenderers.Add(item);
			Plot plot = new Plot();
			plot.Renderer = plotRendererGroup;
			plot.HorizontalScale = (DoubleAxis)MyGraph.Axes[0];
			plot.VerticalScale = _viewAxisDictionary[axisViewModel.ID];
			plot.Label = predictionName;
			double num = ViewModel.DataService.Rate;
			if (ViewModel.RateMode == DatalogRateMode.SamplesPerSecond)
			{
				num = 1.0 / num;
			}
			plot.DataInterval = num;
			MyGraph.InputPlots.Add(plot);
			if (!MyGraph.Axes.Contains(_viewAxisDictionary[axisViewModel.ID]))
			{
				MyGraph.Axes.Add(_viewAxisDictionary[axisViewModel.ID]);
			}
			if (createPencilPredictionMode)
			{
				CreatePencilPredictionMode = true;
				MyGraph.DefaultInteraction = GraphEditInteraction.EditWaveform;
				TogglePencilCursor(pencilOn: true);
				MyGraph.SelectedPlot = null;
				ViewModel.SetDataSetSelection(string.Empty);
			}
			else
			{
				MyGraph.SelectedPlot = plot;
			}
		}
	}

	private void AddGraphChild(DatalogGraphChild graphChild)
	{
		switch (graphChild.GraphChildType)
		{
		case DatalogGraphChildType.Annotation:
			CreateAnnotationView((DatalogAnnotation)graphChild);
			break;
		case DatalogGraphChildType.MultiPlotCursor:
			CreateMultiPlotCursorView((DatalogMultiPlotCursor)graphChild);
			break;
		case DatalogGraphChildType.RangeCursor:
			CreateRangeCursorView((DatalogRangeCursor)graphChild);
			break;
		}
	}

	private void RemoveGraphChild(DatalogGraphChild graphChild)
	{
		if (_graphChildrenViewDictionary.ContainsKey(graphChild))
		{
			List<object> list = _graphChildrenViewDictionary[graphChild];
			foreach (object item in list)
			{
				if ((object)item.GetType() == typeof(MultiPlotCursorWindowControl))
				{
					((MultiPlotCursorWindowControl)item).CleanUpStuffBeforeRemoving();
				}
				else if ((object)item.GetType() == typeof(RangeCursorWindowControl))
				{
					((RangeCursorWindowControl)item).CleanUpStuffBeforeRemoving();
				}
				MyGraph.Children.Remove(item);
			}
		}
		_graphChildrenViewDictionary.Remove(graphChild);
	}

	private void PlotAreaMouseMove(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		_lastMoveEvent = e;
		WritableGraph writableGraph = (WritableGraph)sender;
		Point plotAreaPosition = writableGraph.GetPlotAreaPosition(e);
		Point relativePosition = writableGraph.ScreenToRelative(plotAreaPosition);
		Canvas.SetTop((UIElement)(object)CrosshairsGrid, plotAreaPosition.Y - ((FrameworkElement)CrosshairsGrid).Height / 2.0);
		Grid crosshairsGrid = CrosshairsGrid;
		double x = plotAreaPosition.X;
		double num = ((FrameworkElement)CrosshairsGrid).Width / 2.0;
		Thickness margin = ((FrameworkElement)GraphPlaceHolderGrid).Margin;
		Canvas.SetLeft((UIElement)(object)crosshairsGrid, x - (num - margin.Left));
		if (_customCursor != null)
		{
			Point position = _lastMoveEvent.GetPosition((UIElement)(object)_cursorAdorner.Canvas);
			UIElement customCursor = _customCursor;
			double x2 = position.X;
			Point cursorOffset = _cursorAdorner.CursorOffset;
			Canvas.SetLeft(customCursor, x2 - cursorOffset.X);
			UIElement customCursor2 = _customCursor;
			double y = position.Y;
			Point cursorOffset2 = _cursorAdorner.CursorOffset;
			Canvas.SetTop(customCursor2, y - cursorOffset2.Y);
		}
		bool flag = IsMouseOnGraphChild(relativePosition);
		if (!_isMouseLeftButtonDown)
		{
			if (flag)
			{
				ToggleCustomCursor(enableCustomCursor: false);
			}
			else if (_isMouseOnGraphChildCache && !flag)
			{
				ToggleCustomCursor(enableCustomCursor: true);
			}
		}
		_isMouseOnGraphChildCache = flag;
	}

	private bool IsMouseOnGraphChild(Point relativePosition)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		if (MyGraph.Children.Count > 0)
		{
			double num = (XAxis.Range.Maximum - XAxis.Range.Minimum) * relativePosition.X + XAxis.Range.Minimum;
			foreach (object child in MyGraph.Children)
			{
				Type type = child.GetType();
				if ((object)type == typeof(RangeCursor))
				{
					double num2 = (double)((RangeCursor)child).ActualHorizontalRange.GetMinimum();
					double num3 = (double)((RangeCursor)child).ActualHorizontalRange.GetMaximum();
					Point val = MyGraph.RelativeToScreen(new Point(num2, 0.0));
					double x = val.X;
					Point val2 = MyGraph.RelativeToScreen(new Point(num3, 0.0));
					double x2 = val2.X;
					Size plotAreaSize = MyGraph.GetPlotAreaSize();
					double num4 = x - 34.0;
					double num5 = x2 + 34.0;
					double x3;
					if (num4 >= 0.0)
					{
						Point val3 = MyGraph.ScreenToRelative(new Point(num4, 0.0));
						x3 = val3.X;
					}
					else
					{
						Point val4 = MyGraph.ScreenToRelative(new Point(x, 0.0));
						x3 = val4.X;
					}
					double x4;
					if (num5 <= plotAreaSize.Width)
					{
						Point val5 = MyGraph.ScreenToRelative(new Point(num5, 0.0));
						x4 = val5.X;
					}
					else
					{
						Point val6 = MyGraph.ScreenToRelative(new Point(x2, 0.0));
						x4 = val6.X;
					}
					if (num >= x3 && num <= x4)
					{
						return true;
					}
				}
				else if ((object)type == typeof(MultiPlotCursor))
				{
					double num6 = (double)((MultiPlotCursor)child).AxisValue;
					if (Math.Abs(num - num6) < 0.01)
					{
						return true;
					}
				}
				else if (((object)type == typeof(AnnotationControl) || (object)type == typeof(MultiPlotCursorWindowControl) || (object)type == typeof(RangeCursorWindowControl)) && ((IDatalogGraphChild)child).IsMouseOnMe)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void PlotAreaMouseLeave(object sender, MouseEventArgs e)
	{
		_ = (WritableGraph)sender;
		((UIElement)CrosshairsCanvas).Visibility = (Visibility)1;
		if (_setPanMode)
		{
			TogglePanCursor(panOn: false);
		}
		else if (EditPencilPredictionMode)
		{
			TogglePencilCursor(pencilOn: false);
		}
	}

	private void PlotAreaMouseEnter(object sender, MouseEventArgs e)
	{
		_ = (WritableGraph)sender;
		((UIElement)CrosshairsCanvas).Visibility = (Visibility)0;
		if (_setPanMode)
		{
			SetPanMode(isEnabled: true);
		}
		if (EditPencilPredictionMode)
		{
			TogglePencilCursor(pencilOn: true);
		}
	}

	private void ShowSnapshotDialogue()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		PngEncoder encoder = new PngEncoder();
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return;
		}
		IUserInterface exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.GetExportedValue<IUserInterface>();
		Grid editorGrid = (from grid in VisualTreeWalker.FindVisualChildren<Grid>(exportedValue.ActiveRootVisual)
			where ((FrameworkElement)grid).Name == "_editorGrid"
			select grid).FirstOrDefault();
		Grid activityGrid = null;
		if (editorGrid == null)
		{
			return;
		}
		activityGrid = (from grid in VisualTreeWalker.FindVisualChildren<Grid>((DependencyObject)(object)editorGrid)
			where ((FrameworkElement)grid).Name == "_activityGrid"
			select grid).FirstOrDefault();
		if (activityGrid != null)
		{
			((UIElement)activityGrid).Visibility = (Visibility)1;
		}
		((UIElement)editorGrid).UpdateLayout();
		WriteableBitmap val = new WriteableBitmap((UIElement)(object)editorGrid, (Transform)null);
		val.Invalidate();
		ExtendedImage image = val.ToImage();
		X3SaveFileDialog sfd = new X3SaveFileDialog(Client)
		{
			Filter = FileFilters.PNGFile
		};
		sfd.ShowDialog((bool result) =>
		{
			try
			{
				if (result)
				{
					using (Stream stream = sfd.OpenFile())
					{
						encoder.Encode(image, stream);
						return;
					}
				}
			}
			catch (Exception value)
			{
				Console.Error.WriteLine(value);
			}
			finally
			{
				if (editorGrid != null)
				{
					if (activityGrid != null)
					{
						((UIElement)activityGrid).Visibility = (Visibility)0;
					}
					((UIElement)editorGrid).UpdateLayout();
				}
			}
		});
	}

	private void ShowPredictionDialogue(bool isEditPredictionMode)
	{
		ViewModel.DataService.TransactionManager.BeginAsyncTransaction("Start Prediction Dialog", this);
		ViewModel.DataService.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.NestedTransactions);
		PredictionChildWindow predictionChildWindow = new PredictionChildWindow(this, ViewModel, MyGraph, isEditPredictionMode);
		predictionChildWindow.Show();
	}

	public void ToggleEditPredictionMode()
	{
		EditPencilPredictionMode = !EditPencilPredictionMode;
		if (EditPencilPredictionMode)
		{
			if (MyGraph.InputPlots.Count > 0)
			{
				MyGraph.DefaultInteraction = GraphEditInteraction.EditWaveform;
				MyGraph.SelectedPlot = MyGraph.InputPlots[0];
			}
			TogglePencilCursor(pencilOn: true);
		}
		else
		{
			MyGraph.DefaultInteraction = GraphInteraction.None;
			TogglePencilCursor(pencilOn: false);
		}
	}

	private void CreateMultiPlotCursorView(DatalogMultiPlotCursor cursorModel)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		MultiPlotCursor multiPlotCursor = new MultiPlotCursor();
		multiPlotCursor.LabelVisibility = (Visibility)1;
		multiPlotCursor.ValueLabelVisibility = (Visibility)1;
		multiPlotCursor.CrosshairBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)65, (byte)65, (byte)65));
		multiPlotCursor.CrosshairThickness = 2.0;
		multiPlotCursor.SnapToData = false;
		multiPlotCursor.TargetSize = new Size(0.0, 0.0);
		MyGraph.Children.Add(multiPlotCursor);
		if (!cursorModel.IsNew)
		{
			multiPlotCursor.SetRelativePosition(cursorModel.RelativePosition);
		}
		MultiPlotCursorWindowControl item = new MultiPlotCursorWindowControl(this, cursorModel, multiPlotCursor);
		MyGraph.Children.Add(item);
		List<object> list = new List<object>();
		list.Add(multiPlotCursor);
		list.Add(item);
		_graphChildrenViewDictionary.Add(cursorModel, list);
	}

	private void CreateRangeCursorView(DatalogRangeCursor cursorModel)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		RangeCursor rangeCursor = new RangeCursor();
		rangeCursor.LabelVisibility = (Visibility)1;
		rangeCursor.ValueLabelVisibility = (Visibility)1;
		rangeCursor.FillBrush = (Brush)new SolidColorBrush(Color.FromArgb((byte)77, (byte)245, byte.MaxValue, (byte)87));
		rangeCursor.IsFillHitTestVisible = true;
		GradientStopCollection val = new GradientStopCollection();
		GradientStop val2 = new GradientStop();
		val2.Color = Color.FromArgb(byte.MaxValue, (byte)178, (byte)178, (byte)178);
		val2.Offset = 0.49;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		val2 = new GradientStop();
		val2.Color = Color.FromArgb(byte.MaxValue, (byte)65, (byte)65, (byte)65);
		val2.Offset = 0.5;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		rangeCursor.CrosshairBrush = (Brush)new LinearGradientBrush(val, 0.0);
		rangeCursor.CrosshairThickness = 2.0;
		LayeredGraph.SetPosition((DependencyObject)(object)rangeCursor, GraphLayerPosition.BelowPlots);
		MyGraph.Children.Add(rangeCursor);
		if (!cursorModel.IsNew)
		{
			Range<double> relativeHorizontalRange = new Range<double>(cursorModel.RelativeHorizontalRange.Item1, cursorModel.RelativeHorizontalRange.Item2);
			rangeCursor.SetRelativeHorizontalRange(relativeHorizontalRange);
		}
		RangeCursorWindowControl item = new RangeCursorWindowControl(this, cursorModel, rangeCursor);
		MyGraph.Children.Add(item);
		List<object> list = new List<object>();
		list.Add(rangeCursor);
		list.Add(item);
		_graphChildrenViewDictionary.Add(cursorModel, list);
	}

	private void CreateAnnotationView(DatalogAnnotation annotationModel)
	{
		AnnotationControl item = new AnnotationControl(this, annotationModel);
		MyGraph.Children.Add(item);
		List<object> list = new List<object>();
		list.Add(item);
		_graphChildrenViewDictionary.Add(annotationModel, list);
	}

	private void ConfigInfoDeleteButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((DatalogExpPortConfigInfoViewModel)((FrameworkElement)(Button)sender).DataContext).RemoveConfigInfo();
	}

	private bool DoesPencilPredictionAlreadyExist(int index)
	{
		foreach (DatalogDataSetViewModel pencilPredictionDataset in PencilPredictionDatasets)
		{
			if (pencilPredictionDataset.PencilPredictionIndex == index)
			{
				return true;
			}
		}
		return false;
	}

	private void MyGraph_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		_isMouseLeftButtonDown = false;
		if (_setPanMode)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children)
			{
				if ((object)((object)item).GetType() == typeof(DatalogVerticalAxisControl))
				{
					((DatalogVerticalAxisControl)(object)item).SetDragMode(isDragMode: false);
				}
				foreach (DatalogDataSetViewModel dataSet in ViewModel.DataSets)
				{
					UpdatePlotAppearance(dataSet);
				}
			}
			return;
		}
		int num = -1;
		if (CreatePencilPredictionMode || EditPencilPredictionMode)
		{
			num = FindSelectedPlotIndexinInputPlots(MyGraph.SelectedPlot);
			if (num > -1 && num < MyGraph.InputData.Count)
			{
				PencilPredictionInfo predictionInfoList = _pencilPredictionInfoList[num];
				List<Point> pencilPredictionData = GetPencilPredictionData(num);
				ViewModel.CreatePencilPredictionDataSet(predictionInfoList, pencilPredictionData, num);
			}
		}
		if (CreatePencilPredictionMode)
		{
			CreatePencilPredictionMode = !CreatePencilPredictionMode;
			MyGraph.DefaultInteraction = GraphInteraction.None;
			MyGraph.DefaultInteraction = GraphEditInteraction.EditWaveform;
			TogglePencilCursor(pencilOn: true);
		}
	}

	private Point InterpolatedPoint(Point p0, Point p1, double x)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		double num = p0.Y + (p1.Y - p0.Y) * ((x - p0.X) / (p1.X - p0.X));
		return new Point(x, num);
	}

	private void MyGraph_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		_isMouseLeftButtonDown = true;
		if (_setPanMode)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)MainGraphGrid).Children)
			{
				if ((object)((object)item).GetType() == typeof(DatalogVerticalAxisControl))
				{
					((DatalogVerticalAxisControl)(object)item).SetDragMode(isDragMode: true);
				}
			}
			foreach (Plot plot in MyGraph.Plots)
			{
				((LinePlotRenderer)((PlotRendererGroup)plot.Renderer).PlotRenderers[0]).StrokeThickness = 1.0;
			}
			{
				foreach (Plot inputPlot in MyGraph.InputPlots)
				{
					((LinePlotRenderer)((PlotRendererGroup)inputPlot.Renderer).PlotRenderers[0]).StrokeThickness = 1.0;
				}
				return;
			}
		}
		if (ViewModel.ExperimentRunning)
		{
			return;
		}
		IPlot selectedPlot = null;
		if (CreatePencilPredictionMode || EditPencilPredictionMode)
		{
			selectedPlot = MyGraph.SelectedPlot;
		}
		else
		{
			Point plotAreaPosition = MyGraph.GetPlotAreaPosition((MouseEventArgs)(object)e);
			selectedPlot = MyGraph.GetPlotAt(plotAreaPosition);
		}
		if (selectedPlot != null)
		{
			DatalogDataSetViewModel datalogDataSetViewModel = ViewModel.DataSets.Where((DatalogDataSetViewModel x) => x.ID == selectedPlot.Label.ToString()).SingleOrDefault();
			if (datalogDataSetViewModel != null)
			{
				ViewModel.SetDataSetSelection(datalogDataSetViewModel.ID);
			}
		}
		else
		{
			ViewModel.SetDataSetSelection(string.Empty);
		}
	}

	private int FindSelectedPlotIndexinInputPlots(Plot plot)
	{
		if (plot != null)
		{
			int num = 0;
			foreach (Plot inputPlot in MyGraph.InputPlots)
			{
				if (plot == inputPlot)
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	public List<Point> GetPencilPredictionData(int index)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (index < Enumerable.Count(MyGraph.InputData))
		{
			ReadOnlyCollection<IBuffer> data = MyGraph.InputData[index].GetData();
			List<double> list = ((Buffer<double>)data[0]).ToList();
			List<double> list2 = ((Buffer<double>)data[1]).ToList();
			List<Point> list3 = new List<Point>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				Point item = default;
				item.X = Math.Round(list[i], 3);
				item.Y = Math.Round(list2[i], 2);
				list3.Add(item);
			}
			Point val = list3[0];
			if (val.X < 0.0)
			{
				int j;
				for (j = 0; j < list3.Count; j++)
				{
					Point val2 = list3[j];
					if (val2.X >= 0.0)
					{
						break;
					}
				}
				return list3.GetRange(j, list3.Count - j);
			}
			return list3;
		}
		return null;
	}

	public void ZoomMinus()
	{
		using IActiveTransaction activeTransaction = ViewModel.DataService.TransactionManager.BeginTransaction("ZoomMinus", TransactionPurpose.User);
		MyGraph.Zoom(-0.1, -0.1, 1.2, 1.2);
		activeTransaction.Commit();
	}

	public void ZoomPlus()
	{
		if (ViewModel.XAxisRange.Maximum - ViewModel.XAxisRange.Minimum > 0.05)
		{
			using (IActiveTransaction activeTransaction = ViewModel.DataService.TransactionManager.BeginTransaction("ZoomPlus", TransactionPurpose.User))
			{
				MyGraph.Zoom(0.1, 0.1, 0.8, 0.8);
				activeTransaction.Commit();
			}
		}
	}

	public void ZoomToFit()
	{
		using IActiveTransaction activeTransaction = ViewModel.DataService.TransactionManager.BeginTransaction("ZoomToFit", TransactionPurpose.User);
		MyGraph.ZoomToFit();
		activeTransaction.Commit();
	}

	public void SetPanMode(bool isEnabled)
	{
		if (isEnabled)
		{
			MyGraph.DefaultInteraction = GraphInteraction.Pan;
			TogglePanCursor(panOn: true);
			_setPanMode = true;
		}
		else
		{
			MyGraph.DefaultInteraction = GraphInteraction.None;
			TogglePanCursor(panOn: false);
			TogglePencilCursor(pencilOn: false);
			_setPanMode = false;
		}
	}

	private void TogglePanCursor(bool panOn)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if (panOn)
		{
			((FrameworkElement)this).Cursor = Cursors.None;
			Point? val = new Point(8.0, 8.0);
			BitmapImage source = new BitmapImage(new Uri("/NationalInstruments.X3.DataLogExperiment.Views;component/DataLoggingPortal/Resources/Pan_32x32.png", UriKind.Relative));
			if (CustomCursor != null)
			{
				((Image)CustomCursor).Source = (ImageSource)(object)source;
				return;
			}
			X3Log.DebugLog.Assert(_cursorAdorner == null, "Warning: ChangeCursor. Should not already have cursor adorner");
			if (_cursorAdorner == null)
			{
				AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)MyGraph);
				_cursorAdorner = new CustomCursorAdorner((FrameworkElement)(object)MyGraph);
				adornerLayer.Add(_cursorAdorner);
			}
			Image val2 = new Image();
			((FrameworkElement)val2).Cursor = Cursors.None;
			val2.Source = (ImageSource)(object)source;
			((FrameworkElement)val2).Width = 32.0;
			((FrameworkElement)val2).Height = 32.0;
			_cursorAdorner.CursorOffset = (Point)(val.HasValue ? val.Value : new Point(0.0, 0.0));
			Point position = Mouse.GetPosition((UIElement)(object)_cursorAdorner.Canvas);
			Canvas.SetLeft((UIElement)(object)val2, position.X);
			Point position2 = Mouse.GetPosition((UIElement)(object)_cursorAdorner.Canvas);
			Canvas.SetTop((UIElement)(object)val2, position2.Y);
			((UIElement)val2).Visibility = (Visibility)0;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_cursorAdorner.Canvas).Children).Add((UIElement)(object)val2);
			CustomCursor = (UIElement)(object)val2;
		}
		else
		{
			((FrameworkElement)this).Cursor = Cursors.Arrow;
			if (CustomCursor != null)
			{
				AdornerLayer adornerLayer2 = AdornerLayer.GetAdornerLayer((UIElement)(object)MyGraph);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_cursorAdorner.Canvas).Children).Remove(CustomCursor);
				adornerLayer2.Remove(_cursorAdorner);
				_cursorAdorner = null;
				CustomCursor = null;
			}
		}
	}

	public void TogglePencilCursor(bool pencilOn)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if (pencilOn)
		{
			((FrameworkElement)this).Cursor = Cursors.None;
			Point? val = new Point(9.0, 23.0);
			BitmapImage source = new BitmapImage(new Uri("/NationalInstruments.X3.DataLogExperiment.Views;component/DataLoggingPortal/Resources/PencilCursor_32x32.png", UriKind.Relative));
			if (CustomCursor != null)
			{
				((Image)CustomCursor).Source = (ImageSource)(object)source;
				return;
			}
			X3Log.DebugLog.Assert(_cursorAdorner == null, "Warning: ChangeCursor. Should not already have cursor adorner");
			if (_cursorAdorner == null)
			{
				AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)MyGraph);
				_cursorAdorner = new CustomCursorAdorner((FrameworkElement)(object)MyGraph);
				adornerLayer.Add(_cursorAdorner);
			}
			Image val2 = new Image();
			((FrameworkElement)val2).Cursor = Cursors.None;
			val2.Source = (ImageSource)(object)source;
			((FrameworkElement)val2).Width = 32.0;
			((FrameworkElement)val2).Height = 32.0;
			_cursorAdorner.CursorOffset = (Point)(val.HasValue ? val.Value : new Point(0.0, 0.0));
			Point position = Mouse.GetPosition((UIElement)(object)_cursorAdorner.Canvas);
			Canvas.SetLeft((UIElement)(object)val2, position.X);
			Point position2 = Mouse.GetPosition((UIElement)(object)_cursorAdorner.Canvas);
			Canvas.SetTop((UIElement)(object)val2, position2.Y);
			((UIElement)val2).Visibility = (Visibility)0;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_cursorAdorner.Canvas).Children).Add((UIElement)(object)val2);
			CustomCursor = (UIElement)(object)val2;
		}
		else
		{
			((FrameworkElement)this).Cursor = Cursors.Arrow;
			if (CustomCursor != null)
			{
				AdornerLayer adornerLayer2 = AdornerLayer.GetAdornerLayer((UIElement)(object)MyGraph);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_cursorAdorner.Canvas).Children).Remove(CustomCursor);
				adornerLayer2.Remove(_cursorAdorner);
				_cursorAdorner = null;
				CustomCursor = null;
			}
		}
	}

	public void ToggleCustomCursor(bool enableCustomCursor)
	{
		if (enableCustomCursor)
		{
			if (_setPanMode)
			{
				SetPanMode(isEnabled: true);
			}
			if (EditPencilPredictionMode)
			{
				TogglePencilCursor(pencilOn: true);
			}
		}
		else if (_setPanMode)
		{
			TogglePanCursor(panOn: false);
		}
		else if (EditPencilPredictionMode)
		{
			TogglePencilCursor(pencilOn: false);
		}
	}

	private void DataSet_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void AvailableAxes_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void XAxisUnitsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		string text = (string)((ContentControl)(ComboBoxItem)e.AddedItems[0]).Content;
		if (text == Datalogging.SecondsText)
		{
			XAxis.Axis.MajorDivisions.LabelPresenter = new SecondsLabelPresenter();
		}
		else if (text == Datalogging.MinutesText)
		{
			XAxis.Axis.MajorDivisions.LabelPresenter = new MinutesLabelPresenter();
		}
	}

	private static PointPlotRenderer CreatePointPlotRenderer(DatalogPointShape plotPointShape, SolidColorBrush color, double strokeThickness, double size)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		PointPlotRenderer pointPlotRenderer = new PointPlotRenderer();
		pointPlotRenderer.Size = new Size(size, size);
		pointPlotRenderer.Stroke = (Brush)(object)color;
		pointPlotRenderer.StrokeThickness = strokeThickness;
		pointPlotRenderer.Stroke.Opacity = 1.0;
		pointPlotRenderer.StrokeLineJoin = (PenLineJoin)1;
		switch (plotPointShape)
		{
		case DatalogPointShape.OpenCircle:
			pointPlotRenderer.Shape = PointShape.Ellipse;
			break;
		case DatalogPointShape.FilledCircle:
			pointPlotRenderer.Shape = PointShape.Ellipse;
			pointPlotRenderer.Fill = (Brush)(object)color;
			break;
		case DatalogPointShape.OpenSquare:
			pointPlotRenderer.Shape = PointShape.Rectangle;
			break;
		case DatalogPointShape.FilledSquare:
			pointPlotRenderer.Shape = PointShape.Rectangle;
			pointPlotRenderer.Fill = (Brush)(object)color;
			break;
		case DatalogPointShape.Plus:
			pointPlotRenderer.Shape = new PlusPointShape();
			break;
		case DatalogPointShape.X:
			pointPlotRenderer.Shape = new XPointShape();
			break;
		case DatalogPointShape.NoStyle:
			pointPlotRenderer.Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
			pointPlotRenderer.Stroke.Opacity = 0.0;
			break;
		}
		return pointPlotRenderer;
	}

	void IAsyncTransactionCreator.CompleteTransaction(bool cancel)
	{
	}

	TransactionTransferPolicy IAsyncTransactionCreator.NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CancelCurrent;
	}

	[DebuggerNonUserCode]
	static DataLoggingPortal()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
