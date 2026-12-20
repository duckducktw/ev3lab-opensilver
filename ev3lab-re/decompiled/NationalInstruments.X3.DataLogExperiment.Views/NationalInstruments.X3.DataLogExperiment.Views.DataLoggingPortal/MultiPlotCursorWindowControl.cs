using System;
using System.Collections;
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

public partial class MultiPlotCursorWindowControl : UserControl, INotifyPropertyChanged, IWeakEventListener, IDatalogGraphChild
{
	private const double OriginalControlWidth = 280.0;

	private const double OriginalControlHeight = 144.0;

	private const string MultiPlotCursorDataListPropertyName = "MultiPlotCursorDataList";

	private double _controlHeight;

	private double _cachedControlHeight;

	private Point _cachedControlPositionRelative;

	private double _cachedControlWidth;

	private Point _cachedMousePositionScreen;

	private double _cachedRelativePosition;

	private bool _moveFlag;

	private Graph _parent;

	private MultiPlotCursor _multiPlotCursor;

	private bool _resizeFlag;

	private DatalogMultiPlotCursor _cursorViewModel;

	private DataLoggingPortal _dataloggingPortal;

	private double _minHeight = 144.0;

	private ObservableCollection<MultiPlotCursorData> _multiPlotCursorDataList;

	public static readonly DependencyProperty AxisValueProperty = DependencyProperty.Register("AxisValue", typeof(double), typeof(MultiPlotCursorWindowControl), new PropertyMetadata((PropertyChangedCallback)OnAxisValueChanged));

	private Point _boundedControlPositionRelative;



















	public bool IsMouseOnMe { get; set; }

	public bool IsMouseInDataGrid { get; set; }

	public ObservableCollection<MultiPlotCursorData> MultiPlotCursorDataList
	{
		get
		{
			return _multiPlotCursorDataList;
		}
		private set
		{
			if (value != _multiPlotCursorDataList)
			{
				_multiPlotCursorDataList = value;
				NotifyPropertyChanged("MultiPlotCursorDataList");
			}
		}
	}

	public double AxisValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(AxisValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AxisValueProperty, (object)value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private static void OnAxisValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		MultiPlotCursorWindowControl multiPlotCursorWindowControl = (MultiPlotCursorWindowControl)(object)sender;
		if (multiPlotCursorWindowControl._multiPlotCursor.ActualAxis != null)
		{
			multiPlotCursorWindowControl.PositionValueTextBlock.Text = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", (double)multiPlotCursorWindowControl._multiPlotCursor.AxisValue);
			if (multiPlotCursorWindowControl._multiPlotCursor.HasParent)
			{
				double relativePosition = multiPlotCursorWindowControl._multiPlotCursor.GetRelativePosition();
				multiPlotCursorWindowControl.MoveControlWhenRangeChanges(relativePosition);
			}
		}
	}

	public MultiPlotCursorWindowControl(DataLoggingPortal dataloggingPortal, DatalogMultiPlotCursor cursorViewModel, MultiPlotCursor multiPlotCursor)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected Obj, but got Unknown
		((Control)this).FontFamily = (FontFamily)Application.Current.Resources[(object)"GraphCursorsFontFamily"];
		InitializeComponent();
		_dataloggingPortal = dataloggingPortal;
		_cursorViewModel = cursorViewModel;
		_parent = dataloggingPortal.MyGraph;
		_multiPlotCursor = multiPlotCursor;
		_moveFlag = false;
		_resizeFlag = false;
		MultiPlotCursorDataList = new ObservableCollection<MultiPlotCursorData>();
		_dataloggingPortal.ViewModel.DataSets.CollectionChanged += DataSets_CollectionChanged;
		foreach (DatalogDataSetViewModel dataSet in _dataloggingPortal.ViewModel.DataSets)
		{
			if (dataSet.Source != DataSetSource.CurveFit)
			{
				if (!dataSet.PlotVisibility)
				{
					MultiPlotCursorDataList.Add(new MultiPlotCursorData(dataSet));
				}
				PropertyChangedEventManager.AddListener(dataSet, this, string.Empty);
			}
		}
		TitleTextBox.Text = cursorViewModel.Title;
		LayeredGraph.SetPosition((DependencyObject)(object)this, GraphLayerPosition.AbovePlots);
		RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)this, RelativeAlignment.Far);
		double relativePosition = multiPlotCursor.GetRelativePosition();
		RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, relativePosition);
		RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, 1.0);
		if (!cursorViewModel.IsNewWindowPosition)
		{
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, cursorViewModel.WindowLeftRelative);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, cursorViewModel.WindowTopRelative);
		}
		Binding val = new Binding();
		val.Source = multiPlotCursor;
		val.Path = new PropertyPath("AxisValue", new object[0]);
		val.Converter = null;
		Binding val2 = val;
		BindingOperations.SetBinding((DependencyObject)(object)this, AxisValueProperty, (BindingBase)(object)val2);
		((FrameworkElement)this).DataContext = this;
		NotifyPropertyChanged("MultiPlotCursorDataList");
		if (_cursorViewModel.WindowHeight >= 144.0 || _cursorViewModel.WindowWidth >= 280.0)
		{
			((FrameworkElement)this).Width = _cursorViewModel.WindowWidth;
			((FrameworkElement)this).Height = _cursorViewModel.WindowHeight;
		}
		_dataloggingPortal.ViewModel.DataSets.CollectionChanged += DataSets_CollectionChanged;
		foreach (DatalogDataSetViewModel dataSet2 in _dataloggingPortal.ViewModel.DataSets)
		{
			PropertyChangedEventManager.AddListener(dataSet2, this, string.Empty);
		}
		((FrameworkElement)this).Loaded += MultiPlotCursorWindowControl_Loaded;
		PropertyChangedEventManager.AddListener(_cursorViewModel, this, string.Empty);
		PropertyChangedEventManager.AddListener(_dataloggingPortal.ViewModel, this, string.Empty);
	}

	private void MultiPlotCursorWindowControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= MultiPlotCursorWindowControl_Loaded;
		ref Point boundedControlPositionRelative = ref _boundedControlPositionRelative;
		double x = (_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this));
		boundedControlPositionRelative.X = x;
		ref Point boundedControlPositionRelative2 = ref _boundedControlPositionRelative;
		double y = (_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this));
		boundedControlPositionRelative2.Y = y;
		_cursorViewModel.InitializeModel(RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this), RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this), ((FrameworkElement)this).Width, ((FrameworkElement)this).ActualHeight);
		if (_cursorViewModel.IsWindowCollapsed)
		{
			((ToggleButton)ResizeWindowCheckBox).IsChecked = true;
			ResizeWindow();
		}
		_multiPlotCursor.DragCompletedChanged += MultiPlotCursor_DragCompletedChanged;
		RefreshValues();
	}

	private void RefreshValues()
	{
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		if (_multiPlotCursor.ActualAxis == null)
		{
			return;
		}
		IQueryableGraph parent = _parent;
		double num = (double)_multiPlotCursor.AxisValue;
		double num2 = parent.DataToRelative(_multiPlotCursor.ActualAxis, num);
		if (double.IsNaN(num2))
		{
			return;
		}
		IEnumerable<PlotValue> enumerable = parent.FindNearestValues(_multiPlotCursor.ActualAxis, num2, new GraphQueryArgs(PlotsToSearch.Any, SearchDimensions.None, SearchDirections.ForwardAndReverse, isInclusive: true));
		if (enumerable == null)
		{
			return;
		}
		ObservableCollection<DatalogDataSetViewModel> dataSets = _dataloggingPortal.ViewModel.DataSets;
		foreach (PlotValue item in enumerable)
		{
			if (((PlotObserverBase<Plot>)item.PlotObserver).Plot.Renderer == null)
			{
				continue;
			}
			string datasetID = (string)((PlotObserverBase<Plot>)item.PlotObserver).Label;
			DatalogDataSetViewModel datalogDataSetViewModel = dataSets.Where((DatalogDataSetViewModel x) => x.ID == datasetID).SingleOrDefault();
			if (datalogDataSetViewModel == null || datalogDataSetViewModel.Source == DataSetSource.CurveFit || datalogDataSetViewModel.DataPoints.Count <= 0)
			{
				continue;
			}
			MultiPlotCursorData multiPlotCursorData = MultiPlotCursorDataList.Where((MultiPlotCursorData t) => t.DatasetID == datasetID).FirstOrDefault();
			if (multiPlotCursorData == null)
			{
				continue;
			}
			double num3 = double.NaN;
			IList value = item.Value;
			_ = (double)value[0];
			if (num >= 0.0)
			{
				Point val = datalogDataSetViewModel.DataPoints[datalogDataSetViewModel.DataPoints.Count - 1];
				if (num <= val.X)
				{
					num3 = (double)value[1];
				}
			}
			multiPlotCursorData.Value = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", num3);
		}
		WritableGraph writableGraph = (WritableGraph)_parent;
		IEnumerable<KeyValuePair<Plot, InputData>> enumerable2 = writableGraph.InputPlots.Zip(writableGraph.InputData);
		foreach (KeyValuePair<Plot, InputData> item2 in enumerable2)
		{
			if (item2.Key.Renderer == null)
			{
				continue;
			}
			string datasetID2 = (string)item2.Key.Label;
			DatalogDataSetViewModel datalogDataSetViewModel2 = _dataloggingPortal.ViewModel.DataSets.Where((DatalogDataSetViewModel d) => d.ID == datasetID2).FirstOrDefault();
			if (datalogDataSetViewModel2 == null)
			{
				continue;
			}
			MultiPlotCursorData multiPlotCursorData2 = MultiPlotCursorDataList.Where((MultiPlotCursorData t) => t.DatasetID == datasetID2).FirstOrDefault();
			if (multiPlotCursorData2 != null)
			{
				List<double> list = ((Buffer<double>)item2.Value.GetData()[0]).ToList();
				List<double> list2 = ((Buffer<double>)item2.Value.GetData()[1]).ToList();
				double num4 = double.NaN;
				int num5 = list.BinarySearch(num);
				if (num5 < 0)
				{
					num5 = ~num5;
				}
				if (num5 != list.Count && num5 > 0)
				{
					double num6 = num - list[num5 - 1];
					double num7 = list[num5] - num;
					num4 = ((!(num6 > num7)) ? list2[num5 - 1] : list2[num5]);
				}
				multiPlotCursorData2.Value = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", num4);
			}
		}
	}

	private static double ComputeMax(List<double> values)
	{
		double num = double.MinValue;
		foreach (double value in values)
		{
			double num2 = value;
			if (num2 > num)
			{
				num = num2;
			}
		}
		if (values.Count == 0)
		{
			return double.NaN;
		}
		return num;
	}

	private static double ComputeMean(List<double> values)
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

	private static double ComputeMin(List<double> values)
	{
		double num = double.MaxValue;
		foreach (double value in values)
		{
			double num2 = value;
			if (num2 < num)
			{
				num = num2;
			}
		}
		if (values.Count == 0)
		{
			return double.NaN;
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
		_multiPlotCursor.DragCompletedChanged -= MultiPlotCursor_DragCompletedChanged;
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
			if (num < 280.0)
			{
				num = 280.0;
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
			using IActiveTransaction activeTransaction = _cursorViewModel.TransactionManager.BeginTransaction("Resize MultiPlotWindowControl", TransactionPurpose.User);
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

	private void MultiPlotCursor_DragCompletedChanged(object sender, EventArgs e)
	{
		using (IActiveTransaction activeTransaction = _cursorViewModel.TransactionManager.BeginTransaction("Change multiplot position", TransactionPurpose.User))
		{
			_cursorViewModel.RelativePosition = _multiPlotCursor.GetRelativePosition();
			_cursorViewModel.SetWindowLeftTop(RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this), RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this));
			activeTransaction.Commit();
		}
		RefreshValues();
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
		case "RelativePosition":
			if (_multiPlotCursor.GetRelativePosition() != _cursorViewModel.RelativePosition)
			{
				_cachedRelativePosition = _cursorViewModel.RelativePosition;
				_multiPlotCursor.SetRelativePosition(_cursorViewModel.RelativePosition);
				MoveControlWhenRangeChanges(_cursorViewModel.RelativePosition);
				RefreshValues();
			}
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
					MultiPlotCursorData multiPlotCursorData2 = MultiPlotCursorDataList.Where((MultiPlotCursorData x) => x.DatasetID == dataset2.ID).SingleOrDefault();
					if (multiPlotCursorData2 == null)
					{
						MultiPlotCursorDataList.Add(new MultiPlotCursorData(dataset2));
						PropertyChangedEventManager.AddListener(dataset2, this, string.Empty);
						RefreshValues();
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
				ObservableCollection<MultiPlotCursorData> multiPlotCursorDataList = MultiPlotCursorDataList;
				Func<MultiPlotCursorData, bool> predicate = (MultiPlotCursorData x) => x.DatasetID == dataset.ID;
				MultiPlotCursorData multiPlotCursorData = multiPlotCursorDataList.Where(predicate).SingleOrDefault();
				if (multiPlotCursorData != null)
				{
					MultiPlotCursorDataList.Remove(multiPlotCursorData);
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
		MultiPlotCursorData multiPlotCursorData = MultiPlotCursorDataList.Where((MultiPlotCursorData x) => x.DatasetID == dataset.ID).SingleOrDefault();
		switch (propertyName)
		{
		case "Color":
			if (multiPlotCursorData != null)
			{
				multiPlotCursorData.Color = dataset.Color;
			}
			break;
		case "Name":
			if (multiPlotCursorData != null)
			{
				multiPlotCursorData.Name = dataset.Name;
			}
			break;
		case "PlotVisibility":
			if (!dataset.PlotVisibility)
			{
				((FrameworkElement)this).Height = double.NaN;
				if (multiPlotCursorData != null)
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
				val = Math.Min(val, MultiPlotCursorDataList.Count);
				MultiPlotCursorData item = new MultiPlotCursorData(dataset);
				MultiPlotCursorDataList.Insert(val, item);
				RefreshValues();
			}
			else if (multiPlotCursorData != null)
			{
				MultiPlotCursorDataList.Remove(multiPlotCursorData);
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
			RefreshValues();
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

	[DebuggerNonUserCode]
	static MultiPlotCursorWindowControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
