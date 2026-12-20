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
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class DatalogDataTableControl : UserControl, IWeakEventListener
{
	public ItemsControl PointsItemsControl => DataSetPointsItemsControl;

	public const string UnknownValueString = "-";

	private const int Rows = 3;

	private const double MinimumColumnWidth = 50.0;

	public string StartTimeLabel = MessagesWarningsErrors.DatalogDataTableStartTimeLabel;

	private double _previousWidth = -1.0;

	private double _previousFirstColumnWidth = -1.0;

















	private int DataSetScrollBarRoundedValue => Convert.ToInt32(Math.Round(((RangeBase)DataSetScrollBar).Value));

	private ObservableCollection<DataTableDataSet> DisabledDataSets { get; set; }


	private int TimeScrollBarRoundedValue => Convert.ToInt32(Math.Round(((RangeBase)TimeScrollBar).Value));

	public DataLogExperimentViewModel ViewModel { get; private set; }

	private ObservableCollection<DataTableDataSet> VisibleDataSets { get; set; }

	private ObservableCollection<VisibleTimesViewModel> VisibleTimes { get; set; }

	public DatalogDataTableControl()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)TimeDiscretizationBorder).SizeChanged += TimeDiscretizationBorder_OnSizeChanged;
		((RangeBase)TimeScrollBar).ValueChanged += TimeScrollBar_OnValueChanged;
		((RangeBase)DataSetScrollBar).ValueChanged += DataSetScrollBar_OnValueChanged;
		VisibleTimes = new ObservableCollection<VisibleTimesViewModel>();
		TimeDiscretizationItemsControl.ItemsSource = VisibleTimes;
		DisabledDataSets = new ObservableCollection<DataTableDataSet>();
		DisabledDataSetPropertiesItemsControl.ItemsSource = DisabledDataSets;
		VisibleDataSets = new ObservableCollection<DataTableDataSet>();
		DataSetPropertiesItemsControl.ItemsSource = VisibleDataSets;
		DataSetPointsItemsControl.ItemsSource = VisibleDataSets;
		((FrameworkElement)this).DataContextChanged += DatalogDataTableControl_DataContextChanged;
		((FrameworkElement)this).Loaded += DatalogDataTableControl_Loaded;
	}

	public int GetVisibleDataSetsIndexOfDataSetViewModel(DatalogDataSetViewModel dataSetPropertiesGridDataContext)
	{
		int num = 0;
		int result = -1;
		foreach (DataTableDataSet visibleDataSet in VisibleDataSets)
		{
			if (visibleDataSet.ViewModel == dataSetPropertiesGridDataContext)
			{
				result = num;
			}
			num++;
		}
		return result;
	}

	private void DatalogDataTableControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (ViewModel != null)
		{
			PropertyChangedEventManager.RemoveListener(ViewModel, this, string.Empty);
			ViewModel.DataSets.CollectionChanged -= ViewModelDataSets_CollectionChanged;
		}
		if (((FrameworkElement)this).DataContext is DataLogExperimentViewModel)
		{
			ViewModel = (DataLogExperimentViewModel)((FrameworkElement)this).DataContext;
		}
		if (ViewModel != null)
		{
			PropertyChangedEventManager.AddListener(ViewModel, this, string.Empty);
			ViewModel.DataSets.CollectionChanged += ViewModelDataSets_CollectionChanged;
			Initialize();
		}
	}

	private void DatalogDataTableControl_Loaded(object sender, RoutedEventArgs e)
	{
		DatalogDataSetViewModel datalogDataSetViewModel = ViewModel.NonCurveFitDataSets.Where((DatalogDataSetViewModel x) => x.IsSelected).SingleOrDefault();
		if (datalogDataSetViewModel != null)
		{
			FocusSelectedDatasetRow(datalogDataSetViewModel);
		}
		if (ViewModel.ExperimentRunning)
		{
			((UIElement)SheetOfGlass).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)SheetOfGlass).Visibility = (Visibility)1;
		}
	}

	private void ViewModelDataSets_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (DatalogDataSetViewModel newItem in e.NewItems)
			{
				PropertyChangedEventManager.AddListener(newItem, this, string.Empty);
				UpdateEverything();
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (DatalogDataSetViewModel oldItem in e.OldItems)
			{
				PropertyChangedEventManager.RemoveListener(oldItem, this, string.Empty);
			}
			break;
		}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
		case NotifyCollectionChangedAction.Reset:
			break;
		}
	}

	private void DataSetScrollBar_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (Math.Round(e.OldValue) != Math.Round(e.NewValue))
		{
			UpdateEverything();
		}
	}

	private void DeleteDataSetButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is DatalogDataSetViewModel datalogDataSetViewModel)
		{
			datalogDataSetViewModel.RemoveDataSet();
		}
	}

	private void TextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			TextBox val = (TextBox)sender;
			string text = val.Text;
			if (!string.IsNullOrEmpty(text))
			{
				((Control)InvisibleFocusTextBox).Focus();
			}
		}
	}

	private void TextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TextBox val = (TextBox)sender;
		string text = val.Text;
		((DatalogDataSetViewModel)((FrameworkElement)val).DataContext).Name = text;
	}

	private void ListBoxItemTextBox_OnGotFocus(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		ListBoxItem val = VisualTreeWalker.FindAncestorOfType<ListBoxItem>((DependencyObject)(TextBox)sender);
		if (val != null)
		{
			val.IsSelected = true;
		}
	}

	private void ListBoxItemTextBox_OnLostFocus(object sender, RoutedEventArgs e)
	{
		TextBox val = (TextBox)((sender is TextBox) ? sender : null);
		if (val != null)
		{
			DataPointViewModel dataPointViewModel = (DataPointViewModel)((FrameworkElement)val).DataContext;
			DatalogDataSet datalogDataSet = dataPointViewModel.Point.DatalogDataSet;
			if (datalogDataSet != null && datalogDataSet.Source == DataSetSource.PencilPrediction && ConfiguredValueUtilities.TryParseUserValueString(val.Text, BuiltinDataType.Double, out var value))
			{
				((DataLogExperimentViewModel)((FrameworkElement)this).DataContext).ModifyPencilPredictionDataSet(datalogDataSet, dataPointViewModel.Point.Time, (double)value);
			}
		}
	}

	private void TimeDiscretizationBorder_OnSizeChanged(object sender, EventArgs e)
	{
		DetermineColumnSize(out var actualWidth, out var firstColumnWidth);
		if (_previousWidth != actualWidth || _previousFirstColumnWidth != firstColumnWidth)
		{
			UpdateEverything();
		}
	}

	private void TimeScrollBar_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (Math.Round(e.OldValue) != Math.Round(e.NewValue))
		{
			UpdateEverything();
		}
	}

	private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "DataSets":
			UpdateEverything();
			break;
		case "ExperimentRunning":
			if (ViewModel.ExperimentRunning)
			{
				((UIElement)SheetOfGlass).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)SheetOfGlass).Visibility = (Visibility)1;
			}
			break;
		}
	}

	private void DatasetViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		DatalogDataSetViewModel datasetViewModel = sender as DatalogDataSetViewModel;
		switch (propertyName)
		{
		case "AddDataPoint":
			if (datasetViewModel != null)
			{
				DataTableDataSet dataTableDataSet = VisibleDataSets.Where((DataTableDataSet x) => x.ViewModel == datasetViewModel).SingleOrDefault();
				if (dataTableDataSet != null)
				{
					UpdateEverything();
				}
			}
			break;
		case "IsSelected":
			if (datasetViewModel != null && datasetViewModel.IsSelected)
			{
				FocusSelectedDatasetRow(datasetViewModel);
			}
			break;
		}
	}

	private void FocusSelectedDatasetRow(DatalogDataSetViewModel datasetViewModel)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		DataTableDataSet dataTableDataSet = VisibleDataSets.Where((DataTableDataSet x) => x.ViewModel == datasetViewModel).SingleOrDefault();
		if (dataTableDataSet == null)
		{
			int num = ViewModel.NonCurveFitDataSets.IndexOf(datasetViewModel);
			if (num > ViewModel.NonCurveFitDataSets.Count - 3)
			{
				num = ViewModel.NonCurveFitDataSets.Count - 3;
			}
			((RangeBase)DataSetScrollBar).Value = num;
			UpdateEverything();
			dataTableDataSet = VisibleDataSets.Where((DataTableDataSet x) => x.ViewModel == datasetViewModel).SingleOrDefault();
			((UIElement)this).UpdateLayout();
		}
		int num2 = VisibleDataSets.IndexOf(dataTableDataSet);
		_ = DataSetPropertiesItemsControl.Items;
		ContentPresenter val;
		for (int num3 = 0; num3 < VisibleDataSets.Count; num3++)
		{
			val = (ContentPresenter)DataSetPropertiesItemsControl.ItemContainerGenerator.ContainerFromIndex(num3);
			if (val != null)
			{
				VisualTreeWalker.FindVisualChild<DataSetPropertiesGrid>((DependencyObject)(object)val)?.OnUnfocus(null, null);
			}
		}
		val = (ContentPresenter)DataSetPropertiesItemsControl.ItemContainerGenerator.ContainerFromIndex(num2);
		if (val != null)
		{
			DataSetPropertiesGrid dataSetPropertiesGrid = VisualTreeWalker.FindVisualChild<DataSetPropertiesGrid>((DependencyObject)(object)val);
			dataSetPropertiesGrid.OnFocus(null, null);
		}
	}

	private void TextBoxCell_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			ModifyDataset(sender);
		}
	}

	private void Icon_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)sender).DataContext is DatalogDataSetViewModel datasetViewModel)
		{
			FocusSelectedDatasetRow(datasetViewModel);
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is DataLogExperimentViewModel)
			{
				ViewModel_PropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DatalogDataSetViewModel)
			{
				DatasetViewModel_PropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
		}
		return true;
	}

	private void Initialize()
	{
		foreach (DatalogDataSetViewModel nonCurveFitDataSet in ViewModel.NonCurveFitDataSets)
		{
			PropertyChangedEventManager.AddListener(nonCurveFitDataSet, this, string.Empty);
		}
		InitializeScrollBars();
		UpdateEverything();
	}

	private void UpdateEverything()
	{
		UpdateDataSetScrollBar();
		UpdateVisibleDataSets(DataSetScrollBarRoundedValue);
		ResizeColumns();
		UpdateVisibleTimes(TimeScrollBarRoundedValue);
		UpdateVisiblePoints();
		UpdateTimeScrollBar();
	}

	private void InitializeScrollBars()
	{
		((RangeBase)TimeScrollBar).SmallChange = 1.0;
		((RangeBase)TimeScrollBar).LargeChange = 1.0;
		((RangeBase)TimeScrollBar).Maximum = 0.0;
		((RangeBase)TimeScrollBar).Minimum = 0.0;
		((RangeBase)TimeScrollBar).Value = 0.0;
		TimeScrollBar.ViewportSize = 1.0;
		((RangeBase)DataSetScrollBar).SmallChange = 1.0;
		((RangeBase)DataSetScrollBar).LargeChange = 1.0;
		((RangeBase)DataSetScrollBar).Maximum = 0.0;
		((RangeBase)DataSetScrollBar).Minimum = 0.0;
		((RangeBase)DataSetScrollBar).Value = 0.0;
		DataSetScrollBar.ViewportSize = 1.0;
	}

	private void DetermineColumnSize(out double actualWidth, out double firstColumnWidth)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		actualWidth = ((FrameworkElement)TimeDiscretizationItemsControl).ActualWidth;
		if (((Control)DataSetScrollBar).IsEnabled)
		{
			actualWidth -= ((FrameworkElement)DataSetScrollBar).ActualWidth;
		}
		TextBlock val = new TextBlock();
		val.Text = StartTimeLabel;
		firstColumnWidth = Math.Max(Math.Ceiling(((FrameworkElement)val).ActualWidth) + 4.0 + 1.0, 50.0);
		foreach (DataTableDataSet visibleDataSet in VisibleDataSets)
		{
			TextBlock val2 = new TextBlock();
			val2.Text = visibleDataSet.ViewModel.StartTime;
			double val3 = Math.Max(Math.Ceiling(((FrameworkElement)val2).ActualWidth) + 4.0 + 1.0, 50.0);
			firstColumnWidth = Math.Max(firstColumnWidth, val3);
		}
	}

	private void ResizeColumns()
	{
		DetermineColumnSize(out var actualWidth, out var firstColumnWidth);
		if (_previousWidth == actualWidth && _previousFirstColumnWidth == firstColumnWidth)
		{
			return;
		}
		_previousWidth = actualWidth;
		_previousFirstColumnWidth = firstColumnWidth;
		double num = actualWidth - firstColumnWidth;
		if (num > 0.0)
		{
			double num2 = Math.Floor(num / 50.0);
			double num3 = ((num2 == 0.0) ? 0.0 : Math.Floor(num / num2));
			while ((double)VisibleTimes.Count > num2 + 1.0)
			{
				VisibleTimes.RemoveAt(VisibleTimes.Count - 1);
			}
			while ((double)VisibleTimes.Count < num2 + 1.0)
			{
				VisibleTimes.Add(new VisibleTimesViewModel());
			}
			VisibleTimes[0].ColumnWidth = firstColumnWidth;
			for (int i = 1; i < VisibleTimes.Count; i++)
			{
				VisibleTimes[i].ColumnWidth = num3 - 1.0;
			}
		}
	}

	private void UpdateDataSetScrollBar()
	{
		if (ViewModel.DataSets.Count < 3)
		{
			((Control)DataSetScrollBar).IsEnabled = false;
			((UIElement)DataSetScrollBar).Visibility = (Visibility)1;
			return;
		}
		((Control)DataSetScrollBar).IsEnabled = true;
		((UIElement)DataSetScrollBar).Visibility = (Visibility)0;
		((RangeBase)DataSetScrollBar).Maximum = ViewModel.DataSets.Count - 3;
		if ((double)DataSetScrollBarRoundedValue > ((RangeBase)DataSetScrollBar).Maximum)
		{
			((RangeBase)DataSetScrollBar).Value = ((RangeBase)DataSetScrollBar).Maximum;
		}
	}

	private void UpdateTimeScrollBar()
	{
		if (ViewModel == null)
		{
			return;
		}
		if (ViewModel.TimeDiscretization.Count < VisibleTimes.Count)
		{
			((Control)TimeScrollBar).IsEnabled = false;
		}
		else
		{
			((Control)TimeScrollBar).IsEnabled = true;
			((RangeBase)TimeScrollBar).Maximum = ViewModel.TimeDiscretization.Count - VisibleTimes.Count + 1;
			if ((double)TimeScrollBarRoundedValue > ((RangeBase)TimeScrollBar).Maximum)
			{
				((RangeBase)TimeScrollBar).Value = ((RangeBase)TimeScrollBar).Maximum;
			}
		}
		((UIElement)EmptyBox1).Visibility = (Visibility)1;
		((UIElement)EmptyBox2).Visibility = (Visibility)1;
		((UIElement)EmptyBox3).Visibility = (Visibility)1;
		if (((Control)TimeScrollBar).IsEnabled && VisibleDataSets.Count > 0 && (double)TimeScrollBarRoundedValue < ((RangeBase)TimeScrollBar).Maximum)
		{
			double actualWidth = ((FrameworkElement)TimeDiscretizationItemsControl).ActualWidth;
			double val = ((VisibleTimes.Count < 2) ? 0.0 : (actualWidth - (VisibleTimes[0].ColumnWidth + 1.0 + (double)(VisibleTimes.Count - 1) * (VisibleTimes[1].ColumnWidth + 1.0))));
			val = Math.Max(val, 0.0);
			if (VisibleDataSets.Count >= 1)
			{
				((UIElement)EmptyBox1).Visibility = (Visibility)0;
				((FrameworkElement)EmptyBox1).Width = val;
			}
			if (VisibleDataSets.Count >= 2)
			{
				((UIElement)EmptyBox2).Visibility = (Visibility)0;
				((FrameworkElement)EmptyBox2).Width = val;
			}
			if (VisibleDataSets.Count >= 3)
			{
				((UIElement)EmptyBox3).Visibility = (Visibility)0;
				((FrameworkElement)EmptyBox3).Width = val;
			}
		}
	}

	private void UpdateVisibleTimes(int startingIndex)
	{
		if (ViewModel == null)
		{
			return;
		}
		if (VisibleTimes.Count > 0 && startingIndex + VisibleTimes.Count - 1 > ViewModel.TimeDiscretization.Count)
		{
			startingIndex = Math.Max(0, ViewModel.TimeDiscretization.Count - (VisibleTimes.Count - 1));
		}
		if (VisibleTimes.Count <= 0)
		{
			return;
		}
		VisibleTimes[0].Text = StartTimeLabel;
		int num = startingIndex;
		for (int i = 1; i < VisibleTimes.Count; i++)
		{
			if (num < ViewModel.TimeDiscretization.Count)
			{
				VisibleTimes[i].Text = ConfiguredValueUtilities.GetUserValueString(ViewModel.TimeDiscretization[num]);
			}
			else
			{
				VisibleTimes[i].Text = string.Empty;
			}
			num++;
		}
	}

	private void UpdateVisiblePoints()
	{
		if (VisibleTimes.Count == 0 || ViewModel == null)
		{
			return;
		}
		foreach (DataTableDataSet visibleDataSet in VisibleDataSets)
		{
			List<VisibleTimesViewModel> list = VisibleTimes.Where((VisibleTimesViewModel a) => !a.IsEmpty).ToList();
			while (visibleDataSet.Points.Count > list.Count)
			{
				visibleDataSet.Points.RemoveAt(visibleDataSet.Points.Count - 1);
			}
			while (visibleDataSet.Points.Count < list.Count)
			{
				visibleDataSet.Points.Add(new DataPointViewModel
				{
					Point = new DataPoint()
				});
			}
			visibleDataSet.Points[0].Point.DatalogDataSet = visibleDataSet.ViewModel.DataLogDataSetModel;
			visibleDataSet.Points[0].Point.IsReadOnly = true;
			visibleDataSet.Points[0].Point.Value = visibleDataSet.ViewModel.StartTime;
			visibleDataSet.Points[0].ColumnWidth = VisibleTimes[0].ColumnWidth;
			int num = 1;
			foreach (VisibleTimesViewModel item in list.Skip(1))
			{
				string value = "-";
				object value2 = -1.0;
				if (ConfiguredValueUtilities.TryParseUserValueString(item.Text, BuiltinDataType.Double, out value2))
				{
					double num2 = Math.Round(visibleDataSet.ViewModel.DataLogDataSetModel.GetDataPointYValueFromXValue((double)value2), 2);
					if (!double.IsNaN(num2))
					{
						value = ConfiguredValueUtilities.GetUserValueString(num2);
					}
				}
				bool isReadOnly = visibleDataSet.ViewModel.Source != DataSetSource.PencilPrediction;
				visibleDataSet.Points[num].Point.DatalogDataSet = visibleDataSet.ViewModel.DataLogDataSetModel;
				visibleDataSet.Points[num].Point.IsReadOnly = isReadOnly;
				visibleDataSet.Points[num].Point.Time = (double)value2;
				visibleDataSet.Points[num].Point.Value = value;
				visibleDataSet.Points[num].ColumnWidth = VisibleTimes[num].ColumnWidth;
				num++;
			}
		}
	}

	private void UpdateVisibleDataSets(int startingIndex)
	{
		int num = 0;
		if (ViewModel == null)
		{
			return;
		}
		if (ViewModel.NonCurveFitDataSets.Count >= startingIndex)
		{
			List<DatalogDataSetViewModel> list = new List<DatalogDataSetViewModel>();
			for (int i = startingIndex; i < ViewModel.NonCurveFitDataSets.Count; i++)
			{
				if (num < 3)
				{
					list.Add(ViewModel.NonCurveFitDataSets[i]);
					num++;
				}
			}
			List<DataTableDataSet> list2 = new List<DataTableDataSet>();
			foreach (DataTableDataSet dataSet in VisibleDataSets)
			{
				Func<DatalogDataSetViewModel, bool> predicate = (DatalogDataSetViewModel a) => a == dataSet.ViewModel;
				if (!list.Where(predicate).Any())
				{
					list2.Add(dataSet);
				}
			}
			foreach (DataTableDataSet item in list2)
			{
				VisibleDataSets.Remove(item);
			}
			int num2 = 0;
			foreach (DatalogDataSetViewModel item2 in list)
			{
				if (VisibleDataSets.Count < num2 + 1 || VisibleDataSets[num2].ViewModel != item2)
				{
					VisibleDataSets.Insert(num2, new DataTableDataSet
					{
						ViewModel = item2
					});
				}
				num2++;
			}
		}
		DisabledDataSets.Clear();
		if (3 - num > 0)
		{
			for (int num3 = 0; num3 < 3 - num; num3++)
			{
				DisabledDataSets.Add(new DataTableDataSet
				{
					ViewModel = new DatalogDataSetViewModel(new DatalogDataSet(), ViewModel.Client, ViewModel)
				});
			}
		}
	}

	private void ModifyDataset(object sender)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet datalogDataSet = ((DataPointViewModel)((FrameworkElement)sender).DataContext).Point.DatalogDataSet;
		if (datalogDataSet.Source == DataSetSource.PencilPrediction)
		{
			string text = ((TextBox)sender).Text;
			double time = ((DataPointViewModel)((FrameworkElement)sender).DataContext).Point.Time;
			if (ConfiguredValueUtilities.TryParseUserValueString(text, BuiltinDataType.Double, out var value))
			{
				((DataLogExperimentViewModel)((FrameworkElement)this).DataContext).ModifyPencilPredictionDataSet(datalogDataSet, time, (double)value);
			}
		}
	}

}
