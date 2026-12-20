using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.DataLogExperiment.ViewModels;

public class DataLogExperimentViewModel : INotifyPropertyChanged, IWeakEventListener
{
	public const string EditPencilPredictionModePropertyName = "EditPencilPredictionMode";

	public const string IsPredictionDialogueVisiblePropertyName = "IsPredictionDialogueVisible";

	public const string XAxisRangePropertyName = "XAxisRange";

	public const string SelectedGraphProgrammingAxisViewModelPropertyName = "SelectedGraphProgrammingAxisViewModel";

	public const string SelectedGraphProgrammingAxisColorPropertyName = "SelectedGraphProgrammingAxisColor";

	public const string IsZone0EnabledPropertyName = "IsZone0Enabled";

	public const string IsZone1EnabledPropertyName = "IsZone1Enabled";

	public const string IsZone2EnabledPropertyName = "IsZone2Enabled";

	public const string Zone0ValuePropertyName = "Zone0Value";

	public const string Zone1ValuePropertyName = "Zone1Value";

	public const string Zone2ValuePropertyName = "Zone2Value";

	public const string IsExperimentConfiguredPropertyName = "IsExperimentConfigured";

	public const string ExperimentTabIndexPropertyName = "ExperimentTabIndex";

	public const string RateModePropertyName = "RateMode";

	public const string DurationUnitsPropertyName = "DurationUnits";

	public const string XAxisUnitsPropertyName = "XAxisUnits";

	public const string AxisSetsPropertyName = "AxisSets";

	public const string OscilloscopeDataSetsChartCollectionArrayPropertyName = "OscilloscopeDataSetsChartCollectionArray";

	public const string GraphChildrenPropertyName = "GraphChildren";

	public const string DataSetsChartCollectionArrayPropertyName = "DataSetsChartCollectionArray";

	public const string DurationPropertyName = "Duration";

	public const string RatePropertyName = "Rate";

	public const string IsHighFrequencyRatePropertyName = "IsHighFrequencyRate";

	public const string DataSetsPropertyName = "DataSets";

	public const string NonCurveFitDataSetsPropertyName = "NonCurveFitDataSets";

	public const string IsOscilloscopeModePropertyName = "IsOscilloscopeMode";

	public const string ConfigInfoListPropertyName = "ConfigInfoList";

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Dataset", Justification = "TODO")]
	public const string CalculatedDatasetFormulaPropertyName = "CalculatedDatasetFormula";

	public const string CalculatedDataSetNamePropertyName = "CalculatedDataSetName";

	public const string IsCalculatedDataSetFormulaValidPropertyName = "IsCalculatedDataSetFormulaValid";

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Dataset", Justification = "TODO")]
	public const string CalculatedDatasetUnitPropertyName = "CalculatedDatasetUnit";

	public const string ShowEnabledZonesPropertyName = "ShowEnabledZones";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Discretization", Justification = "This is an actual word.")]
	public const string TimeDiscretizationPropertyName = "TimeDiscretization";

	public const string ExperimentRunningPropertyName = "ExperimentRunning";

	public const string ClearOscilloscopeDataPropertyName = "ClearOscilloscopeData";

	public const string IsGraphProgrammingDisabledPropertyName = "IsGraphProgrammingDisabled";

	private bool _isPredictionDialogueVisible;

	private DatalogVerticalAxisViewModel _selectedGraphProgrammingAxisViewModel;

	private int _experimentTabIndex;

	private ObservableCollection<DatalogGraphChild> _graphChildren;

	private ObservableCollection<DatalogDataSetViewModel> _dataSets;

	private ObservableCollection<double> _timeDiscretization;

	[Import]
	public IClient Client { get; set; }

	[Import]
	public PortClaimerModel PortClaimerModel { get; set; }

	public bool EditPencilPredictionMode
	{
		get
		{
			return DataService.EditPencilPredictionMode;
		}
		set
		{
			using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change EditPencilPredictionMode", TransactionPurpose.User);
			DataService.EditPencilPredictionMode = value;
			activeTransaction.Commit();
		}
	}

	public bool IsPredictionDialogueVisible
	{
		get
		{
			return _isPredictionDialogueVisible;
		}
		set
		{
			if (value != _isPredictionDialogueVisible)
			{
				_isPredictionDialogueVisible = value;
				NotifyPropertyChanged("IsPredictionDialogueVisible");
			}
		}
	}

	public Range<double> XAxisRange
	{
		get
		{
			return new Range<double>(DataService.XAxisRange.Item1, DataService.XAxisRange.Item2);
		}
		set
		{
			if (DataService.XAxisRange.Item1 != value.Minimum || DataService.XAxisRange.Item2 != value.Maximum)
			{
				using (IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change XAxisRange", TransactionPurpose.User))
				{
					DataService.XAxisRange = new Tuple<double, double>(value.Minimum, value.Maximum);
					activeTransaction.Commit();
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<DatalogVerticalAxisViewModel> VerticalAxesList { get; set; }

	public DatalogVerticalAxisViewModel SelectedGraphProgrammingAxisViewModel
	{
		get
		{
			return _selectedGraphProgrammingAxisViewModel;
		}
		set
		{
			if (value != _selectedGraphProgrammingAxisViewModel && value != null)
			{
				_selectedGraphProgrammingAxisViewModel = value;
				PropertyChangedEventManager.AddListener(_selectedGraphProgrammingAxisViewModel, this, string.Empty);
				RefreshSelectedGraphProgrammingAxisViewModelProperties();
			}
		}
	}

	public SolidColorBrush SelectedGraphProgrammingAxisColor
	{
		get
		{
			if (SelectedGraphProgrammingAxisViewModel != null)
			{
				return SelectedGraphProgrammingAxisViewModel.TriggerColor;
			}
			return null;
		}
	}

	public bool IsZone0Enabled
	{
		get
		{
			if (SelectedGraphProgrammingAxisViewModel != null)
			{
				return SelectedGraphProgrammingAxisViewModel.IsZone0Enabled;
			}
			return false;
		}
		set
		{
			if (SelectedGraphProgrammingAxisViewModel != null)
			{
				using (IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change IsZone0Enabled", TransactionPurpose.User))
				{
					DataService.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.TransactionItems);
					SelectedGraphProgrammingAxisViewModel.IsZone0Enabled = value;
					activeTransaction.Commit();
				}
			}
		}
	}

	public bool IsZone1Enabled
	{
		get
		{
			if (SelectedGraphProgrammingAxisViewModel != null)
			{
				return SelectedGraphProgrammingAxisViewModel.IsZone1Enabled;
			}
			return false;
		}
		set
		{
			if (SelectedGraphProgrammingAxisViewModel != null)
			{
				using (IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change IsZone1Enabled", TransactionPurpose.User))
				{
					DataService.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.TransactionItems);
					SelectedGraphProgrammingAxisViewModel.IsZone1Enabled = value;
					activeTransaction.Commit();
				}
			}
		}
	}

	public bool IsZone2Enabled
	{
		get
		{
			if (SelectedGraphProgrammingAxisViewModel != null)
			{
				return SelectedGraphProgrammingAxisViewModel.IsZone2Enabled;
			}
			return false;
		}
		set
		{
			if (SelectedGraphProgrammingAxisViewModel != null)
			{
				using (IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change IsZone2Enabled", TransactionPurpose.User))
				{
					DataService.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.TransactionItems);
					SelectedGraphProgrammingAxisViewModel.IsZone2Enabled = value;
					activeTransaction.Commit();
				}
			}
		}
	}

	public string Zone0Value => SelectedGraphProgrammingAxisViewModel.Zone0VIName;

	public string Zone1Value => SelectedGraphProgrammingAxisViewModel.Zone1VIName;

	public string Zone2Value => SelectedGraphProgrammingAxisViewModel.Zone2VIName;

	public ObservableCollection<DataSetCalculationFunctionViewModel> Functions { get; private set; }

	public bool IsExperimentConfigured => DataService.IsExperimentConfigured;

	public int ExperimentTabIndex
	{
		get
		{
			if (DataService.IsExperimentConfigured)
			{
				return _experimentTabIndex;
			}
			return 0;
		}
		set
		{
			if (value != _experimentTabIndex)
			{
				_experimentTabIndex = value;
				NotifyPropertyChanged("ExperimentTabIndex");
			}
		}
	}

	public DatalogRateMode RateMode
	{
		get
		{
			return DataService.RateMode;
		}
		set
		{
			using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change experiment rate mode", TransactionPurpose.User);
			DataService.RateMode = value;
			activeTransaction.Commit();
		}
	}

	public DatalogDurationUnit DurationUnits
	{
		get
		{
			return DataService.DurationUnits;
		}
		set
		{
			using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change experiment duration units", TransactionPurpose.User);
			DataService.DurationUnits = value;
			activeTransaction.Commit();
		}
	}

	public DatalogDurationUnit XAxisUnits
	{
		get
		{
			return DataService.XAxisUnits;
		}
		set
		{
			DataService.XAxisUnits = value;
		}
	}

	public ObservableCollection<DatalogVerticalAxisViewModel> AxisSets { get; private set; }

	public DataLogExperimentDataService DataService { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public ObservableCollection<Tuple<string, ChartCollection<double, double>>> OscilloscopeDataSetsChartCollection { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "OK")]
	public ChartCollection<double, double>[] OscilloscopeDataSetsChartCollectionArray { get; set; }

	public ObservableCollection<DatalogGraphChild> GraphChildren
	{
		get
		{
			return _graphChildren;
		}
		private set
		{
			if (value != _graphChildren)
			{
				_graphChildren = value;
				NotifyPropertyChanged("GraphChildren");
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public ObservableCollection<Tuple<string, ChartCollection<double, double>>> DataSetsChartCollection { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "OK")]
	public ChartCollection<double, double>[] DataSetsChartCollectionArray
	{
		get
		{
			ChartCollection<double, double>[] array = new ChartCollection<double, double>[DataSetsChartCollection.Count];
			int num = 0;
			foreach (Tuple<string, ChartCollection<double, double>> item in DataSetsChartCollection)
			{
				array[num] = item.Item2;
				num++;
			}
			return array;
		}
	}

	public string Duration
	{
		get
		{
			if (DurationUnits == DatalogDurationUnit.Minutes)
			{
				return ConfiguredValueUtilities.GetUserValueString(Math.Round(DataService.Duration / 60.0, 2));
			}
			return ConfiguredValueUtilities.GetUserValueString(Math.Round(DataService.Duration, 2));
		}
		set
		{
			if (ConfiguredValueUtilities.TryParseUserValueString(value, BuiltinDataType.Double, out var value2))
			{
				using (IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change experiment duration", TransactionPurpose.User))
				{
					DataService.Duration = (double)value2;
					activeTransaction.Commit();
					return;
				}
			}
			NotifyPropertyChanged("Duration");
		}
	}

	public string DurationInSeconds => ConfiguredValueUtilities.GetUserValueString(DataService.Duration);

	public string Rate
	{
		get
		{
			return ConfiguredValueUtilities.GetUserValueString(Math.Round(DataService.Rate, 3));
		}
		set
		{
			if (ConfiguredValueUtilities.TryParseUserValueString(value, BuiltinDataType.Double, out var value2))
			{
				using (IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change experiment rate", TransactionPurpose.User))
				{
					DataService.Rate = (double)value2;
					activeTransaction.Commit();
					return;
				}
			}
			NotifyPropertyChanged("Rate");
		}
	}

	public bool IsHighFrequencyRate => DataService.IsHighFrequencyRate;

	public ObservableCollection<DatalogDataSetViewModel> DataSets
	{
		get
		{
			return _dataSets;
		}
		private set
		{
			if (value != _dataSets)
			{
				_dataSets = value;
				NotifyPropertyChanged("DataSets");
			}
		}
	}

	public ReadOnlyCollection<DatalogDataSetViewModel> NonCurveFitDataSets => new ReadOnlyCollection<DatalogDataSetViewModel>(DataSets.Where((DatalogDataSetViewModel dataset) => dataset.Source != DataSetSource.CurveFit).ToList());

	public bool IsOscilloscopeMode => DataService.IsOscilloscopeMode;

	public ObservableCollection<DatalogExpPortConfigInfoViewModel> ConfigInfoList
	{
		get
		{
			ObservableCollection<DatalogExpPortConfigInfoViewModel> configInfos = new ObservableCollection<DatalogExpPortConfigInfoViewModel>();
			DataService.ConfigurationManager.ConfigInfoList.ForEach((DatalogExpPortConfigInfo configInfo) =>
			{
				configInfos.Add(new DatalogExpPortConfigInfoViewModel(configInfo, DataService, Client));
			});
			return configInfos;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Dataset", Justification = "TODO")]
	public string CalculatedDatasetFormula
	{
		get
		{
			return DataService.CalculatedDatasetFormula;
		}
		set
		{
			using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change calculated dataset formula", TransactionPurpose.User);
			DataService.CalculatedDatasetFormula = value;
			activeTransaction.Commit();
		}
	}

	public string CalculatedDataSetName
	{
		get
		{
			return DataService.CalculatedDatasetName;
		}
		set
		{
			using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change calculated dataset name", TransactionPurpose.User);
			DataService.CalculatedDatasetName = value;
			activeTransaction.Commit();
		}
	}

	public bool IsCalculatedDataSetFormulaValid => DataService.IsCalculatedDatasetFormulaValid;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Dataset", Justification = "TODO")]
	public string CalculatedDatasetUnit
	{
		get
		{
			return DataService.CalculatedDatasetUnit;
		}
		set
		{
			using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change calculated dataset unit", TransactionPurpose.User);
			DataService.CalculatedDatasetUnit = value;
			activeTransaction.Commit();
		}
	}

	public string CalculatedDatasetNameWatermark => DataService.CalculatedDatasetNameWatermark;

	public string CalculatedDatasetUnitWatermark => DataService.CalculatedDatasetUnitWatermark;

	public bool ShowEnabledZones
	{
		get
		{
			return DataService.ShowEnabledZones;
		}
		set
		{
			using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change ShowEnabledZones", TransactionPurpose.User);
			DataService.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.TransactionItems);
			DataService.ShowEnabledZones = value;
			activeTransaction.Commit();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Discretization", Justification = "This is an actual word.")]
	public ObservableCollection<double> TimeDiscretization
	{
		get
		{
			return _timeDiscretization;
		}
		private set
		{
			if (value != _timeDiscretization)
			{
				_timeDiscretization = value;
				NotifyPropertyChanged("TimeDiscretization");
			}
		}
	}

	public DatalogDataSetViewModel SelectedDataSet => DataSets.Where((DatalogDataSetViewModel x) => x.IsSelected).SingleOrDefault();

	public bool ExperimentRunning => DataService.ExperimentRunning;

	public bool IsGraphProgrammingDisabled
	{
		get
		{
			if (!ExperimentRunning)
			{
				return DataService.ConnectedDeviceRuntimeType == "NXT";
			}
			return true;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public DataLogExperimentViewModel(DataLogExperimentDataService dataService, ICompositionHost host)
	{
		host.CompositionContainer.SatisfyImportsOnce(this);
		DataService = dataService;
		DataSetsChartCollection = new ObservableCollection<Tuple<string, ChartCollection<double, double>>>();
		OscilloscopeDataSetsChartCollection = new ObservableCollection<Tuple<string, ChartCollection<double, double>>>();
		VerticalAxesList = new ObservableCollection<DatalogVerticalAxisViewModel>();
		AxisSets = new ObservableCollection<DatalogVerticalAxisViewModel>();
		DataSets = new ObservableCollection<DatalogDataSetViewModel>();
		GraphChildren = new ObservableCollection<DatalogGraphChild>();
		TimeDiscretization = new ObservableCollection<double>();
		IsPredictionDialogueVisible = false;
		OscilloscopeDataSetsChartCollectionArray = new ChartCollection<double, double>[8];
		InitializeOscilloscopeCharts();
		Functions = new ObservableCollection<DataSetCalculationFunctionViewModel>
		{
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.AddFunctionText,
				FormulaString = "+",
				IsCharacterOperator = true
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.SubtractFunctionText,
				FormulaString = "-",
				IsCharacterOperator = true
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.DivideFunctionText,
				FormulaString = "/",
				IsCharacterOperator = true
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.MultiplyFunctionText,
				FormulaString = "*",
				IsCharacterOperator = true
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.AbsoluteValueFunctionText,
				FormulaString = "Abs()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.AverageFunctionText,
				FormulaString = "Avg()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.FloorFunctionText,
				FormulaString = "Floor()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.CeilingFunctionText,
				FormulaString = "Ceil()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.MinimumFunctionText,
				FormulaString = "Min()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.MaximumFunctionText,
				FormulaString = "Max()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.RoundFunctionText,
				FormulaString = "Round()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.SquareRootFunctionText,
				FormulaString = "Sqrt()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.SineFunctionText,
				FormulaString = "Sin()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.CosineFunctionText,
				FormulaString = "Cos()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.TangentFunctionText,
				FormulaString = "Tan()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.InverseTangent2FunctionText,
				FormulaString = "Atan2()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.NaturalLogFunctionText,
				FormulaString = "Ln()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.CommonLogFunctionText,
				FormulaString = "Log()"
			},
			new DataSetCalculationFunctionViewModel
			{
				DisplayName = Datalogging.DerivativeFunctionText,
				FormulaString = "Slope()"
			}
		};
		_selectedGraphProgrammingAxisViewModel = null;
		InitializeDataChartCollectionSetsToDataService();
		InitializeAxesFromDataService();
		InitializeGraphChildrenFromDataService();
		PropertyChangedEventManager.AddListener(DataService, this, string.Empty);
		DataService.OnDatasetCollectionChanged += ModelCollectionChangedHandler;
		DataService.Axes.CollectionChanged += Axes_CollectionChanged;
		DataService.DataSetDictionary.CollectionChanged += DataSetDictionary_CollectionChanged;
		DataService.OscilloscopeDatasets.CollectionChanged += OscilloscopeDatasets_CollectionChanged;
		DataService.GraphChildDictionary.CollectionChanged += GraphChildDictionary_CollectionChanged;
	}

	private void InitializeOscilloscopeCharts()
	{
		for (int i = 0; i < OscilloscopeDataSetsChartCollectionArray.Count(); i++)
		{
			OscilloscopeDataSetsChartCollectionArray[i] = new ChartCollection<double, double>();
		}
		NotifyPropertyChanged("OscilloscopeDataSetsChartCollectionArray");
	}

	private void GraphChildDictionary_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (DatalogGraphChild newItem in e.NewItems)
			{
				GraphChildren.Add(newItem);
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (DatalogGraphChild oldItem in e.OldItems)
			{
				GraphChildren.Remove(oldItem);
			}
			break;
		}
		}
	}

	private void DataSetDictionary_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			AddDatasetViewModel((DatalogDataSet)e.NewItems[0]);
			break;
		case NotifyCollectionChangedAction.Remove:
			RemoveDatasetViewModel((DatalogDataSet)e.OldItems[0]);
			break;
		}
	}

	private void Axes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (DatalogVerticalAxisModel newItem in e.NewItems)
			{
				AddVerticalAxisViewModel(newItem);
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (DatalogVerticalAxisModel oldItem in e.OldItems)
			{
				RemoveVerticalAxisViewModel(oldItem);
			}
			break;
		}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
		case NotifyCollectionChangedAction.Reset:
			break;
		}
	}

	private void OscilloscopeDatasets_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action != NotifyCollectionChangedAction.Add)
		{
			return;
		}
		foreach (Tuple<string, DatalogDataSet> newItem in e.NewItems)
		{
			OscilloscopeDataSetsChartCollection.Add(new Tuple<string, ChartCollection<double, double>>(newItem.Item1, OscilloscopeDataSetsChartCollectionArray[newItem.Item2.OscilloscopeIndex]));
		}
	}

	public void UpdatePlots()
	{
		DataService.UpdatePlots();
	}

	public void RefreshModel()
	{
		DataService.RefreshModel();
	}

	public void RefreshSelectedGraphProgrammingAxisViewModelProperties()
	{
		NotifyPropertyChanged("IsZone0Enabled");
		NotifyPropertyChanged("IsZone1Enabled");
		NotifyPropertyChanged("IsZone2Enabled");
		NotifyPropertyChanged("Zone0Value");
		NotifyPropertyChanged("Zone1Value");
		NotifyPropertyChanged("Zone2Value");
		NotifyPropertyChanged("SelectedGraphProgrammingAxisColor");
		NotifyPropertyChanged("SelectedGraphProgrammingAxisViewModel");
		foreach (DatalogVerticalAxisViewModel verticalAxes in VerticalAxesList)
		{
			if (verticalAxes == SelectedGraphProgrammingAxisViewModel)
			{
				verticalAxes.TriggerLock = false;
			}
			else
			{
				verticalAxes.TriggerLock = true;
			}
		}
		NotifyPropertyChanged("ChangeVerticalAxisZOrder");
	}

	public void SetDataSetSelection(string dataSetID)
	{
		DataService.SetDataSetSelection(dataSetID);
	}

	public void SetAxisSelection(string axisID)
	{
		DataService.SetAxisSelection(axisID);
	}

	public void ToggleOscilloscopeMode()
	{
		DataService.ToggleOscilloscopeMode();
	}

	public void StopOscilloscopeMode()
	{
		DataService.StopOscilloscopeMode();
	}

	public void AddDatalogGraphChild(DatalogGraphChildType graphChildType)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Add graph child", TransactionPurpose.User);
		DataService.AddDatalogGraphChild(graphChildType);
		activeTransaction.Commit();
	}

	public void RemoveDatalogGraphChild(string id)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Remove graph child", TransactionPurpose.User);
		DataService.RemoveDatalogGraphChild(id);
		activeTransaction.Commit();
	}

	public void CalculateDataSet(string formula, string unit)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Create calculated dataset", TransactionPurpose.User);
		DataService.CreateCalculatedDataSet(formula, unit);
		activeTransaction.Commit();
	}

	public void CreateFormulaPredictionDataSet(string newDataSetName, DatalogVerticalAxisViewModel axisViewModel, FormulaPredictionType formulaType, string formula, bool isEditPredictionMode)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Create formula prediction dataset", TransactionPurpose.NonUser);
		DataService.CreateFormulaPredictionDataSet(newDataSetName, axisViewModel.DatalogVerticalAxisModel, formulaType, formula, isEditPredictionMode);
		activeTransaction.Commit();
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public void CreatePencilPredictionDataSet(PencilPredictionInfo predictionInfoList, List<Point> predictionDataList, int index)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Create pencil prediction", TransactionPurpose.User);
		DataService.CreatePencilPredictionDataSet(predictionInfoList, predictionDataList, index);
		activeTransaction.Commit();
	}

	public double[] CalculateCurveFitDataSet(string controlID, DatalogCurveFit curveFitType, string dataSetName, double rangeMinXValue, double rangeMaxXValue)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Create curve fit dataset", TransactionPurpose.User);
		double[] result = DataService.CalculateCurveFitDataSet(controlID, curveFitType, dataSetName, rangeMinXValue, rangeMaxXValue);
		activeTransaction.Commit();
		return result;
	}

	private void InitializeDataChartCollectionSetsToDataService()
	{
		foreach (DatalogDataSet item in DataService.DataSetDictionary)
		{
			AddDatasetViewModel(item);
		}
	}

	private void InitializeAxesFromDataService()
	{
		foreach (DatalogVerticalAxisModel axis in DataService.Axes)
		{
			AddVerticalAxisViewModel(axis);
		}
	}

	private void InitializeGraphChildrenFromDataService()
	{
		foreach (DatalogGraphChild item in DataService.GraphChildDictionary)
		{
			GraphChildren.Add(item);
		}
	}

	public void SetGraphProgramTriggerVisibility(bool triggerVisibility)
	{
		foreach (DatalogVerticalAxisViewModel verticalAxes in VerticalAxesList)
		{
			verticalAxes.ShowEnabledTriggers = triggerVisibility;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void TakeSnapshot()
	{
		NotifyPropertyChanged("TakeSnapshot");
	}

	public void ShowPredictionDialogue(bool isEditPredictionMode)
	{
		if (isEditPredictionMode)
		{
			NotifyPropertyChanged("ShowEditPredictionDialogue");
		}
		else
		{
			NotifyPropertyChanged("ShowPredictionDialogue");
		}
		IsPredictionDialogueVisible = true;
	}

	public void ToggleEditPredictionMode()
	{
		NotifyPropertyChanged("ToggleEditPredictionMode");
	}

	public void RemoveDataSet(string dataSetID)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Remove dataset", TransactionPurpose.User);
		DataService.RemoveDataSet(dataSetID, isReplacement: false);
		activeTransaction.Commit();
	}

	public void ModifyPencilPredictionDataSet(DatalogDataSet dataSet, double timeIndex, double newValue)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Modify pencil prediction", TransactionPurpose.User);
		DataService.ModifyPencilPredictionDataset(dataSet, timeIndex, newValue);
		activeTransaction.Commit();
	}

	public void RemoveValuesFromSelectedDataSet(double startValue, double endValue)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Remove values from dataset", TransactionPurpose.User);
		DataService.RemoveValuesFromDataset(SelectedDataSet.ID, startValue, endValue);
		activeTransaction.Commit();
	}

	private DatalogVerticalAxisViewModel AddVerticalAxisViewModel(DatalogVerticalAxisModel newVerticalAxisModel)
	{
		DatalogVerticalAxisViewModel datalogVerticalAxisViewModel = new DatalogVerticalAxisViewModel(newVerticalAxisModel, DataService, Client);
		if (!newVerticalAxisModel.IsCalculatedAxis && !newVerticalAxisModel.IsGenericAxis)
		{
			VerticalAxesList.Add(datalogVerticalAxisViewModel);
			if (!VerticalAxesList.Contains(SelectedGraphProgrammingAxisViewModel))
			{
				SelectedGraphProgrammingAxisViewModel = datalogVerticalAxisViewModel;
			}
		}
		AxisSets.Add(datalogVerticalAxisViewModel);
		return datalogVerticalAxisViewModel;
	}

	private void ModifyTimeDiscretization(Point point)
	{
		if (TimeDiscretization.Count > 0)
		{
			bool flag = false;
			int num = 0;
			while (!flag)
			{
				if (point.X < TimeDiscretization[num])
				{
					TimeDiscretization.Insert(num, point.X);
					flag = true;
				}
				else if (point.X == TimeDiscretization[num])
				{
					flag = true;
				}
				else if (point.X > TimeDiscretization[num])
				{
					if (num + 1 >= TimeDiscretization.Count)
					{
						TimeDiscretization.Add(point.X);
						flag = true;
					}
					else
					{
						num++;
					}
				}
			}
		}
		else
		{
			TimeDiscretization.Add(point.X);
		}
	}

	private void ModifyTimeDiscretization(DatalogDataSetViewModel dataSet)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (Point dataPoint in dataSet.DataLogDataSetModel.DataPoints)
		{
			Point current = dataPoint;
			bool flag = false;
			if (TimeDiscretization.Count == 0)
			{
				TimeDiscretization.Add(current.X);
				flag = true;
			}
			while (!flag)
			{
				if (current.X < TimeDiscretization[num])
				{
					TimeDiscretization.Insert(num, current.X);
					flag = true;
				}
				else if (current.X == TimeDiscretization[num])
				{
					flag = true;
				}
				else if (current.X > TimeDiscretization[num])
				{
					if (num + 1 >= TimeDiscretization.Count)
					{
						TimeDiscretization.Add(current.X);
						flag = true;
					}
					else
					{
						num++;
					}
				}
			}
		}
	}

	private DatalogVerticalAxisViewModel RemoveVerticalAxisViewModel(DatalogVerticalAxisModel axis)
	{
		DatalogVerticalAxisViewModel datalogVerticalAxisViewModel = AxisSets.Where((DatalogVerticalAxisViewModel a) => a.ID == axis.ID).FirstOrDefault();
		if (datalogVerticalAxisViewModel != null)
		{
			AxisSets.Remove(datalogVerticalAxisViewModel);
		}
		if (VerticalAxesList.Contains(datalogVerticalAxisViewModel))
		{
			VerticalAxesList.Remove(datalogVerticalAxisViewModel);
			if (datalogVerticalAxisViewModel == SelectedGraphProgrammingAxisViewModel && VerticalAxesList.Count > 0)
			{
				SelectedGraphProgrammingAxisViewModel = VerticalAxesList[0];
			}
		}
		return datalogVerticalAxisViewModel;
	}

	private void AddDatasetViewModel(DatalogDataSet newDataset)
	{
		if (newDataset == null)
		{
			return;
		}
		if (newDataset.Source != DataSetSource.PencilPrediction)
		{
			ChartCollection<double, double> chartCollection;
			if (newDataset.Rate != 0.0 && newDataset.Duration != 0.0)
			{
				chartCollection = new ChartCollection<double, double>((int)Math.Ceiling(newDataset.Duration * newDataset.Rate + 100.0));
			}
			else
			{
				chartCollection = ((newDataset.Source != DataSetSource.CurveFit) ? new ChartCollection<double, double>(newDataset.DataPoints.Count) : new ChartCollection<double, double>(1024));
			}
			if (newDataset.DataPoints.Count > 0)
			{
				List<double> indices = newDataset.DataPoints.Select((Point p) => p.X).ToList();
				List<double> values = newDataset.DataPoints.Select((Point p) => p.Y).ToList();
				chartCollection.Append(indices, values);
			}
			Tuple<string, ChartCollection<double, double>> tuple = DataSetsChartCollection.Where((Tuple<string, ChartCollection<double, double>> x) => x.Item1 == newDataset.ID).SingleOrDefault();
			if (tuple == null)
			{
				DataSetsChartCollection.Add(new Tuple<string, ChartCollection<double, double>>(newDataset.ID, chartCollection));
			}
		}
		NotifyPropertyChanged("DataSetsChartCollectionArray");
		if (DataSets.Where((DatalogDataSetViewModel d) => d.ID == newDataset.ID).FirstOrDefault() == null)
		{
			int num = DataService.DataSetDictionary.IndexOf(newDataset);
			if (num >= 0)
			{
				DatalogDataSetViewModel datalogDataSetViewModel = new DatalogDataSetViewModel(newDataset, Client, this);
				ModifyTimeDiscretization(datalogDataSetViewModel);
				DataSets.Insert(num, datalogDataSetViewModel);
				NotifyPropertyChanged("DataSets");
				NotifyPropertyChanged("NonCurveFitDataSets");
				PropertyChangedEventManager.AddListener(newDataset, this, string.Empty);
			}
		}
	}

	private void RemoveDatasetViewModel(DatalogDataSet oldDataset)
	{
		if (oldDataset == null)
		{
			return;
		}
		Tuple<string, ChartCollection<double, double>> chartCollectionForDataset = GetChartCollectionForDataset(oldDataset);
		if (chartCollectionForDataset != null)
		{
			DataSetsChartCollection.Remove(chartCollectionForDataset);
		}
		NotifyPropertyChanged("DataSetsChartCollectionArray");
		DatalogDataSetViewModel datalogDataSetViewModel = DataSets.Where((DatalogDataSetViewModel d) => d.ID == oldDataset.ID).FirstOrDefault();
		if (datalogDataSetViewModel != null)
		{
			PropertyChangedEventManager.RemoveListener(datalogDataSetViewModel, this, string.Empty);
			DataSets.Remove(datalogDataSetViewModel);
		}
		TimeDiscretization = new ObservableCollection<double>();
		if (DataService.DataSetDictionary.Count != 0)
		{
			foreach (DatalogDataSetViewModel dataSet in DataSets)
			{
				ModifyTimeDiscretization(dataSet);
			}
		}
		NotifyPropertyChanged("DataSets");
		NotifyPropertyChanged("NonCurveFitDataSets");
	}

	private Tuple<string, ChartCollection<double, double>> GetChartCollectionForDataset(DatalogDataSet dataset)
	{
		Tuple<string, ChartCollection<double, double>> tuple = null;
		if (dataset.Source == DataSetSource.Oscilloscope)
		{
			return OscilloscopeDataSetsChartCollection.Where((Tuple<string, ChartCollection<double, double>> x) => x.Item1 == dataset.ID).SingleOrDefault();
		}
		return DataSetsChartCollection.Where((Tuple<string, ChartCollection<double, double>> x) => x.Item1 == dataset.ID).SingleOrDefault();
	}

	private static Tuple<string, ChartCollection<double, double>> CreateChartTuple(DatalogDataSet dataset)
	{
		return new Tuple<string, ChartCollection<double, double>>(dataset.ID, new ChartCollection<double, double>());
	}

	private static Tuple<string, ChartCollection<double, double>> CreateChartTuple(string id, ChartCollection<double, double> chart)
	{
		return new Tuple<string, ChartCollection<double, double>>(id, chart);
	}

	private void ReplacePointsInDatasetViewModel(DatalogDataSet dataset)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (dataset == null)
		{
			return;
		}
		if (dataset.Source != DataSetSource.CurveFit)
		{
			if (dataset.Source != DataSetSource.PencilPrediction)
			{
				ChartCollection<double, double> chartCollection = ((dataset.Rate != 0.0 && dataset.Duration != 0.0) ? new ChartCollection<double, double>((int)Math.Ceiling(dataset.Duration * dataset.Rate + 100.0)) : new ChartCollection<double, double>(dataset.DataPoints.Count));
				if (dataset.DataPoints.Count > 0)
				{
					foreach (Point dataPoint in dataset.DataPoints)
					{
						Point current = dataPoint;
						chartCollection.Append(current.X, current.Y);
					}
				}
				Tuple<string, ChartCollection<double, double>> chartCollectionForDataset = GetChartCollectionForDataset(dataset);
				if (chartCollectionForDataset != null)
				{
					int index = DataSetsChartCollection.IndexOf(chartCollectionForDataset);
					DataSetsChartCollection.Remove(chartCollectionForDataset);
					DataSetsChartCollection.Insert(index, CreateChartTuple(dataset.ID, chartCollection));
				}
			}
			NotifyPropertyChanged("DataSetsChartCollectionArray");
			if (dataset.Source != DataSetSource.CurveFit)
			{
				DatalogDataSetViewModel datalogDataSetViewModel = DataSets.Where((DatalogDataSetViewModel d) => d.ID == dataset.ID).FirstOrDefault();
				if (datalogDataSetViewModel != null)
				{
					ModifyTimeDiscretization(datalogDataSetViewModel);
					NotifyPropertyChanged("DataSets");
				}
			}
		}
		else
		{
			Tuple<string, ChartCollection<double, double>> chartCollectionForDataset2 = GetChartCollectionForDataset(dataset);
			List<double> list = dataset.DataPoints.Select((Point p) => p.X).ToList();
			List<double> values = dataset.DataPoints.Select((Point p) => p.Y).ToList();
			if (list.Count > 0)
			{
				chartCollectionForDataset2.Item2.Clear();
				chartCollectionForDataset2.Item2.Append(list, values);
			}
		}
	}

	public void ConvertDataSetUnits(string dataSetID, string oldUnit, string newUnit)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Convert Dataset Units", TransactionPurpose.User);
		DataService.ConvertDatasetUnits(dataSetID, oldUnit, newUnit);
		activeTransaction.Commit();
	}

	public void MoveDataSetToDifferentAxis(string dataSetID, string axisID, bool isNewAxis)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Move dataset to different axis", TransactionPurpose.User);
		DataService.MoveDatasetToDifferentAxis(dataSetID, axisID, isNewAxis);
		activeTransaction.Commit();
	}

	public void SetPlotVisibility(DatalogDataSet dataSet, bool visibility)
	{
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change plot visibility", TransactionPurpose.User);
		DataService.SetPlotVisibility(dataSet, visibility);
		activeTransaction.Commit();
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is DataLogExperimentDataService || sender is DatalogDataSet)
			{
				ModelPropertyChangedHandler(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DatalogVerticalAxisViewModel)
			{
				SelectedAxisViewModelPropertyChangedHandler(sender, (PropertyChangedEventArgs)e);
			}
		}
		return true;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void ModelPropertyChangedHandler(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "RateMode":
			NotifyPropertyChanged("RateMode");
			break;
		case "Rate":
			NotifyPropertyChanged("Rate");
			break;
		case "IsHighFrequencyRate":
			NotifyPropertyChanged("IsHighFrequencyRate");
			break;
		case "DurationUnits":
			NotifyPropertyChanged("DurationUnits");
			break;
		case "Duration":
			NotifyPropertyChanged("Duration");
			break;
		case "DataSetDictionary":
			NotifyPropertyChanged("DataSets");
			NotifyPropertyChanged("AxisSets");
			break;
		case "IsExperimentConfigured":
			NotifyPropertyChanged("IsExperimentConfigured");
			NotifyPropertyChanged("ExperimentTabIndex");
			break;
		case "IsOscilloscopeMode":
			NotifyPropertyChanged("IsOscilloscopeMode");
			break;
		case "OscilloscopeDatasets":
			NotifyPropertyChanged("OscilloscopeDataSetsChartCollectionArray");
			break;
		case "PlotVisibility":
			NotifyPropertyChanged("PlotVisibility");
			break;
		case "Color":
			NotifyPropertyChanged("Color");
			NotifyPropertyChanged("PlotPointShape");
			break;
		case "PlotPointShape":
			NotifyPropertyChanged("PlotPointShape");
			break;
		case "XAxisRange":
			NotifyPropertyChanged("XAxisRange");
			break;
		case "XAxisUnits":
			NotifyPropertyChanged("XAxisUnits");
			break;
		case "ShowEnabledZones":
			NotifyPropertyChanged("ShowEnabledZones");
			SetGraphProgramTriggerVisibility(DataService.ShowEnabledZones);
			break;
		case "CalculatedDatasetName":
			NotifyPropertyChanged("CalculatedDataSetName");
			break;
		case "CalculatedDatasetFormula":
			NotifyPropertyChanged("CalculatedDatasetFormula");
			break;
		case "CalculatedDatasetUnit":
			NotifyPropertyChanged("CalculatedDatasetUnit");
			break;
		case "IsCalculatedDatasetFormulaValid":
			NotifyPropertyChanged("IsCalculatedDataSetFormulaValid");
			break;
		case "ConfigInfoList":
			NotifyPropertyChanged("ConfigInfoList");
			break;
		case "ReplaceDataPoints":
			ReplacePointsInDatasetViewModel((DatalogDataSet)sender);
			NotifyPropertyChanged("ReplaceDataPoints");
			break;
		case "ExperimentRunning":
			NotifyPropertyChanged("ExperimentRunning");
			NotifyPropertyChanged("IsGraphProgrammingDisabled");
			break;
		case "ClearOscilloscopeData":
		{
			ChartCollection<double, double>[] oscilloscopeDataSetsChartCollectionArray = OscilloscopeDataSetsChartCollectionArray;
			foreach (ChartCollection<double, double> chartCollection in oscilloscopeDataSetsChartCollectionArray)
			{
				chartCollection.Clear();
			}
			OscilloscopeDataSetsChartCollection.Clear();
			NotifyPropertyChanged("ClearOscilloscopeData");
			break;
		}
		case "EditPencilPredictionMode":
			NotifyPropertyChanged("EditPencilPredictionMode");
			break;
		case "ConnectedDeviceRuntimeType":
			NotifyPropertyChanged("IsGraphProgrammingDisabled");
			break;
		case "IsGraphProgrammingDisabled":
			NotifyPropertyChanged("IsGraphProgrammingDisabled");
			break;
		}
	}

	private void ModelCollectionChangedHandler(object sender, DatalogModelCollectionChangedEventArgs e)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (e.Action != DatalogModelCollectionChangedAction.AddDataPoints)
		{
			return;
		}
		DatalogDataSet datalogDataSet = (DatalogDataSet)sender;
		GetChartCollectionForDataset(datalogDataSet)?.Item2.Append(e.DataPointIndices, e.DataPointValues);
		if (datalogDataSet.Source != DataSetSource.Oscilloscope)
		{
			for (int i = 0; i < e.DataPointIndices.Count; i++)
			{
				Point point = default;
				point.X = e.DataPointIndices[i];
				point.Y = e.DataPointValues[i];
				ModifyTimeDiscretization(point);
			}
		}
	}

	private void SelectedAxisViewModelPropertyChangedHandler(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "IsZone0Enabled":
			NotifyPropertyChanged("IsZone0Enabled");
			break;
		case "IsZone1Enabled":
			NotifyPropertyChanged("IsZone1Enabled");
			break;
		case "IsZone2Enabled":
			NotifyPropertyChanged("IsZone2Enabled");
			break;
		case "TriggerColor":
			NotifyPropertyChanged("SelectedGraphProgrammingAxisColor");
			break;
		}
	}

	internal void ModifyDatasetName(DatalogDataSet dataset, string newDatasetName)
	{
		newDatasetName = newDatasetName.Trim();
		if (string.IsNullOrWhiteSpace(newDatasetName) || !DataService.IsDatasetNameValid(newDatasetName))
		{
			newDatasetName = dataset.Name;
		}
		using IActiveTransaction activeTransaction = DataService.TransactionManager.BeginTransaction("Change dataset name", TransactionPurpose.User);
		dataset.Name = newDatasetName;
		activeTransaction.Commit();
	}
}
