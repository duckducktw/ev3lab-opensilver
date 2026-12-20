using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Data;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class RangeCursorWindowControl : UserControl, INotifyPropertyChanged, IWeakEventListener, IDatalogGraphChild, IAsyncTransactionCreator
{
	private const double OriginalControlWidth = 600.0;

	private const double OriginalControlHeight = 144.0;

	private const int RangeChangedUpdateThrottleLimit = 2;

	private const string VisibleRangeCursorDataListPropertyName = "VisibleRangeCursorDataList";

	private double _controlHeight;

	private double _cachedControlHeight;

	private Point _cachedControlPositionRelative;

	private double _cachedControlWidth;

	private Point _cachedMousePositionScreen;

	private double _cachedRelativePosition;

	private double _cachedRangeMin;

	private double _cachedRangeMax;

	private bool _moveFlag;

	private Graph _parent;

	private RangeCursor _rangeCursor;

	private bool _resizeFlag;

	private DatalogRangeCursor _cursorViewModel;

	private DataLoggingPortal _dataloggingPortal;

	private double _minHeight = 144.0;

	private ObservableCollection<RangeCursorData> _rangeCursorDataList;

	private List<RangeCursorData> _allRangeCursorDataList = new List<RangeCursorData>();

	public static readonly DependencyProperty MyRangesProperty = DependencyProperty.Register("MyRanges", typeof(IRange), typeof(RangeCursorWindowControl), new PropertyMetadata((PropertyChangedCallback)OnMyRangesChanged));

	private Point _boundedControlPositionRelative;






















	public string GraphChildID => _cursorViewModel.ID;

	public bool IsMouseOnMe { get; set; }

	public bool IsMouseInDataGrid { get; set; }

	public ObservableCollection<RangeCursorData> VisibleRangeCursorDataList
	{
		get
		{
			return _rangeCursorDataList;
		}
		private set
		{
			if (value != _rangeCursorDataList)
			{
				_rangeCursorDataList = value;
				NotifyPropertyChanged("VisibleRangeCursorDataList");
			}
		}
	}

	public IRange MyRanges
	{
		get
		{
			return (IRange)((DependencyObject)this).GetValue(MyRangesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MyRangesProperty, (object)value);
		}
	}

	ITransactionManager IAsyncTransactionCreator.TransactionManager => _cursorViewModel.TransactionManager;

	public event PropertyChangedEventHandler PropertyChanged;

	private static void OnMyRangesChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		RangeCursorWindowControl rangeCursorWindowControl = (RangeCursorWindowControl)(object)sender;
		if (rangeCursorWindowControl._rangeCursor.ActualHorizontalAxis == null)
		{
			return;
		}
		IRange actualHorizontalRange = rangeCursorWindowControl._rangeCursor.ActualHorizontalRange;
		rangeCursorWindowControl._cachedRangeMin = (double)actualHorizontalRange.GetMinimum();
		rangeCursorWindowControl._cachedRangeMax = (double)actualHorizontalRange.GetMaximum();
		rangeCursorWindowControl.StartValueTextBlock.Text = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", rangeCursorWindowControl._cachedRangeMin);
		rangeCursorWindowControl.EndValueTextBlock.Text = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", rangeCursorWindowControl._cachedRangeMax);
		if (rangeCursorWindowControl._rangeCursor.HasParent)
		{
			Range<double>? relativeHorizontalRange = rangeCursorWindowControl._rangeCursor.GetRelativeHorizontalRange();
			if (relativeHorizontalRange.HasValue)
			{
				rangeCursorWindowControl.MoveControlWhenRangeChanges(relativeHorizontalRange.Value.Minimum);
			}
		}
	}

	public RangeCursorWindowControl(DataLoggingPortal dataloggingPortal, DatalogRangeCursor cursorViewModel, RangeCursor rangeCursor)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected Obj, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected Obj, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected Obj, but got Unknown
		((Control)this).FontFamily = (FontFamily)Application.Current.Resources[(object)"GraphCursorsFontFamily"];
		InitializeComponent();
		_dataloggingPortal = dataloggingPortal;
		_cursorViewModel = cursorViewModel;
		_parent = dataloggingPortal.MyGraph;
		_rangeCursor = rangeCursor;
		_moveFlag = false;
		_resizeFlag = false;
		_cachedRangeMin = double.NaN;
		_cachedRangeMax = double.NaN;
		_cachedRelativePosition = rangeCursor.GetRelativeHorizontalRange().Value.Minimum;
		_cachedControlPositionRelative = new Point(cursorViewModel.WindowLeftRelative, cursorViewModel.WindowTopRelative);
		VisibleRangeCursorDataList = new ObservableCollection<RangeCursorData>();
		_dataloggingPortal.ViewModel.DataSets.CollectionChanged += DataSets_CollectionChanged;
		foreach (DatalogDataSetViewModel dataSet in _dataloggingPortal.ViewModel.DataSets)
		{
			if (dataSet.Source != DataSetSource.CurveFit)
			{
				if (!dataSet.PlotVisibility)
				{
					RangeCursorData item = new RangeCursorData(_cursorViewModel, dataSet, _dataloggingPortal.ViewModel);
					_allRangeCursorDataList.Add(item);
					VisibleRangeCursorDataList.Add(item);
				}
				PropertyChangedEventManager.AddListener(dataSet, this, string.Empty);
			}
		}
		TitleTextBox.Text = cursorViewModel.Title;
		LayeredGraph.SetPosition((DependencyObject)(object)this, GraphLayerPosition.AbovePlots);
		RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)this, RelativeAlignment.Far);
		double minimum = rangeCursor.GetRelativeHorizontalRange().Value.Minimum;
		RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, minimum);
		RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, 1.0);
		if (!cursorViewModel.IsNewWindowPosition)
		{
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, cursorViewModel.WindowLeftRelative);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, cursorViewModel.WindowTopRelative);
		}
		Binding val = new Binding();
		val.Source = rangeCursor;
		val.Path = new PropertyPath("ActualHorizontalRange", new object[0]);
		val.Converter = null;
		Binding val2 = val;
		BindingOperations.SetBinding((DependencyObject)(object)this, MyRangesProperty, (BindingBase)(object)val2);
		((FrameworkElement)this).DataContext = this;
		NotifyPropertyChanged("VisibleRangeCursorDataList");
		if (_cursorViewModel.WindowHeight >= 144.0 || _cursorViewModel.WindowWidth >= 600.0)
		{
			((FrameworkElement)this).Width = _cursorViewModel.WindowWidth;
			((FrameworkElement)this).Height = _cursorViewModel.WindowHeight;
		}
		((FrameworkElement)this).Loaded += RangeCursorWindowControl_Loaded;
		PropertyChangedEventManager.AddListener(_cursorViewModel, this, string.Empty);
		PropertyChangedEventManager.AddListener(_dataloggingPortal.ViewModel, this, string.Empty);
	}

	private void RangeCursorWindowControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= RangeCursorWindowControl_Loaded;
		ref Point boundedControlPositionRelative = ref _boundedControlPositionRelative;
		double x = (_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this));
		boundedControlPositionRelative.X = x;
		ref Point boundedControlPositionRelative2 = ref _boundedControlPositionRelative;
		double y = (_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this));
		boundedControlPositionRelative2.Y = y;
		_cursorViewModel.InitializeModel(RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this), RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this), ((FrameworkElement)this).Width, ((FrameworkElement)this).ActualHeight);
		Range<double>? relativeHorizontalRange = _rangeCursor.GetRelativeHorizontalRange();
		if (relativeHorizontalRange.HasValue)
		{
			_cursorViewModel.InitializeRelativeHorizontalRange(relativeHorizontalRange.Value.Minimum, relativeHorizontalRange.Value.Maximum);
		}
		if (_cursorViewModel.IsWindowCollapsed)
		{
			((ToggleButton)ResizeWindowCheckBox).IsChecked = true;
			ResizeWindow();
		}
		_rangeCursor.DragCompletedChanged += RangeCursor_DragCompletedChanged;
		RefreshValues(refreshCurveFit: true);
	}

	private void RefreshValues(bool refreshCurveFit)
	{
		if (_rangeCursor.ActualHorizontalAxis != null)
		{
			WritableGraph writableGraph = (WritableGraph)_rangeCursor.ActualHorizontalAxis.GraphParent;
			foreach (Plot plot in writableGraph.Plots)
			{
				if (plot.Renderer == null || ((string)plot.Label).Contains("0b7f2326-70c5-4ac2-81a1-c761205d6568"))
				{
					continue;
				}
				DatalogDataSetViewModel datasetViewModel = _dataloggingPortal.ViewModel.DataSets.Where((DatalogDataSetViewModel d) => d.ID == (string)plot.Label).FirstOrDefault();
				if (datasetViewModel == null)
				{
					continue;
				}
				RangeCursorData rangeCursorData = _allRangeCursorDataList.Where((RangeCursorData t) => t.DatasetID == datasetViewModel.ID).FirstOrDefault();
				if (rangeCursorData != null)
				{
					IList<IBuffer> list = _rangeCursor.RetrieveValues(plot);
					if (list != null && list.Count == 2)
					{
						List<double> xValues = ((Buffer<double>)list[0]).ToList();
						List<double> yValues = ((Buffer<double>)list[1]).ToList();
						CalculateRangeCursorData(rangeCursorData, xValues, yValues);
					}
				}
			}
			IEnumerable<KeyValuePair<Plot, InputData>> enumerable = writableGraph.InputPlots.Zip(writableGraph.InputData);
			foreach (KeyValuePair<Plot, InputData> plotAndData in enumerable)
			{
				KeyValuePair<Plot, InputData> keyValuePair = plotAndData;
				if (keyValuePair.Key.Renderer == null)
				{
					continue;
				}
				DatalogDataSetViewModel datalogDataSetViewModel = _dataloggingPortal.ViewModel.DataSets.Where((DatalogDataSetViewModel d) =>
				{
					string iD = d.ID;
					KeyValuePair<Plot, InputData> keyValuePair3 = plotAndData;
					return iD == (string)keyValuePair3.Key.Label;
				}).FirstOrDefault();
				if (datalogDataSetViewModel == null)
				{
					continue;
				}
				RangeCursorData rangeCursorData2 = _allRangeCursorDataList.Where((RangeCursorData t) =>
				{
					string datasetID = t.DatasetID;
					KeyValuePair<Plot, InputData> keyValuePair3 = plotAndData;
					return datasetID == (string)keyValuePair3.Key.Label;
				}).FirstOrDefault();
				if (rangeCursorData2 != null)
				{
					rangeCursorData2.DatasetViewModel = datalogDataSetViewModel;
					KeyValuePair<Plot, InputData> keyValuePair2 = plotAndData;
					ReadOnlyCollection<IBuffer> data = keyValuePair2.Value.GetData();
					List<double> list2 = ((Buffer<double>)data[0]).ToList();
					List<double> list3 = ((Buffer<double>)data[1]).ToList();
					int num;
					for (num = 0; num < list2.Count && !(list2[num] >= _cachedRangeMin); num++)
					{
					}
					int num2 = list2.Count - 1;
					while (num2 >= 0 && !(list2[num2] <= _cachedRangeMax))
					{
						num2--;
					}
					int count = num2 - num + 1;
					List<double> range = list2.GetRange(num, count);
					List<double> range2 = list3.GetRange(num, count);
					CalculateRangeCursorData(rangeCursorData2, range, range2);
				}
			}
		}
		if (!refreshCurveFit)
		{
			return;
		}
		foreach (RangeCursorData allRangeCursorData in _allRangeCursorDataList)
		{
			if (allRangeCursorData.CurveFit != DatalogCurveFit.None)
			{
				double[] coefficients = _dataloggingPortal.ViewModel.CalculateCurveFitDataSet(GraphChildID, allRangeCursorData.CurveFit, allRangeCursorData.Name, allRangeCursorData.RangeMinXValue, allRangeCursorData.RangeMaxXValue);
				allRangeCursorData.CurveFitEquation = CreateCurveFitEquation(allRangeCursorData.CurveFit, coefficients);
			}
		}
	}

	private void CalculateRangeCursorData(RangeCursorData rangeCursorData, List<double> xValues, List<double> yValues)
	{
		rangeCursorData.Min = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", ComputeMin(yValues));
		rangeCursorData.Max = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", ComputeMax(yValues));
		rangeCursorData.Mean = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", ComputeMean(yValues));
		rangeCursorData.Median = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", ComputeMedian(yValues));
		rangeCursorData.StdDeviation = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", ComputeStandardDeviation(yValues));
		if (xValues.Count > 0)
		{
			rangeCursorData.RangeMinXValue = Math.Round(xValues[0], 3);
			rangeCursorData.RangeMaxXValue = Math.Round(xValues[xValues.Count - 1], 3);
			rangeCursorData.Integral = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", ComputeIntegral(yValues, xValues[0], xValues[xValues.Count - 1], yValues.Count));
		}
		else
		{
			rangeCursorData.RangeMinXValue = double.NaN;
			rangeCursorData.RangeMaxXValue = double.NaN;
			rangeCursorData.Integral = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", double.NaN);
		}
	}

	private double ComputeMax(List<double> values)
	{
		if (values.Count == 0)
		{
			return double.NaN;
		}
		return values.Max();
	}

	private double ComputeMean(List<double> values)
	{
		double num = 0.0;
		foreach (double value in values)
		{
			double num2 = value;
			num += num2;
		}
		if (values.Count == 0)
		{
			return double.NaN;
		}
		return num / (double)values.Count;
	}

	private double ComputeMin(List<double> values)
	{
		if (values.Count == 0)
		{
			return double.NaN;
		}
		return values.Min();
	}

	private double ComputeMedian(List<double> values)
	{
		double[] array = values.ToArray();
		Array.Sort(array);
		int num = array.Length;
		if (num == 0)
		{
			return double.NaN;
		}
		if (num % 2 == 0)
		{
			double num2 = array[num / 2 - 1];
			double num3 = array[num / 2];
			return (num2 + num3) / 2.0;
		}
		return array[num / 2];
	}

	private double ComputeStandardDeviation(List<double> values)
	{
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 1;
		foreach (double value in values)
		{
			double num4 = value;
			double num5 = num;
			num += (num4 - num5) / (double)num3;
			num2 += (num4 - num5) * (num4 - num);
			num3++;
		}
		return Math.Sqrt(num2 / (double)(num3 - 1));
	}

	private double ComputeIntegral(List<double> y, double a, double b, int n)
	{
		double num = 0.0;
		double num2 = (b - a) / (double)(n - 1);
		for (int i = 0; i < n - 1; i++)
		{
			num += num2 * 0.5 * (y[i] + y[i + 1]);
		}
		return num;
	}

	private Point KeepControlInsideBoundingBox(Point controlTopLeftScreen)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		Point val = _parent.ScreenToRelative(controlTopLeftScreen);
		Graph parent = _parent;
		Point screenPosition = default;
		screenPosition.X = controlTopLeftScreen.X + ((FrameworkElement)this).Width;
		screenPosition.Y = controlTopLeftScreen.Y + ((FrameworkElement)this).ActualHeight;
		Point val2 = parent.ScreenToRelative(screenPosition);
		Point result = default;
		result.X = val.X;
		result.Y = val.Y;
		if (val.X < 0.0)
		{
			result.X = 0.0;
		}
		if (val.Y > 1.0)
		{
			result.Y = 1.0;
		}
		if (val2.X > 1.0)
		{
			result.X -= val2.X - 1.0;
		}
		if (val2.Y < 0.0)
		{
			result.Y += -1.0 * val2.Y;
		}
		return result;
	}

	private void ResizeWindowCheckBox_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)ResizeWindowCheckBox).IsChecked.HasValue && ((ToggleButton)ResizeWindowCheckBox).IsChecked != _cursorViewModel.IsWindowCollapsed)
		{
			using (IActiveTransaction activeTransaction = _cursorViewModel.TransactionManager.BeginTransaction("Set IsWindowCollapsed", TransactionPurpose.User))
			{
				_cursorViewModel.IsWindowCollapsed = ((ToggleButton)ResizeWindowCheckBox).IsChecked.Value;
				activeTransaction.Commit();
			}
		}
	}

	private void ResizeWindow()
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (((ToggleButton)ResizeWindowCheckBox).IsChecked.HasValue)
		{
			if (((ToggleButton)ResizeWindowCheckBox).IsChecked.Value)
			{
				_controlHeight = ((FrameworkElement)this).ActualHeight;
				((UIElement)DragCornerGrid).Visibility = (Visibility)1;
				((FrameworkElement)this).MinHeight = 0.0;
				((FrameworkElement)this).Height = 22.0;
				border.CornerRadius = new CornerRadius(2.0, 2.0, 0.0, 0.0);
			}
			else
			{
				((UIElement)DragCornerGrid).Visibility = (Visibility)0;
				((FrameworkElement)this).MinHeight = _minHeight;
				((FrameworkElement)this).Height = _controlHeight;
				border.CornerRadius = new CornerRadius(2.0, 2.0, 2.0, 2.0);
			}
		}
	}

	private void CloseWindowButton_Click(object sender, RoutedEventArgs e)
	{
		_dataloggingPortal.ViewModel.RemoveDatalogGraphChild(_cursorViewModel.ID);
	}

	public void CleanUpStuffBeforeRemoving()
	{
		_dataloggingPortal.ViewModel.DataSets.CollectionChanged -= DataSets_CollectionChanged;
		_rangeCursor.DragCompletedChanged -= RangeCursor_DragCompletedChanged;
		PropertyChangedEventManager.RemoveListener(_cursorViewModel, this, string.Empty);
		PropertyChangedEventManager.RemoveListener(_dataloggingPortal.ViewModel, this, string.Empty);
		foreach (DatalogDataSetViewModel dataSet in _dataloggingPortal.ViewModel.DataSets)
		{
			PropertyChangedEventManager.RemoveListener(dataSet, this, string.Empty);
		}
	}

	private void MoveControlWhenRangeChanges(double newRelativePosition)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		double num = newRelativePosition - _cachedRelativePosition;
		double x = _cachedControlPositionRelative.X + num;
		Point relativePosition = default;
		relativePosition.X = x;
		relativePosition.Y = _cachedControlPositionRelative.Y;
		Point controlTopLeftScreen = _parent.RelativeToScreen(relativePosition);
		Point cachedControlPositionRelative = KeepControlInsideBoundingBox(controlTopLeftScreen);
		RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, cachedControlPositionRelative.X);
		_cachedRelativePosition = newRelativePosition;
		_cachedControlPositionRelative = cachedControlPositionRelative;
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		e.Handled = true;
		base.OnMouseLeftButtonUp(e);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		e.Handled = true;
		base.OnMouseLeftButtonDown(e);
	}

	private void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		IsMouseOnMe = true;
	}

	private void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		IsMouseOnMe = false;
	}

	private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMouseInDataGrid)
		{
			_moveFlag = true;
			_cachedMousePositionScreen = _parent.GetPlotAreaPosition((MouseEventArgs)(object)e);
			_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this);
			_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this);
			((UIElement)sender).CaptureMouse();
		}
	}

	private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (IsMouseInDataGrid)
		{
			return;
		}
		if (_moveFlag)
		{
			using IActiveTransaction activeTransaction = _cursorViewModel.TransactionManager.BeginTransaction("Change annotation position", TransactionPurpose.User);
			_cursorViewModel.SetWindowLeftTop(_boundedControlPositionRelative.X, _boundedControlPositionRelative.Y);
			activeTransaction.Commit();
		}
		_moveFlag = false;
		_resizeFlag = false;
		_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this);
		_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this);
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void Grid_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (!_moveFlag && !_resizeFlag)
		{
			return;
		}
		Point plotAreaPosition = _parent.GetPlotAreaPosition(e);
		Point val = default;
		val.X = plotAreaPosition.X - _cachedMousePositionScreen.X;
		val.Y = plotAreaPosition.Y - _cachedMousePositionScreen.Y;
		if (_moveFlag)
		{
			Point val2 = _parent.RelativeToScreen(_cachedControlPositionRelative);
			Point controlTopLeftScreen = default;
			controlTopLeftScreen.X = val2.X + val.X;
			controlTopLeftScreen.Y = val2.Y + val.Y;
			_boundedControlPositionRelative = KeepControlInsideBoundingBox(controlTopLeftScreen);
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, _boundedControlPositionRelative.X);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, _boundedControlPositionRelative.Y);
		}
		if (_resizeFlag)
		{
			double num = _cachedControlWidth + val.X;
			double num2 = _cachedControlHeight + val.Y;
			if (num < 600.0)
			{
				num = 600.0;
			}
			if (num2 < 144.0)
			{
				num2 = 144.0;
			}
			((FrameworkElement)this).Width = num;
			((FrameworkElement)this).Height = num2;
		}
	}

	private void DragCornerButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		e.Handled = true;
		_resizeFlag = true;
		_cachedMousePositionScreen = _parent.GetPlotAreaPosition((MouseEventArgs)(object)e);
		_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this);
		_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this);
		_cachedControlWidth = ((FrameworkElement)this).Width;
		_cachedControlHeight = ((FrameworkElement)this).ActualHeight;
		((UIElement)sender).CaptureMouse();
	}

	private void DragCornerButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_resizeFlag)
		{
			using IActiveTransaction activeTransaction = _cursorViewModel.TransactionManager.BeginTransaction("Resize RangeCursorWindowControl", TransactionPurpose.User);
			_cursorViewModel.WindowHeight = ((FrameworkElement)this).ActualHeight;
			_cursorViewModel.WindowWidth = ((FrameworkElement)this).Width;
			activeTransaction.Commit();
		}
		_resizeFlag = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void DataGrid_MouseEnter(object sender, MouseEventArgs e)
	{
		IsMouseInDataGrid = true;
	}

	private void DataGrid_MouseLeave(object sender, MouseEventArgs e)
	{
		IsMouseInDataGrid = false;
	}

	private void TitleTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrEmpty(TitleTextBox.Text) && _cursorViewModel.TransactionManager != null)
		{
			using (IActiveTransaction activeTransaction = _cursorViewModel.TransactionManager.BeginTransaction("Change title text", TransactionPurpose.User))
			{
				_cursorViewModel.Title = TitleTextBox.Text;
				activeTransaction.Commit();
			}
		}
	}

	private string CreateCurveFitEquation(DatalogCurveFit curveFitType, double[] coefficients)
	{
		string text = string.Empty;
		if (curveFitType != DatalogCurveFit.None && coefficients != null)
		{
			text = "y=";
			switch (curveFitType)
			{
			case DatalogCurveFit.FirstOrder:
				if (coefficients.Length == 2)
				{
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[1]) + "x";
					if (coefficients[0] >= 0.0)
					{
						text += "+";
					}
					text += ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[0]);
				}
				break;
			case DatalogCurveFit.SecondOrder:
				if (coefficients.Length == 3)
				{
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[2]) + "x²";
					if (coefficients[1] >= 0.0)
					{
						text += "+";
					}
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[1]) + "x";
					if (coefficients[0] >= 0.0)
					{
						text += "+";
					}
					text += ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[0]);
				}
				break;
			case DatalogCurveFit.ThirdOrder:
				if (coefficients.Length == 4)
				{
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[3]) + "x³";
					if (coefficients[2] >= 0.0)
					{
						text += "+";
					}
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[2]) + "x²";
					if (coefficients[1] >= 0.0)
					{
						text += "+";
					}
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[1]) + "x";
					if (coefficients[0] >= 0.0)
					{
						text += "+";
					}
					text += ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[0]);
				}
				break;
			}
		}
		return text;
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
			if (sender is DatalogGraphChild)
			{
				ModelPropertyChangedHandler(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DatalogDataSetViewModel)
			{
				DatasetViewModelPropertyChangedHandler(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DataLogExperimentViewModel)
			{
				DataLogExperimentViewModelPropertyChangedHandler(sender, (PropertyChangedEventArgs)e);
			}
		}
		return true;
	}

	private void ModelPropertyChangedHandler(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "Title":
			TitleTextBox.Text = _cursorViewModel.Title;
			break;
		case "WindowTopRelative":
			if (RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this) != _cursorViewModel.WindowTopRelative)
			{
				RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, _cursorViewModel.WindowTopRelative);
				_cachedControlPositionRelative.Y = _cursorViewModel.WindowTopRelative;
			}
			break;
		case "WindowLeftRelative":
			if (RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this) != _cursorViewModel.WindowLeftRelative)
			{
				RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, _cursorViewModel.WindowLeftRelative);
				_cachedControlPositionRelative.X = _cursorViewModel.WindowLeftRelative;
			}
			break;
		case "WindowHeight":
			((FrameworkElement)this).Height = _cursorViewModel.WindowHeight;
			break;
		case "WindowWidth":
			((FrameworkElement)this).Width = _cursorViewModel.WindowWidth;
			break;
		case "RelativeHorizontalRange":
			_cachedRelativePosition = _cursorViewModel.RelativeHorizontalRange.Item1;
			_rangeCursor.SetRelativeHorizontalRange(new Range<double>(_cursorViewModel.RelativeHorizontalRange.Item1, _cursorViewModel.RelativeHorizontalRange.Item2));
			MoveControlWhenRangeChanges(_cursorViewModel.RelativeHorizontalRange.Item1);
			RefreshValues(refreshCurveFit: false);
			break;
		case "IsWindowCollapsed":
			((ToggleButton)ResizeWindowCheckBox).IsChecked = _cursorViewModel.IsWindowCollapsed;
			ResizeWindow();
			break;
		}
	}

	private void DataSets_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (DatalogDataSetViewModel dataset2 in e.NewItems)
			{
				if (dataset2.Source != DataSetSource.CurveFit && !dataset2.PlotVisibility)
				{
					((FrameworkElement)this).Height = double.NaN;
					RangeCursorData rangeCursorData2 = VisibleRangeCursorDataList.Where((RangeCursorData x) => x.DatasetID == dataset2.ID).SingleOrDefault();
					if (rangeCursorData2 == null)
					{
						rangeCursorData2 = new RangeCursorData(_cursorViewModel, dataset2, _dataloggingPortal.ViewModel);
						_allRangeCursorDataList.Add(rangeCursorData2);
						VisibleRangeCursorDataList.Add(rangeCursorData2);
						PropertyChangedEventManager.AddListener(dataset2, this, string.Empty);
						RefreshValues(refreshCurveFit: false);
					}
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (DatalogDataSetViewModel dataset in e.OldItems)
			{
				PropertyChangedEventManager.RemoveListener(dataset, this, string.Empty);
				List<RangeCursorData> allRangeCursorDataList = _allRangeCursorDataList;
				Func<RangeCursorData, bool> predicate = (RangeCursorData x) => x.DatasetID == dataset.ID;
				RangeCursorData rangeCursorData = allRangeCursorDataList.Where(predicate).SingleOrDefault();
				if (rangeCursorData != null)
				{
					_allRangeCursorDataList.Remove(rangeCursorData);
					if (VisibleRangeCursorDataList.Contains(rangeCursorData))
					{
						VisibleRangeCursorDataList.Remove(rangeCursorData);
					}
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
		case NotifyCollectionChangedAction.Reset:
			break;
		}
	}

	private void DatasetViewModelPropertyChangedHandler(object sender, PropertyChangedEventArgs e)
	{
		DatalogDataSetViewModel dataset = (DatalogDataSetViewModel)sender;
		string propertyName = e.PropertyName;
		RangeCursorData rangeCursorData = VisibleRangeCursorDataList.Where((RangeCursorData x) => x.DatasetID == dataset.ID).SingleOrDefault();
		switch (propertyName)
		{
		case "Color":
			if (rangeCursorData != null)
			{
				rangeCursorData.Color = dataset.Color;
			}
			break;
		case "Name":
			if (rangeCursorData != null)
			{
				rangeCursorData.Name = dataset.Name;
			}
			break;
		case "PlotVisibility":
			if (dataset.Source == DataSetSource.CurveFit)
			{
				break;
			}
			if (!dataset.PlotVisibility)
			{
				((FrameworkElement)this).Height = double.NaN;
				if (rangeCursorData != null)
				{
					break;
				}
				int val = 0;
				for (int num = 0; num < _dataloggingPortal.ViewModel.DataSets.Count; num++)
				{
					if (dataset.ID == _dataloggingPortal.ViewModel.DataSets[num].ID)
					{
						val = num;
						break;
					}
				}
				val = Math.Min(val, VisibleRangeCursorDataList.Count);
				RangeCursorData rangeCursorData2 = _allRangeCursorDataList.Where((RangeCursorData x) => x.DatasetID == dataset.ID).SingleOrDefault();
				if (rangeCursorData2 != null)
				{
					VisibleRangeCursorDataList.Insert(val, rangeCursorData2);
				}
			}
			else if (rangeCursorData != null)
			{
				VisibleRangeCursorDataList.Remove(rangeCursorData);
			}
			break;
		}
	}

	private void DataLogExperimentViewModelPropertyChangedHandler(object sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		string text;
		if ((text = propertyName) != null && text == "ExperimentRunning" && !_dataloggingPortal.ViewModel.ExperimentRunning)
		{
			RefreshValues(refreshCurveFit: true);
		}
	}

	private void TitleTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			TextBox val = (TextBox)sender;
			if (!string.IsNullOrEmpty(val.Text))
			{
				((Control)InvisibleFocusTextBox).Focus();
			}
		}
	}

	private void RangeCursor_DragCompletedChanged(object sender, EventArgs e)
	{
		Range<double>? relativeHorizontalRange = _rangeCursor.GetRelativeHorizontalRange();
		if (relativeHorizontalRange.HasValue)
		{
			using IActiveTransaction activeTransaction = _cursorViewModel.TransactionManager.BeginTransaction("Change RangeCursor position", TransactionPurpose.User);
			_cursorViewModel.SetRelativeHorizontalRange(relativeHorizontalRange.Value.Minimum, relativeHorizontalRange.Value.Maximum);
			_cursorViewModel.SetWindowLeftTop(RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this), RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this));
			activeTransaction.Commit();
		}
		RefreshValues(refreshCurveFit: true);
	}

	void IAsyncTransactionCreator.CompleteTransaction(bool cancel)
	{
	}

	TransactionTransferPolicy IAsyncTransactionCreator.NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CancelCurrent;
	}

	[DebuggerNonUserCode]
	static RangeCursorWindowControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
