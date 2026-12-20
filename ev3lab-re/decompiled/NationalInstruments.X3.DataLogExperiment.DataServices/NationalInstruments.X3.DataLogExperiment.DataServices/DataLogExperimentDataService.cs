using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;
using NationalInstruments.SourceModel;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using VirtualMachine.TextCompiler;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

[Export(typeof(DataLogExperimentDataService))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class DataLogExperimentDataService : Content, IPartImportsSatisfiedNotification, IWeakEventListener, IProvideScriptingCompanion, IAsyncTransactionCreator
{
	private const double DefaultXAxisScale = 10.0;

	private const string XAxisID = "xAxis";

	private const string XAxisLabel = "Time";

	private const string GenericAxisID = "GenericAxis";

	private const double HighFrequencyPeriod = 0.01;

	private const double MaxNumberOfGraphChildren = 10.0;

	public const int MaxNumberOscilloscopeDatasets = 8;

	private const string SDataRDFHeader = "sData";

	private const double MinSamplesPerSecondRateEV3 = 1.0;

	private const double MaxSamplesPerSecondRateEV3 = 1000.0;

	private const double MinSecondsBetweenSamplesRateEV3 = 0.001;

	private const double MinSamplesPerSecondRateNXT = 1.0;

	private const double MaxSamplesPerSecondRateNXT = 10.0;

	private const double MinSecondsBetweenSamplesRateNXT = 0.1;

	private const double MinDuration = 0.01;

	public const int MaxNumberImportedExperiments = 15;

	private const double DefaultAxisMin = 0.0;

	private const double DefaultAxisMax = 100.0;

	private const double DefaultRate = 10.0;

	private const double MaxNumberOfDatasetPoints = 1000000.0;

	public const string XAxisRangePropertyName = "XAxisRange";

	public const string RateModePropertyName = "RateMode";

	public const string XAxisUnitsPropertyName = "XAxisUnits";

	public const string DurationUnitsPropertyName = "DurationUnits";

	public const string AxesPropertyName = "Axes";

	public const string DatalogGraphChildDictionaryPropertyName = "GraphChildDictionary";

	public const string DataSetDictionaryPropertyName = "DataSetDictionary";

	public const string OscilloscopeDatasetsPropertyName = "OscilloscopeDatasets";

	public const string DurationPropertyName = "Duration";

	public const string RatePropertyName = "Rate";

	public const string IsHighFrequencyRatePropertyName = "IsHighFrequencyRate";

	public const string IsOscilloscopeModePropertyName = "IsOscilloscopeMode";

	public const string IsExperimentConfiguredPropertyName = "IsExperimentConfigured";

	public const string CalculatedDatasetFormulaPropertyName = "CalculatedDatasetFormula";

	public const string IsCalculatedDatasetFormulaValidPropertyName = "IsCalculatedDatasetFormulaValid";

	public const string CalculatedDatasetNamePropertyName = "CalculatedDatasetName";

	public const string CalculatedDatasetUnitPropertyName = "CalculatedDatasetUnit";

	public const string ShowEnabledZonesPropertyName = "ShowEnabledZones";

	public const string ExperimentRunningPropertyName = "ExperimentRunning";

	public const string ConnectedDeviceRuntimeTypePropertyName = "ConnectedDeviceRuntimeType";

	public const string ClearOscilloscopeDataPropertyName = "ClearOscilloscopeData";

	public const string EditPencilPredictionModePropertyName = "EditPencilPredictionMode";

	private const string DatalogScriptingCompanionPrefix = "__ScriptingCompanion_";

	private double _dataLogPeriod_s;

	private Parser _datasetCalculationParser;

	private Tuple<double, double> _xAxisRange;

	private DatalogRateMode _rateMode;

	private DatalogDurationUnit _xAxisUnits;

	private DatalogDurationUnit _durationUnits;

	private DatalogExperimentConfigurationManager _configurationManager;

	private double _duration;

	private double _rate;

	private bool _isHighFrequencyRate;

	private bool _isOscilloscopeMode;

	private bool _isExperimentConfigured;

	private string _calculatedDatasetFormula;

	private bool _isCalculatedDatasetFormulaValid;

	private string _calculatedDatasetName;

	private string _calculatedDatasetUnit;

	private bool _showEnabledZones;

	private bool _experimentRunning;

	private string _connectedDeviceRuntimeType;

	private bool _editPencilPredictionMode;

	private DateTime _sessionUpdateStartTime = DateTime.Now;

	private double _sessionTimeout = 30.0;

	private double _delta;

	private List<Tuple<string, List<double>, List<double>>> _bufferedDatalogPoints = new List<Tuple<string, List<double>, List<double>>>();

	private List<Tuple<string, List<double>, List<double>>> _bufferedOscilloscopePoints = new List<Tuple<string, List<double>, List<double>>>();

	private List<string> _currentDatalogSessionDatasets = new List<string>();

	public bool ImportExperimentMode { get; set; }

	[Import]
	public ModeSelectorModel ModeSelectorModel { get; set; }

	[Import]
	public PortClaimerModel PortClaimerModel { get; set; }

	[Import]
	public DeviceModel TheDeviceModel { get; set; }

	public ModeSelectorCategory RootCategory => ModeSelectorModel.ModeSelectorCategories.Where((ModeSelectorCategory t) => t.Name == "Datalogger").FirstOrDefault();

	public Tuple<double, double> XAxisRange
	{
		get
		{
			return _xAxisRange;
		}
		set
		{
			bool flag = false;
			if (value.Item1 < 0.0)
			{
				value = new Tuple<double, double>(0.0, value.Item2);
				flag = true;
			}
			if (value.Item1 != _xAxisRange.Item1 || value.Item2 != _xAxisRange.Item2)
			{
				Tuple<double, double> xAxisRange = _xAxisRange;
				_xAxisRange = value;
				TransactionRecruiter.EnlistPropertyItem(this, "XAxisRange", xAxisRange, _xAxisRange, (Tuple<double, double> d, TransactionItemCallbackReason _) =>
				{
					_xAxisRange = d;
				}, TransactionHints.Semantic);
			}
			else if (flag)
			{
				OnPropertyChanged("XAxisRange");
			}
		}
	}

	public DatalogRateMode RateMode
	{
		get
		{
			return _rateMode;
		}
		set
		{
			if (value != _rateMode)
			{
				DatalogRateMode rateMode = _rateMode;
				_rateMode = value;
				TransactionRecruiter.EnlistPropertyItem(this, "RateMode", rateMode, _rateMode, (DatalogRateMode d, TransactionItemCallbackReason _) =>
				{
					_rateMode = d;
				}, TransactionHints.Semantic);
				Rate = _rate;
			}
		}
	}

	public DatalogDurationUnit XAxisUnits
	{
		get
		{
			return _xAxisUnits;
		}
		set
		{
			if (value != _xAxisUnits)
			{
				_xAxisUnits = value;
				OnPropertyChanged("XAxisUnits");
			}
		}
	}

	public DatalogDurationUnit DurationUnits
	{
		get
		{
			return _durationUnits;
		}
		set
		{
			if (value != _durationUnits)
			{
				if (ImportExperimentMode)
				{
					_durationUnits = value;
				}
				DatalogDurationUnit durationUnits = _durationUnits;
				_durationUnits = value;
				TransactionRecruiter.EnlistPropertyItem(this, "DurationUnits", durationUnits, _durationUnits, (DatalogDurationUnit d, TransactionItemCallbackReason _) =>
				{
					_durationUnits = d;
				}, TransactionHints.Semantic);
				SetDuration(Duration, isUnitChange: true);
			}
		}
	}

	public DatalogExperimentConfigurationManager ConfigurationManager
	{
		get
		{
			return _configurationManager;
		}
		private set
		{
			if (value != _configurationManager)
			{
				_configurationManager = value;
			}
		}
	}

	public TypeFilteredCollection<DatalogVerticalAxisModel, Element> Axes { get; private set; }

	public TypeFilteredCollection<DatalogGraphChild, Element> GraphChildDictionary { get; private set; }

	public TypeFilteredCollection<DatalogDataSet, Element> DataSetDictionary { get; private set; }

	public ObservableCollection<Tuple<string, DatalogDataSet>> OscilloscopeDatasets { get; set; }

	public double Duration
	{
		get
		{
			return _duration;
		}
		set
		{
			if (value >= 0.01)
			{
				SetDuration(value, isUnitChange: false);
			}
			else
			{
				OnPropertyChanged("Duration");
			}
		}
	}

	public double Rate
	{
		get
		{
			return _rate;
		}
		set
		{
			double num = CoerceDurationOrRateToPreventTooManyDatasetPoints("Rate", Duration, value);
			double num2 = num;
			double num3;
			double num4;
			double num5;
			if (TheDeviceModel.RuntimeType == "NXT")
			{
				num3 = 1.0;
				num4 = 10.0;
				num5 = 0.1;
			}
			else
			{
				num3 = 1.0;
				num4 = 1000.0;
				num5 = 0.001;
			}
			if (RateMode == DatalogRateMode.SamplesPerSecond)
			{
				if (num < num3)
				{
					num2 = num3;
				}
				else if (num > num4)
				{
					num2 = num4;
				}
				num2 = Math.Round(num2);
			}
			else if (num < num5)
			{
				num2 = num5;
			}
			if (num2 != _rate)
			{
				double rate = _rate;
				_rate = num2;
				TransactionRecruiter.EnlistPropertyItem(this, "Rate", rate, _rate, (double d, TransactionItemCallbackReason _) =>
				{
					_rate = d;
				}, TransactionHints.Semantic);
			}
			if (value != num2)
			{
				OnPropertyChanged("Rate");
			}
		}
	}

	public bool IsHighFrequencyRate
	{
		get
		{
			return _isHighFrequencyRate;
		}
		set
		{
			_isHighFrequencyRate = value;
			OnPropertyChanged("IsHighFrequencyRate");
		}
	}

	public bool IsOscilloscopeMode
	{
		get
		{
			return _isOscilloscopeMode;
		}
		private set
		{
			if (value != _isOscilloscopeMode)
			{
				_isOscilloscopeMode = value;
				OnPropertyChanged("IsOscilloscopeMode");
			}
		}
	}

	public bool IsExperimentConfigured
	{
		get
		{
			return _isExperimentConfigured;
		}
		private set
		{
			_isExperimentConfigured = value;
			OnPropertyChanged("IsExperimentConfigured");
		}
	}

	public string CalculatedDatasetFormula
	{
		get
		{
			return _calculatedDatasetFormula;
		}
		set
		{
			if (value != _calculatedDatasetFormula)
			{
				string calculatedDatasetFormula = _calculatedDatasetFormula;
				_calculatedDatasetFormula = value;
				TransactionRecruiter.EnlistPropertyItem(this, "CalculatedDatasetFormula", calculatedDatasetFormula, _calculatedDatasetFormula, (string d, TransactionItemCallbackReason _) =>
				{
					_calculatedDatasetFormula = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsCalculatedDatasetFormulaValid
	{
		get
		{
			return _isCalculatedDatasetFormulaValid;
		}
		set
		{
			if (value != _isCalculatedDatasetFormulaValid)
			{
				_isCalculatedDatasetFormulaValid = value;
				OnPropertyChanged("IsCalculatedDatasetFormulaValid");
			}
		}
	}

	public string CalculatedDatasetName
	{
		get
		{
			return _calculatedDatasetName;
		}
		set
		{
			if (value != _calculatedDatasetName)
			{
				string calculatedDatasetName = _calculatedDatasetName;
				_calculatedDatasetName = SanitizeDatasetName(value, addInitialIndex: false);
				TransactionRecruiter.EnlistPropertyItem(this, "CalculatedDatasetName", calculatedDatasetName, _calculatedDatasetName, (string d, TransactionItemCallbackReason _) =>
				{
					_calculatedDatasetName = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string CalculatedDatasetUnit
	{
		get
		{
			return _calculatedDatasetUnit;
		}
		set
		{
			if (value != _calculatedDatasetUnit)
			{
				string calculatedDatasetUnit = _calculatedDatasetUnit;
				_calculatedDatasetUnit = value;
				TransactionRecruiter.EnlistPropertyItem(this, "CalculatedDatasetUnit", calculatedDatasetUnit, _calculatedDatasetUnit, (string d, TransactionItemCallbackReason _) =>
				{
					_calculatedDatasetUnit = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string CalculatedDatasetNameWatermark => Datalogging.CalculatedDatasetBaseName;

	public string CalculatedDatasetUnitWatermark => Datalogging.CalculatedDatasetUnitsDefaultText;

	public bool ShowEnabledZones
	{
		get
		{
			return _showEnabledZones;
		}
		set
		{
			if (value != _showEnabledZones)
			{
				bool showEnabledZones = _showEnabledZones;
				_showEnabledZones = value;
				TransactionRecruiter.EnlistPropertyItem(this, "ShowEnabledZones", showEnabledZones, _showEnabledZones, (bool d, TransactionItemCallbackReason _) =>
				{
					_showEnabledZones = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool ExperimentRunning
	{
		get
		{
			return _experimentRunning;
		}
		set
		{
			_experimentRunning = value;
			OnPropertyChanged("ExperimentRunning");
		}
	}

	public string ConnectedDeviceRuntimeType
	{
		get
		{
			return _connectedDeviceRuntimeType;
		}
		set
		{
			_connectedDeviceRuntimeType = value;
			OnPropertyChanged("ConnectedDeviceRuntimeType");
		}
	}

	public bool HasData
	{
		get
		{
			bool result = false;
			foreach (DatalogDataSet item in DataSetDictionary)
			{
				if (item.DataPoints.Count > 0)
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	public bool EditPencilPredictionMode
	{
		get
		{
			return _editPencilPredictionMode;
		}
		set
		{
			if (value != _editPencilPredictionMode)
			{
				bool editPencilPredictionMode = _editPencilPredictionMode;
				_editPencilPredictionMode = value;
				TransactionRecruiter.EnlistPropertyItem(this, "EditPencilPredictionMode", editPencilPredictionMode, _editPencilPredictionMode, (bool d, TransactionItemCallbackReason _) =>
				{
					_editPencilPredictionMode = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public DataLogExperiment DataLogExperiment => Parent as DataLogExperiment;

	[Import]
	public IX3VIDependencyCreator X3VIDependencyCreator { get; set; }

	public string ScriptingCompanionName { get; private set; }

	public VirtualInstrument ScriptingCompanion
	{
		get
		{
			SourceFileReference scriptingCompanionEnvoy = ScriptingCompanionEnvoy;
			return (scriptingCompanionEnvoy != null && scriptingCompanionEnvoy.ReferencedFileLoaded) ? (scriptingCompanionEnvoy.ReferencedFile.MainDefinition as VirtualInstrument) : null;
		}
	}

	public SourceFileReference ScriptingCompanionEnvoy => (from t in File.Envoy.Children.OfType<SourceFileReference>()
		where t.Name.ToString().Equals(ScriptingCompanionName, StringComparison.Ordinal)
		select t).FirstOrDefault();

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public X3ScriptingSupport X3ScriptingSupport { get; set; }

	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	[Import]
	public GPScriptHelper GPScriptHelper { get; set; }

	public event EventHandler<DatalogModelCollectionChangedEventArgs> OnDatasetCollectionChanged;

	private void SetDuration(double newDuration, bool isUnitChange)
	{
		if (DurationUnits == DatalogDurationUnit.Seconds)
		{
			if (isUnitChange)
			{
				newDuration /= 60.0;
			}
		}
		else
		{
			newDuration *= 60.0;
		}
		newDuration = CoerceDurationOrRateToPreventTooManyDatasetPoints("Duration", newDuration, Rate);
		if (newDuration != _duration)
		{
			double duration = _duration;
			_duration = newDuration;
			if (!ImportExperimentMode && XAxisRange.Item1 < _duration)
			{
				XAxisRange = new Tuple<double, double>(XAxisRange.Item1, _duration);
			}
			TransactionRecruiter.EnlistPropertyItem(this, "Duration", duration, _duration, (double d, TransactionItemCallbackReason _) =>
			{
				_duration = d;
			}, TransactionHints.Semantic);
		}
		else
		{
			OnPropertyChanged("Duration");
		}
	}

	private double CoerceDurationOrRateToPreventTooManyDatasetPoints(string propertyToCoerce, double duration, double rate)
	{
		if (rate == 0.0)
		{
			return 0.0;
		}
		if (RateMode == DatalogRateMode.SecondsBetweenSamples)
		{
			rate = 1.0 / rate;
		}
		double num;
		double num2;
		switch (propertyToCoerce)
		{
		case "Duration":
			num = duration;
			num2 = rate;
			break;
		default:
			num = rate;
			num2 = duration;
			break;
		}
		if (duration * rate > 1000000.0)
		{
			num = 1000000.0 / num2;
		}
		if (propertyToCoerce == "Rate" && RateMode == DatalogRateMode.SecondsBetweenSamples)
		{
			num = 1.0 / num;
		}
		return num;
	}

	public DataLogExperimentDataService()
	{
		RequiresAncestorChanged = true;
		_duration = 10.0;
		_rate = 10.0;
	}

	public void OnImportsSatisfied()
	{
		ImportExperimentMode = false;
		DataSetDictionary = new TypeFilteredCollection<DatalogDataSet, Element>(Children);
		OscilloscopeDatasets = new ObservableCollection<Tuple<string, DatalogDataSet>>();
		Axes = new TypeFilteredCollection<DatalogVerticalAxisModel, Element>(Children);
		GraphChildDictionary = new TypeFilteredCollection<DatalogGraphChild, Element>(Children);
		_xAxisRange = new Tuple<double, double>(0.0, 10.0);
		XAxisUnits = DatalogDurationUnit.Seconds;
		IsOscilloscopeMode = false;
		DurationUnits = DatalogDurationUnit.Seconds;
		RateMode = DatalogRateMode.SamplesPerSecond;
		ShowEnabledZones = true;
		IsCalculatedDatasetFormulaValid = false;
		CalculatedDatasetName = Datalogging.CalculatedDatasetBaseName;
		_datasetCalculationParser = new Parser();
		_datasetCalculationParser.FunctionDefinitions.Add("Abs", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Ceil", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Cos", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Floor", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Ln", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Log", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Round", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Sin", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Sqrt", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Tan", 1);
		_datasetCalculationParser.FunctionDefinitions.Add("Avg", -1);
		_datasetCalculationParser.FunctionDefinitions.Add("Min", -1);
		_datasetCalculationParser.FunctionDefinitions.Add("Max", -1);
		_datasetCalculationParser.FunctionDefinitions.Add("Atan2", 2);
		_datasetCalculationParser.FunctionDefinitions.Add("Slope", 1);
		ConfigurationManager = new DatalogExperimentConfigurationManager(this, RootCategory, PortClaimerModel);
		PropertyChangedEventManager.AddListener(ConfigurationManager, this, string.Empty);
		Children.Add(ConfigurationManager);
		ConfigurationManager.Children.CollectionChanged += ConfigurationManager_CollectionChanged;
		PropertyChangedEventManager.AddListener(PortClaimerModel, this, string.Empty);
		PropertyChangedEventManager.AddListener(TheDeviceModel, this, string.Empty);
		ExperimentRunning = TheDeviceModel.LockUI;
		ConnectedDeviceRuntimeType = TheDeviceModel.RuntimeType;
	}

	protected override void OnEveryAncestorChanged(Element newAncestor, Element oldAncestor, ParentChangeReason reason)
	{
		base.OnEveryAncestorChanged(newAncestor, oldAncestor, reason);
		if (File == null)
		{
			return;
		}
		if (File.Parent != null && !ConfigurationManager.IsConfigured && DataSetDictionary.Count == 0)
		{
			using IActiveTransaction transaction = ((TransactionManager != null && TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? TransactionManager.BeginTransaction("AutoID update experiment port configuration", TransactionPurpose.User) : null);
			foreach (PortClaim portClaim in PortClaimerModel.PortClaims)
			{
				UpdateConfigurationFromPortClaimer(portClaim.Port);
			}
			UpdateAxes();
			transaction.CheckNullCommit();
		}
		if (File.Parent == null && oldAncestor is RootScope && TheDeviceModel.CurrentlyHasGivenDataLogDelegate(DataLogSessionUpdate))
		{
			TheDeviceModel.StopDataLogSession();
			UnregisterDatalogDelegates();
		}
	}

	private void ConfigurationManager_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (IsOscilloscopeMode)
		{
			StartOscilloscopeMode();
		}
		RefreshIsExperimentConfigured();
		OnPropertyChanged("ConfigInfoList");
	}

	public void AddDatalogGraphChild(DatalogGraphChildType graphChildType, DatalogGraphChild graphChild = null)
	{
		if (!((double)GraphChildDictionary.Count < 10.0))
		{
			return;
		}
		if (graphChild == null)
		{
			switch (graphChildType)
			{
			case DatalogGraphChildType.Annotation:
				graphChild = new DatalogAnnotation();
				break;
			case DatalogGraphChildType.MultiPlotCursor:
				graphChild = new DatalogMultiPlotCursor();
				break;
			case DatalogGraphChildType.RangeCursor:
				graphChild = new DatalogRangeCursor();
				break;
			}
		}
		if (graphChildType != DatalogGraphChildType.None)
		{
			GraphChildDictionary.Add(graphChild);
		}
	}

	private DatalogDataSet CreateCurveFitDataSet(DatalogDataSet dataset, string graphChildID)
	{
		string text = DatalogDataSet.CreateCurveFitID(dataset.ID, graphChildID);
		DatalogDataSet datasetByID = GetDatasetByID(text);
		if (datasetByID != null)
		{
			return datasetByID;
		}
		DatalogDataSet datalogDataSet = new DatalogDataSet(dataset, copyDataPoints: false);
		datalogDataSet.Source = DataSetSource.CurveFit;
		datalogDataSet.CurveFit = DatalogCurveFit.None;
		datalogDataSet.ID = text;
		datalogDataSet.Name = text;
		datalogDataSet.PlotPointShape = DatalogPointShape.NoStyle;
		DataSetDictionary.Add(datalogDataSet);
		return datalogDataSet;
	}

	private DatalogDataSet CreateAcquiredDataSet(DatalogExpPortConfigInfo configInfo, DateTime startTime, double duration, double rate, ParsedDatalogFileDataset parsedDataPoints)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet datalogDataSet = new DatalogDataSet();
		datalogDataSet.Source = DataSetSource.Acquired;
		datalogDataSet.Sensor = configInfo.SelectedHardware.Name;
		datalogDataSet.HardwareIconPath = configInfo.SelectedMode.BlockDefinition.PolyGroup.GetDiagramIconPath();
		datalogDataSet.SensorMode = (byte)configInfo.SelectedMode.BlockDefinition.HardwareModeInfo.ID;
		datalogDataSet.Port = PortClaimerModel.GetPorts(configInfo.SelectedPort);
		datalogDataSet.BaseColor = configInfo.SelectedPlotColor;
		datalogDataSet.StartTime = string.Format(CultureInfo.InvariantCulture, "{0:h:mm:ss tt M/d/yyyy}", new object[1] { startTime });
		datalogDataSet.Duration = duration;
		datalogDataSet.Rate = rate;
		datalogDataSet.Unit = configInfo.SelectedMode.BlockDefinition.HardwareModeInfo.Unit;
		datalogDataSet.Units = configInfo.SelectedMode.BlockDefinition.PolyGroup.Hardware.Units;
		datalogDataSet.SelectedUnit = configInfo.SelectedMode.BlockDefinition.HardwareModeInfo.Unit;
		datalogDataSet.PlotVisibility = true;
		datalogDataSet.ToolTipDisplayName = configInfo.SelectedMode.BlockDefinition.PolyGroup.DisplayName;
		DatalogDataSet datalogDataSet2 = datalogDataSet;
		if (parsedDataPoints != null)
		{
			List<Point> list = new List<Point>(parsedDataPoints.Size);
			for (int i = 0; i < parsedDataPoints.Size; i++)
			{
				list.Add(new Point(parsedDataPoints.XValues[i], parsedDataPoints.YValues[i]));
			}
			datalogDataSet2.ReplaceAllPoints(list);
			if (parsedDataPoints.Size == 1)
			{
				datalogDataSet2.PlotPointShape = DatalogPointShape.FilledCircle;
			}
		}
		string originalDatasetName = ((!configInfo.SelectedMode.BlockDefinition.ShortDisplayName.Contains("MISSING")) ? string.Format(CultureInfo.InvariantCulture, "{0}_{1}_p{2}", new object[3]
		{
			configInfo.SelectedMode.BlockDefinition.PolyGroup.DisplayNamePrefix,
			configInfo.SelectedMode.BlockDefinition.ShortDisplayName,
			PortClaimerModel.GetPorts(configInfo.SelectedPort)
		}) : string.Format(CultureInfo.InvariantCulture, "{0}_p{1}", new object[2]
		{
			configInfo.SelectedMode.BlockDefinition.PolyGroup.DisplayNamePrefix,
			PortClaimerModel.GetPorts(configInfo.SelectedPort)
		}));
		datalogDataSet2.Name = SanitizeDatasetName(originalDatasetName, addInitialIndex: true);
		datalogDataSet2.VerticalAxisID = configInfo.ID;
		DataSetDictionary.Add(datalogDataSet2);
		RefreshIsExperimentConfigured();
		return datalogDataSet2;
	}

	private DatalogDataSet CreateOscilloscopeDataSet(int index, DatalogExpPortConfigInfo configInfo)
	{
		DatalogDataSet datalogDataSet = new DatalogDataSet();
		datalogDataSet.Sensor = configInfo.SelectedHardware.Name;
		datalogDataSet.HardwareIconPath = configInfo.SelectedMode.BlockDefinition.PolyGroup.GetDiagramIconPath();
		datalogDataSet.SensorMode = (byte)configInfo.SelectedMode.BlockDefinition.HardwareModeInfo.ID;
		datalogDataSet.Port = PortClaimerModel.GetPorts(configInfo.SelectedPort);
		datalogDataSet.BaseColor = configInfo.SelectedPlotColor;
		datalogDataSet.StartTime = string.Format(CultureInfo.InvariantCulture, "{0:h:mm:ss tt M/d/yyyy}", new object[1] { DateTime.Now });
		datalogDataSet.Unit = configInfo.SelectedMode.BlockDefinition.HardwareModeInfo.Unit;
		datalogDataSet.Units = configInfo.SelectedMode.BlockDefinition.PolyGroup.Hardware.Units;
		datalogDataSet.SelectedUnit = configInfo.SelectedMode.BlockDefinition.HardwareModeInfo.Unit;
		datalogDataSet.PlotVisibility = true;
		datalogDataSet.OscilloscopeIndex = index;
		DatalogDataSet datalogDataSet2 = datalogDataSet;
		datalogDataSet2.VerticalAxisID = configInfo.ID;
		datalogDataSet2.Source = DataSetSource.Oscilloscope;
		OscilloscopeDatasets.Add(new Tuple<string, DatalogDataSet>(datalogDataSet2.ID, datalogDataSet2));
		return datalogDataSet2;
	}

	public void AddDataSet(DatalogDataSet dataSet)
	{
		DataSetDictionary.Add(dataSet);
	}

	public void UpdateIsDatasetCalculationFormulaValid(string calculatedDatasetName, string formula)
	{
		if (!string.IsNullOrEmpty(calculatedDatasetName) && !string.IsNullOrEmpty(formula))
		{
			AstNode node = _datasetCalculationParser.BuildAst(formula);
			List<double> datasetRates = new List<double>();
			bool flag = _datasetCalculationParser.ErrorPosition == -1;
			bool flag2 = CheckForValidDatasetNames(node, datasetRates);
			bool flag3 = CheckIfFormulaContainsDatasets(node);
			bool flag4 = CheckIfNodeIsSingleDataset(node);
			bool flag5 = true;
			if (datasetRates.Count > 0)
			{
				flag5 = !datasetRates.Any((double x) => x != datasetRates[0]);
			}
			IsCalculatedDatasetFormulaValid = flag && flag2 && flag3 && !flag4 && flag5;
		}
		else
		{
			IsCalculatedDatasetFormulaValid = false;
		}
	}

	private bool CheckForValidDatasetNames(AstNode node, List<double> rates)
	{
		if (node != null)
		{
			if (node.Children.Count == 0)
			{
				if (node.Op.TokenType == TokenType.Name)
				{
					DatalogDataSet datasetByName = GetDatasetByName(node.Op.Value);
					if (datasetByName != null)
					{
						rates.Add(datasetByName.Rate);
					}
					return datasetByName != null;
				}
				if (node.Op.TokenType == TokenType.Number)
				{
					return true;
				}
				if (node.Op.TokenType == TokenType.Op)
				{
					return false;
				}
			}
			else if (node.Op.TokenType == TokenType.Op || node.Op.TokenType == TokenType.Name)
			{
				bool flag = true;
				for (int i = 0; i < node.Children.Count; i++)
				{
					flag = flag && CheckForValidDatasetNames(node.Children[i], rates);
				}
				return flag;
			}
		}
		return false;
	}

	private bool CheckIfFormulaContainsDatasets(AstNode node)
	{
		if (node != null)
		{
			if (node.Children.Count == 0)
			{
				if (node.Op.TokenType == TokenType.Name)
				{
					return GetDatasetByName(node.Op.Value) != null;
				}
				if (node.Op.TokenType == TokenType.Number)
				{
					return false;
				}
				if (node.Op.TokenType == TokenType.Op)
				{
					return false;
				}
			}
			else if (node.Op.TokenType == TokenType.Op || node.Op.TokenType == TokenType.Name)
			{
				bool flag = false;
				for (int i = 0; i < node.Children.Count; i++)
				{
					flag = flag || CheckIfFormulaContainsDatasets(node.Children[i]);
				}
				return flag;
			}
		}
		return false;
	}

	private bool CheckIfNodeIsSingleDataset(AstNode node)
	{
		if (node != null && node.Children.Count == 0 && node.Op.TokenType == TokenType.Name)
		{
			return true;
		}
		return false;
	}

	public DatalogDataSet CreateCalculatedDataSet(string formula, string unit)
	{
		AstNode node = _datasetCalculationParser.BuildAst(formula);
		if (_datasetCalculationParser.ErrorPosition == -1)
		{
			DatalogDataSet datalogDataSet = Evaluate(node);
			if (datalogDataSet != null && datalogDataSet.Source == DataSetSource.Calculated)
			{
				datalogDataSet.Name = SanitizeDatasetName(CalculatedDatasetName, addInitialIndex: false);
				if (unit.Length <= 3)
				{
					datalogDataSet.Unit = unit;
				}
				else
				{
					datalogDataSet.Unit = unit.Substring(0, 3);
				}
				datalogDataSet.Units = new List<string>();
				datalogDataSet.Formula = formula;
				datalogDataSet.VerticalAxisID = CreateCalculatedVerticalAxis(datalogDataSet, GetParentDatasetsfromParsedFormula(node));
				datalogDataSet.BaseColor = "#FF000000";
				datalogDataSet.PlotPointShape = DatalogPointShape.NoStyle;
				DataSetDictionary.Add(datalogDataSet);
				UpdatePlots();
				return datalogDataSet;
			}
		}
		return null;
	}

	private List<DatalogDataSet> GetParentDatasetsfromParsedFormula(AstNode node)
	{
		if (node != null)
		{
			if (node.Children.Count == 0)
			{
				if (node.Op.TokenType == TokenType.Name)
				{
					DatalogDataSet datasetByName = GetDatasetByName(node.Op.Value);
					List<DatalogDataSet> list = new List<DatalogDataSet>();
					if (datasetByName != null)
					{
						list.Add(datasetByName);
						return list;
					}
					return null;
				}
			}
			else if (node.Op.TokenType == TokenType.Op || node.Op.TokenType == TokenType.Name)
			{
				List<DatalogDataSet> list2 = new List<DatalogDataSet>();
				for (int i = 0; i < node.Children.Count; i++)
				{
					List<DatalogDataSet> parentDatasetsfromParsedFormula = GetParentDatasetsfromParsedFormula(node.Children[i]);
					if (parentDatasetsfromParsedFormula == null)
					{
						continue;
					}
					foreach (DatalogDataSet item in parentDatasetsfromParsedFormula)
					{
						if (item != null)
						{
							list2.Add(item);
						}
					}
				}
				if (list2.Count > 0)
				{
					return list2;
				}
				return null;
			}
		}
		return null;
	}

	public DatalogDataSet Evaluate(AstNode node)
	{
		if (node.Op.TokenType == TokenType.Name && node.Children.Count == 0)
		{
			return GetDatasetByName(node.Op.Value);
		}
		if (node.Op.TokenType == TokenType.Number)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = double.Parse(node.Op.Value);
			return datalogDataSet;
		}
		if (node.Op.TokenType == TokenType.Op && node.Children.Count == 1)
		{
			DatalogDataSet datalogDataSet2 = Evaluate(node.Children[0]);
			if (datalogDataSet2 != null)
			{
				switch (node.Op.Value)
				{
				case "Abs":
					return DatalogCalculator.AbsDataset(datalogDataSet2);
				case "Ceil":
					return DatalogCalculator.CeilingDataset(datalogDataSet2);
				case "Cos":
					return DatalogCalculator.CosineDataset(datalogDataSet2);
				case "Floor":
					return DatalogCalculator.FloorDataset(datalogDataSet2);
				case "Ln":
					return DatalogCalculator.LogDataset(datalogDataSet2, Math.E);
				case "Log":
					return DatalogCalculator.LogDataset(datalogDataSet2, 10.0);
				case "Round":
					return DatalogCalculator.RoundDataset(datalogDataSet2);
				case "Sin":
					return DatalogCalculator.SineDataset(datalogDataSet2);
				case "Sqrt":
					return DatalogCalculator.SqrtDataset(datalogDataSet2);
				case "Tan":
					return DatalogCalculator.TangentDataset(datalogDataSet2);
				case "Slope":
					return DatalogCalculator.DerivativeDataset(datalogDataSet2);
				}
			}
		}
		else if (node.Op.TokenType == TokenType.Op || node.Op.TokenType == TokenType.Name)
		{
			DatalogDataSet[] array = new DatalogDataSet[node.Children.Count];
			bool flag = false;
			for (int i = 0; i < node.Children.Count; i++)
			{
				array[i] = Evaluate(node.Children[i]);
				if (array[i] == null)
				{
					flag = true;
					break;
				}
			}
			if (!flag && node.Children.Count >= 2)
			{
				switch (node.Op.Value)
				{
				case "+":
					return DatalogCalculator.AddDatasets(array[0], array[1]);
				case "-":
					return DatalogCalculator.SubtractDatasets(array[0], array[1]);
				case "*":
					return DatalogCalculator.MultiplyDatasets(array[0], array[1]);
				case "/":
					return DatalogCalculator.DivideDatasets(array[0], array[1]);
				case "^":
					return DatalogCalculator.PowerDatasets(array[0], array[1]);
				case "Atan2":
					return DatalogCalculator.Atan2Datasets(array[0], array[1]);
				case "Avg":
					return DatalogCalculator.AverageDatasets(array);
				case "Min":
					return DatalogCalculator.MinDatasets(array);
				case "Max":
					return DatalogCalculator.MaxDatasets(array);
				}
			}
		}
		return null;
	}

	private DatalogDataSet GetDatasetByName(string name)
	{
		foreach (DatalogDataSet item in DataSetDictionary)
		{
			if (item.Name == name)
			{
				return item;
			}
		}
		return null;
	}

	public DatalogDataSet CreateFormulaPredictionDataSet(string name, DatalogVerticalAxisModel axisModel, FormulaPredictionType formulaType, string formulaArgs, bool isEditPredictionMode)
	{
		DatalogDataSet datalogDataSet = DataSetDictionary.Where((DatalogDataSet x) => x.Name == name).SingleOrDefault();
		double period = RateMode switch
		{
			DatalogRateMode.SecondsBetweenSamples => Rate, 
			_ => 1.0 / Rate, 
		};
		if (datalogDataSet == null)
		{
			if (!string.IsNullOrEmpty(name))
			{
				DatalogDataSet datalogDataSet2 = DatalogCalculator.CalculateFromFormula(SanitizeDatasetName(name, addInitialIndex: false), axisModel, formulaType, formulaArgs, Duration, period);
				if (datalogDataSet2 != null)
				{
					datalogDataSet2.IsColorManuallyConfigured = true;
					DataSetDictionary.Add(datalogDataSet2);
					UpdatePlots();
					return datalogDataSet2;
				}
			}
			return null;
		}
		datalogDataSet.Formula = formulaType.ToString() + ":" + formulaArgs;
		datalogDataSet.ReplaceAllPoints(DatalogCalculator.CalculateFormulaPredictionPoints(axisModel, formulaType, formulaArgs, Duration, period));
		return datalogDataSet;
	}

	public double[] CalculateCurveFitDataSet(string graphChildID, DatalogCurveFit curveFitType, string dataSetName, double rangeMinXValue, double rangeMaxXValue)
	{
		DatalogDataSet datasetByName = GetDatasetByName(dataSetName);
		if (datasetByName != null)
		{
			DatalogDataSet datalogDataSet = GetDatasetByID(DatalogDataSet.CreateCurveFitID(datasetByName.ID, graphChildID));
			if (datalogDataSet == null || curveFitType != DatalogCurveFit.None)
			{
				if (datalogDataSet == null)
				{
					datalogDataSet = CreateCurveFitDataSet(datasetByName, graphChildID);
				}
				datalogDataSet.CurveFit = curveFitType;
				Tuple<double[], List<Point>> tuple = DatalogCalculator.CalculateCurveFit(curveFitType, rangeMinXValue, rangeMaxXValue, datasetByName);
				datalogDataSet.ReplaceAllPoints(tuple.Item2);
				return tuple.Item1;
			}
			RemoveDataSet(datalogDataSet.ID, isReplacement: false);
		}
		return null;
	}

	private void ClearCurveFitDataSets(string graphChildID)
	{
		List<string> list = new List<string>();
		foreach (DatalogDataSet item in DataSetDictionary)
		{
			if (item.ID.Contains(graphChildID))
			{
				list.Add(item.ID);
			}
		}
		foreach (string item2 in list)
		{
			RemoveDataSet(item2, isReplacement: false);
		}
	}

	public DatalogDataSet CreatePencilPredictionDataSet(PencilPredictionInfo predictionInfo, List<Point> dataPoints, int index)
	{
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(predictionInfo.DatasetName))
		{
			DatalogDataSet datalogDataSet = DataSetDictionary.Where((DatalogDataSet x) => x.Name == predictionInfo.DatasetName).SingleOrDefault();
			if (datalogDataSet == null)
			{
				PortId portId = PortId.InputFlag;
				DatalogVerticalAxisModel axis = GetAxis(predictionInfo.VerticalAxisID);
				DatalogDataSet datalogDataSet2 = new DatalogDataSet();
				datalogDataSet2.Name = SanitizeDatasetName(predictionInfo.DatasetName, addInitialIndex: false);
				datalogDataSet2.Sensor = predictionInfo.SensorName;
				datalogDataSet2.ToolTipDisplayName = predictionInfo.ToolTipDisplayName;
				datalogDataSet2.Port = portId.ToString();
				datalogDataSet2.BaseColor = predictionInfo.Color;
				datalogDataSet2.StartTime = string.Format(CultureInfo.InvariantCulture, "{0:h:mm:ss tt M/d/yyyy}", new object[1] { DateTime.Now });
				datalogDataSet2.Duration = Duration;
				datalogDataSet2.Rate = Rate;
				datalogDataSet2.IsColorManuallyConfigured = true;
				datalogDataSet2.PlotVisibility = true;
				datalogDataSet2.VerticalAxisID = predictionInfo.VerticalAxisID;
				datalogDataSet2.Source = DataSetSource.PencilPrediction;
				DatalogDataSet datalogDataSet3 = datalogDataSet2;
				if (axis.BlockDefinition != null)
				{
					datalogDataSet3.Units = axis.BlockDefinition.PolyGroup.Hardware.Units;
					string selectedUnit = (datalogDataSet3.Unit = axis.BlockDefinition.HardwareModeInfo.Unit);
					datalogDataSet3.SelectedUnit = selectedUnit;
				}
				else
				{
					datalogDataSet3.Units = axis.Units;
					datalogDataSet3.SelectedUnit = axis.Unit;
				}
				datalogDataSet3.PencilPredictionIndex = index;
				List<Point> list = new List<Point>();
				foreach (Point dataPoint in dataPoints)
				{
					Point current = dataPoint;
					Point item = default;
					item.X = current.X;
					item.Y = current.Y;
					list.Add(item);
				}
				datalogDataSet3.ReplaceAllPoints(list);
				DataSetDictionary.Add(datalogDataSet3);
				UpdatePlots();
				return datalogDataSet3;
			}
			datalogDataSet.ReplaceAllPoints(dataPoints);
		}
		return null;
	}

	public void ModifyPencilPredictionDataset(DatalogDataSet dataset, double timeIndex, double newValue)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		int dataPointIndexFromXValue = dataset.GetDataPointIndexFromXValue(timeIndex);
		if (dataPointIndexFromXValue != -1)
		{
			dataset.ReplaceSinglePoint(dataPointIndexFromXValue, new Point(timeIndex, newValue));
		}
	}

	public void RemoveDataSet(string datasetID, bool isReplacement)
	{
		DatalogDataSet theDataset = GetDatasetByID(datasetID);
		if (!DataSetDictionary.Contains(theDataset))
		{
			return;
		}
		string verticalAxisID = theDataset.VerticalAxisID;
		List<DatalogDataSet> list = DataSetDictionary.SelectMany((DatalogDataSet x) => DataSetDictionary.Where((DatalogDataSet y) => y.ID.Contains(theDataset.ID))).Distinct().ToList();
		foreach (DatalogDataSet item in list)
		{
			item.IsSelected = false;
			DataSetDictionary.Remove(item);
		}
		if (!isReplacement)
		{
			DatalogVerticalAxisModel axis = GetAxis(verticalAxisID);
			if (axis != null && !IsVerticalAxisUsed(axis))
			{
				Axes.Remove(axis);
			}
		}
		UpdatePencilPredictionIDsOnDatasetRemoval(theDataset);
		if (!string.IsNullOrEmpty(CalculatedDatasetFormula))
		{
			UpdateIsDatasetCalculationFormulaValid("NotUsed", CalculatedDatasetFormula);
		}
		RefreshIsExperimentConfigured();
	}

	public void UpdatePencilPredictionIDsOnDatasetRemoval(DatalogDataSet removedDataset)
	{
		if (removedDataset.Source != DataSetSource.PencilPrediction)
		{
			return;
		}
		foreach (DatalogDataSet item in DataSetDictionary)
		{
			if (item.Source == DataSetSource.PencilPrediction && item.PencilPredictionIndex > removedDataset.PencilPredictionIndex)
			{
				item.PencilPredictionIndex--;
			}
		}
	}

	private DatalogVerticalAxisModel GetAxis(string axisID)
	{
		return Axes.Where((DatalogVerticalAxisModel t) => t.ID == axisID).FirstOrDefault();
	}

	private DatalogGraphChild GetGraphChild(string id)
	{
		return GraphChildDictionary.Where((DatalogGraphChild t) => t.ID == id).SingleOrDefault();
	}

	public DatalogDataSet GetDatasetByID(string datasetID)
	{
		DatalogDataSet datalogDataSet = null;
		datalogDataSet = DataSetDictionary.Where((DatalogDataSet t) => t.ID == datasetID).SingleOrDefault();
		if (datalogDataSet == null)
		{
			Tuple<string, DatalogDataSet> tuple = OscilloscopeDatasets.Where((Tuple<string, DatalogDataSet> t) => t.Item1 == datasetID).SingleOrDefault();
			if (tuple != null)
			{
				datalogDataSet = tuple.Item2;
			}
		}
		return datalogDataSet;
	}

	private static PortId ConvertStringToPortID(string portString)
	{
		return portString switch
		{
			"1" => PortId.InputFlag, 
			"2" => PortId.InputTwo, 
			"3" => PortId.InputThree, 
			"4" => PortId.InputFour, 
			"A" => PortId.OutputA, 
			"B" => PortId.OutputB, 
			"C" => PortId.OutputC, 
			"D" => PortId.OutputD, 
			_ => PortId.None, 
		};
	}

	private string ConvertPortIDToString(PortId portID)
	{
		return portID switch
		{
			PortId.InputFlag => "1", 
			PortId.InputTwo => "2", 
			PortId.InputThree => "3", 
			PortId.InputFour => "4", 
			PortId.OutputA => "A", 
			PortId.OutputB => "B", 
			PortId.OutputC => "C", 
			PortId.OutputD => "D", 
			_ => string.Empty, 
		};
	}

	private void DataLogSessionUpdate(IList<DataLogDataPoint> dataPoints)
	{
		if (dataPoints == null)
		{
			AppendBufferedPoints();
			EndDatalogSessionAsyncTransaction(cancel: false);
			return;
		}
		BufferPoints(dataPoints);
		_delta = (DateTime.Now - _sessionUpdateStartTime).TotalMilliseconds;
		if (_delta > _sessionTimeout)
		{
			AppendBufferedPoints();
		}
	}

	private void AppendBufferedPoints()
	{
		List<Tuple<string, List<double>, List<double>>> list = ((!IsOscilloscopeMode) ? _bufferedDatalogPoints : _bufferedOscilloscopePoints);
		foreach (Tuple<string, List<double>, List<double>> item in list)
		{
			DatalogDataSet datasetByID = GetDatasetByID(item.Item1);
			if (datasetByID != null)
			{
				NotifyModelCollectionChangedEvent(datasetByID, new DatalogModelCollectionChangedEventArgs(DatalogModelCollectionChangedAction.AddDataPoints, item.Item1)
				{
					DataPointIndices = item.Item2,
					DataPointValues = item.Item3
				});
			}
		}
		list.Clear();
		_sessionUpdateStartTime = DateTime.Now;
	}

	private void BufferPoints(IList<DataLogDataPoint> dataPoints)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		List<Tuple<string, List<double>, List<double>>> list = ((!IsOscilloscopeMode) ? _bufferedDatalogPoints : _bufferedOscilloscopePoints);
		foreach (DataLogDataPoint dataPoint in dataPoints)
		{
			DatalogDataSet dataset = GetDatasetByID(dataPoint.DataSetId);
			if (dataset != null)
			{
				Tuple<string, List<double>, List<double>> tuple = list.Where((Tuple<string, List<double>, List<double>> x) => x.Item1 == dataset.ID).SingleOrDefault();
				if (tuple == null)
				{
					tuple = new Tuple<string, List<double>, List<double>>(dataset.ID, new List<double>(), new List<double>());
					list.Add(tuple);
				}
				Point val = default;
				val.X = dataPoint.X;
				val.Y = dataPoint.Y;
				Point point = val;
				dataset.AddDataPoint(point);
				tuple.Item2.Add(point.X);
				tuple.Item3.Add(point.Y);
			}
		}
	}

	private string CreateVerticalAxis(DatalogExpPortConfigInfo configInfo)
	{
		if (DoesVerticalAxisExist(configInfo))
		{
			DatalogVerticalAxisModel axis = GetAxis(configInfo.ID);
			axis.Color = configInfo.SelectedPlotColor;
			return axis.ID;
		}
		DatalogVerticalAxisModel datalogVerticalAxisModel = Host.CreateInstance<DatalogVerticalAxisModel>();
		datalogVerticalAxisModel.Initialize(configInfo);
		Axes.Add(datalogVerticalAxisModel);
		datalogVerticalAxisModel.CreateGraphPrograms();
		return datalogVerticalAxisModel.ID;
	}

	private string CreateCalculatedVerticalAxis(DatalogDataSet calculatedDataset, List<DatalogDataSet> datasets)
	{
		string name = calculatedDataset.Name;
		DatalogVerticalAxisModel datalogVerticalAxisModel = Host.CreateInstance<DatalogVerticalAxisModel>();
		datalogVerticalAxisModel.ID = name;
		datalogVerticalAxisModel.Unit = calculatedDataset.Unit;
		datalogVerticalAxisModel.IsCalculatedAxis = true;
		bool flag = true;
		DatalogVerticalAxisModel axis = GetAxis(datasets[0].VerticalAxisID);
		if (datasets != null && datasets.Count > 1)
		{
			double item = axis.Range.Item1;
			double item2 = axis.Range.Item2;
			foreach (DatalogDataSet dataset in datasets)
			{
				DatalogVerticalAxisModel axis2 = GetAxis(dataset.VerticalAxisID);
				if (item != axis2.Range.Item1 || item2 != axis2.Range.Item2)
				{
					flag = false;
					break;
				}
			}
		}
		double num = calculatedDataset.GetMinValue();
		double maxValue = calculatedDataset.GetMaxValue();
		bool flag2 = true;
		if (num < axis.FitToScaleMin || maxValue > axis.FitToScaleMax)
		{
			flag2 = false;
		}
		if (flag && flag2)
		{
			datalogVerticalAxisModel.Range = axis.Range;
			datalogVerticalAxisModel.FitToScaleMin = axis.FitToScaleMin;
			datalogVerticalAxisModel.FitToScaleMax = axis.FitToScaleMax;
		}
		else
		{
			bool flag3 = false;
			if (double.IsNaN(num) && double.IsNaN(maxValue))
			{
				num = 0.0;
				maxValue = 100.0;
			}
			else
			{
				double num2 = 1.0;
				try
				{
					num2 = maxValue - num;
				}
				catch (OverflowException)
				{
					flag3 = true;
				}
				if (flag3)
				{
					maxValue = double.MaxValue;
				}
				else
				{
					num -= num2;
					maxValue += num2;
				}
				double num3 = 100000000000000.0;
				if (Math.Abs(num) > num3 || Math.Abs(maxValue) > num3)
				{
					num = double.MinValue;
					maxValue = double.MaxValue;
				}
				else if (num >= maxValue || double.IsNaN(num) || double.IsNaN(maxValue))
				{
					num = 0.0;
					maxValue = 100.0;
				}
			}
			datalogVerticalAxisModel.FitToScaleMin = num;
			datalogVerticalAxisModel.FitToScaleMax = maxValue;
			datalogVerticalAxisModel.Range = new Tuple<double, double>(num, maxValue);
		}
		datalogVerticalAxisModel.Orientation = (Orientation)0;
		datalogVerticalAxisModel.Label = name;
		datalogVerticalAxisModel.Name = calculatedDataset.Name;
		datalogVerticalAxisModel.Color = "#FF000000";
		if (!IsOscilloscopeMode)
		{
			Axes.Add(datalogVerticalAxisModel);
		}
		return name;
	}

	private string CreateVerticalAxisCopy(DatalogVerticalAxisModel originalAxis)
	{
		if (originalAxis != null)
		{
			string[] array = originalAxis.ID.Split(new char[1] { '_' });
			string[] array2 = originalAxis.Label.Split(new char[1] { '_' });
			string text = CreateUniqueAxisNumber(array[0]);
			DatalogVerticalAxisModel datalogVerticalAxisModel = Host.CreateInstance<DatalogVerticalAxisModel>();
			datalogVerticalAxisModel.ID = array[0] + "_" + text;
			datalogVerticalAxisModel.Range = originalAxis.Range;
			datalogVerticalAxisModel.FitToScaleMin = originalAxis.FitToScaleMin;
			datalogVerticalAxisModel.FitToScaleMax = originalAxis.FitToScaleMax;
			datalogVerticalAxisModel.Orientation = (Orientation)0;
			datalogVerticalAxisModel.Label = array2[0] + "_" + text;
			datalogVerticalAxisModel.Name = originalAxis.Name;
			datalogVerticalAxisModel.Color = originalAxis.Color;
			datalogVerticalAxisModel.HardwareIconPath = originalAxis.HardwareIconPath;
			datalogVerticalAxisModel.Port = originalAxis.Port;
			datalogVerticalAxisModel.Unit = originalAxis.Unit;
			datalogVerticalAxisModel.Units = originalAxis.Units;
			datalogVerticalAxisModel.Mode = originalAxis.Mode;
			datalogVerticalAxisModel.ToolTipDisplayName = datalogVerticalAxisModel.Label;
			datalogVerticalAxisModel.BlockDefinition = originalAxis.BlockDefinition;
			Axes.Add(datalogVerticalAxisModel);
			datalogVerticalAxisModel.CreateGraphPrograms();
			return datalogVerticalAxisModel.ID;
		}
		return null;
	}

	private string CreateGenericVerticalAxis()
	{
		DatalogVerticalAxisModel datalogVerticalAxisModel = Axes.Where((DatalogVerticalAxisModel x) => x.IsGenericAxis).SingleOrDefault();
		if (datalogVerticalAxisModel == null)
		{
			DatalogVerticalAxisModel datalogVerticalAxisModel2 = Host.CreateInstance<DatalogVerticalAxisModel>();
			datalogVerticalAxisModel2.ID = "GenericAxis";
			datalogVerticalAxisModel2.Port = "-";
			datalogVerticalAxisModel2.Unit = "---";
			datalogVerticalAxisModel2.Range = new Tuple<double, double>(0.0, 100.0);
			datalogVerticalAxisModel2.FitToScaleMin = 0.0;
			datalogVerticalAxisModel2.FitToScaleMax = 100.0;
			datalogVerticalAxisModel2.Orientation = (Orientation)0;
			datalogVerticalAxisModel2.Label = "GenericAxis";
			datalogVerticalAxisModel2.Name = "GenericAxis";
			datalogVerticalAxisModel2.Color = "#FF000000";
			datalogVerticalAxisModel2.IsGenericAxis = true;
			Axes.Add(datalogVerticalAxisModel2);
		}
		return "GenericAxis";
	}

	public bool IsAxisIDUnique(string axisID)
	{
		foreach (DatalogVerticalAxisModel axis in Axes)
		{
			if (axisID == axis.ID)
			{
				return false;
			}
		}
		return true;
	}

	public string CreateUniqueAxisNumber(string originalAxisID)
	{
		int num = 0;
		string axisID = originalAxisID + "_" + num.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
		while (!IsAxisIDUnique(axisID))
		{
			num++;
			axisID = originalAxisID + "_" + num.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
		}
		return num.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
	}

	public void AddVerticalAxis(DatalogVerticalAxisModel axis)
	{
		if (!Axes.Contains(axis))
		{
			Axes.Add(axis);
		}
	}

	public void EnsureScriptingCompanionExists()
	{
		if (string.IsNullOrEmpty(ScriptingCompanionName))
		{
			ScriptingCompanionName = X3VIDependencyCreator.CreateNewX3VI(this, "__ScriptingCompanion_", persistent: false);
		}
	}

	public VirtualInstrument GetGraphProgrammingVI(string name)
	{
		return (from t in Children.OfType<VIDependency>()
			where t.Name.ToString().Equals(name, StringComparison.Ordinal)
			select t).FirstOrDefault()?.VirtualInstrument;
	}

	private void RemoveVerticalAxis(string axisID)
	{
		DatalogVerticalAxisModel axis = GetAxis(axisID);
		if (Axes.Contains(axis))
		{
			axis.RemoveGraphPrograms();
			Axes.Remove(axis);
		}
	}

	private bool DoesVerticalAxisExist(DatalogExpPortConfigInfo configInfo)
	{
		DatalogVerticalAxisModel axis = GetAxis(configInfo.ID);
		return Axes.Contains(axis);
	}

	private bool IsVerticalAxisUsed(DatalogVerticalAxisModel axis)
	{
		if (ConfigurationManager.DoesConfigurationExist(axis.ID))
		{
			return true;
		}
		foreach (DatalogDataSet item in DataSetDictionary)
		{
			if (item.VerticalAxisID == axis.ID)
			{
				return true;
			}
		}
		return false;
	}

	private double FindLargestXAxisMaxValue()
	{
		double num = 0.0;
		foreach (DatalogDataSet item in DataSetDictionary)
		{
			if (item.Duration > num)
			{
				num = item.Duration;
			}
		}
		return num;
	}

	public void RemoveDatalogGraphChild(string graphChildID)
	{
		DatalogGraphChild graphChild = GetGraphChild(graphChildID);
		if (graphChild != null)
		{
			if ((object)graphChild.GetType() == typeof(DatalogRangeCursor))
			{
				ClearCurveFitDataSets(graphChildID);
			}
			GraphChildDictionary.Remove(graphChild);
		}
	}

	public void SetDataSetSelection(string dataSetID)
	{
		DatalogDataSet datalogDataSet = DataSetDictionary.Where((DatalogDataSet x) => x.ID == dataSetID).SingleOrDefault();
		if (datalogDataSet != null)
		{
			foreach (DatalogDataSet item in DataSetDictionary)
			{
				item.IsSelected = false;
				GetAxis(item.VerticalAxisID).IsSelected = false;
			}
			datalogDataSet.IsSelected = true;
			GetAxis(datalogDataSet.VerticalAxisID).IsSelected = true;
			return;
		}
		foreach (DatalogDataSet item2 in DataSetDictionary)
		{
			item2.IsSelected = false;
			GetAxis(item2.VerticalAxisID).IsSelected = false;
		}
	}

	public void SetAxisSelection(string axisID)
	{
		foreach (DatalogVerticalAxisModel axis in Axes)
		{
			if (axis.ID == axisID)
			{
				axis.IsSelected = true;
			}
			else
			{
				axis.IsSelected = false;
			}
		}
		OnPropertyChanged("PlotSets");
	}

	public string GetDatalogFileNameFromScriptingCompanionVI()
	{
		ConfigurableMethodCall configurableMethodCall = (ConfigurableMethodCall)ScriptingCompanion.BlockDiagram.Nodes.Where((Node t) => t is ConfigurableMethodCall { IsDatalog: not false }).Single();
		Terminal terminal = configurableMethodCall.Terminals.Where((Terminal t) => t.Name == "Name").SingleOrDefault();
		return ((ConfigurableMethodTerminal)terminal).ConfiguredValue;
	}

	public void RegisterDatalogDelegates()
	{
		TheDeviceModel.SetDataLogDelegate(DataLogSessionUpdate);
		TheDeviceModel.SetFailedDatalogSessionDelegate(FailedDatalogSessionCleanUp);
		TheDeviceModel.SetParseImportedDatalFileDelegate(ParseImportedDatalogFile);
	}

	public void UnregisterDatalogDelegates()
	{
		TheDeviceModel.SetDataLogDelegate(null);
		TheDeviceModel.SetFailedDatalogSessionDelegate(null);
		TheDeviceModel.SetParseImportedDatalFileDelegate(null);
	}

	public void StartDataLogSession(Action action)
	{
		TransactionManager.BeginAsyncTransaction("Start Datalog Session", this);
		TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.NestedTransactions);
		string datalogFileBaseName = GPScriptHelper.DatalogFileBaseName;
		StopDataLogSession();
		RegisterDatalogDelegates();
		_currentDatalogSessionDatasets.Clear();
		switch (RateMode)
		{
		case DatalogRateMode.SecondsBetweenSamples:
			_dataLogPeriod_s = Rate;
			break;
		default:
			_dataLogPeriod_s = 1.0 / Rate;
			break;
		}
		double rate = 1.0 / _dataLogPeriod_s;
		bool flag = _dataLogPeriod_s < 0.01;
		FadePlotColors();
		List<DataLogPortConfigInfo> list = new List<DataLogPortConfigInfo>();
		DateTime now = DateTime.Now;
		using (IActiveTransaction transaction = TransactionManager.BeginTransaction("Adding Datasets", TransactionPurpose.NonUser))
		{
			foreach (DatalogExpPortConfigInfo sortedUniqueConfiguredEntry in ConfigurationManager.SortedUniqueConfiguredEntries)
			{
				_ = sortedUniqueConfiguredEntry.SelectedHardware.Name;
				byte modeID = (byte)sortedUniqueConfiguredEntry.SelectedMode.BlockDefinition.HardwareModeInfo.ID;
				bool readSI = true;
				if (sortedUniqueConfiguredEntry.SelectedMode.BlockDefinition.HardwareModeInfo.Unit == "%")
				{
					readSI = false;
				}
				string dataSetId = string.Empty;
				if (!flag)
				{
					DatalogDataSet datalogDataSet = CreateAcquiredDataSet(sortedUniqueConfiguredEntry, now, Duration, rate, null);
					_currentDatalogSessionDatasets.Add(datalogDataSet.ID);
					dataSetId = datalogDataSet.ID;
				}
				byte sensorID = (byte)int.Parse(sortedUniqueConfiguredEntry.SelectedMode.BlockDefinition.PolyGroup.Hardware.EV3AutoID);
				if (ConnectedDeviceRuntimeType == "NXT" && sortedUniqueConfiguredEntry.SelectedMode.BlockDefinition.PolyGroup.Hardware.OtherAutoIDs.Count > 0)
				{
					sensorID = (byte)int.Parse(sortedUniqueConfiguredEntry.SelectedMode.BlockDefinition.PolyGroup.Hardware.OtherAutoIDs[0]);
				}
				list.Add(new DataLogPortConfigInfo
				{
					Port = sortedUniqueConfiguredEntry.SelectedPort,
					SensorID = sensorID,
					ModeID = modeID,
					DataSetId = dataSetId,
					ReadSI = readSI
				});
			}
			transaction.CheckNullCommit();
		}
		UpdatePlots();
		TheDeviceModel.StartDataLogSession(list, Duration, _dataLogPeriod_s, flag, datalogFileBaseName, action);
	}

	private void FailedDatalogSessionCleanUp()
	{
		EndDatalogSessionAsyncTransaction(cancel: true);
	}

	private void EndDatalogSessionAsyncTransaction(bool cancel)
	{
		if (TransactionManager.ActiveTransactionOwner == this)
		{
			TransactionManager.EndAsyncTransaction(this, cancel);
		}
	}

	public void StopDataLogSession()
	{
		if (!ExperimentRunning)
		{
			TheDeviceModel.StopDataLogSession();
			UnregisterDatalogDelegates();
		}
	}

	public void StartOscilloscopeMode()
	{
		if (ExperimentRunning)
		{
			return;
		}
		StopDataLogSession();
		StopOscilloscopeMode();
		IsOscilloscopeMode = true;
		RegisterDatalogDelegates();
		OscilloscopeDatasets.Clear();
		OnPropertyChanged("ClearOscilloscopeData");
		List<OscilloscopePortConfigInfo> list = new List<OscilloscopePortConfigInfo>();
		int num = 0;
		foreach (DatalogExpPortConfigInfo configuredEntry in ConfigurationManager.ConfiguredEntries)
		{
			if (configuredEntry.IsValid && configuredEntry.IsUnique && !configuredEntry.IsConflicting && num < 8)
			{
				DatalogDataSet datalogDataSet = CreateOscilloscopeDataSet(num, configuredEntry);
				bool readSI = true;
				if (configuredEntry.SelectedMode.BlockDefinition.HardwareModeInfo.Unit == "%")
				{
					readSI = false;
				}
				list.Add(new OscilloscopePortConfigInfo
				{
					Port = configuredEntry.SelectedPort,
					BlockDefinition = configuredEntry.SelectedMode.BlockDefinition,
					DataSetId = datalogDataSet.ID,
					ReadSI = readSI
				});
				num++;
			}
		}
		if (list.Count > 0)
		{
			OnPropertyChanged("OscilloscopeDatasets");
			TheDeviceModel.StartOscilloscopeMode(list);
		}
	}

	public void StopOscilloscopeMode()
	{
		if (IsOscilloscopeMode)
		{
			IsOscilloscopeMode = false;
			if (TheDeviceModel.CurrentlyHasGivenDataLogDelegate(DataLogSessionUpdate))
			{
				TheDeviceModel.StopOscilloscopeMode();
			}
		}
	}

	public void ToggleOscilloscopeMode()
	{
		if (IsOscilloscopeMode)
		{
			StopOscilloscopeMode();
		}
		else
		{
			StartOscilloscopeMode();
		}
	}

	private void FadePlotColors()
	{
		foreach (DatalogExpPortConfigInfo configuredEntry in ConfigurationManager.ConfiguredEntries)
		{
			if (configuredEntry.SelectedHardware == null || !DoesVerticalAxisExist(configuredEntry))
			{
				continue;
			}
			DatalogVerticalAxisModel axis = GetAxis(configuredEntry.ID);
			foreach (DatalogDataSet item in DataSetDictionary)
			{
				if (item.VerticalAxisID == axis.ID)
				{
					item.FadePlotColor();
				}
			}
		}
	}

	public void UpdatePlots()
	{
		OnPropertyChanged("DataSetDictionary");
	}

	public void RefreshModel()
	{
		OnPropertyChanged("DataSetDictionary");
		OnPropertyChanged("ShowEnabledZones");
		OnPropertyChanged("XAxisRange");
		OnPropertyChanged("Rate");
		OnPropertyChanged("RateMode");
	}

	public void UpdateAxes()
	{
		if (ImportExperimentMode)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (DatalogVerticalAxisModel axis in Axes)
		{
			if (axis.ID != "xAxis" && !IsVerticalAxisUsed(axis))
			{
				list.Add(axis.ID);
			}
		}
		foreach (string item in list)
		{
			RemoveVerticalAxis(item);
		}
		foreach (DatalogExpPortConfigInfo configuredEntry in ConfigurationManager.ConfiguredEntries)
		{
			if (configuredEntry.IsUnique)
			{
				CreateVerticalAxis(configuredEntry);
			}
		}
		RefreshIsExperimentConfigured();
	}

	private void UpdateConfigurationFromPortClaimer(string portIndex)
	{
		List<DatalogExpPortConfigInfo> list = new List<DatalogExpPortConfigInfo>();
		PortClaim portClaim = PortClaimerModel.GetPortClaim(portIndex);
		if (portClaim.PortStatus == PortClaimerPortStatus.NotConfigured || PortClaimerModel.GetDaisyChain(portClaim.Port) != "1")
		{
			return;
		}
		foreach (DatalogExpPortConfigInfo configuredEntry in ConfigurationManager.ConfiguredEntries)
		{
			if (configuredEntry.SelectedPort == portIndex)
			{
				list.Add(configuredEntry);
			}
		}
		if (portClaim.Block != null)
		{
			foreach (DatalogExpPortConfigInfo item in list)
			{
				if (item == null || item.SelectedHardware == null)
				{
					continue;
				}
				if (portClaim.Block.PolyGroupName == item.SelectedHardware.Name)
				{
					return;
				}
				if (item.SelectedHardware.PolyGroup == null)
				{
					continue;
				}
				foreach (string alternativePolyGroupName in item.SelectedHardware.PolyGroup.Hardware.AlternativePolyGroupNames)
				{
					if (portClaim.Block.PolyGroupName == alternativePolyGroupName)
					{
						return;
					}
				}
			}
			ModeSelectorCategory modeSelectorCategory = RootCategory.Categories.Where((ModeSelectorCategory t) => t.Name == portClaim.Block.PolyGroupName).FirstOrDefault();
			if (modeSelectorCategory == null)
			{
				foreach (ModeSelectorCategory category in RootCategory.Categories)
				{
					if (category.PolyGroup != null && category.PolyGroup.IsMatchingPolyGroup(portClaim.Block.PolyGroup))
					{
						modeSelectorCategory = RootCategory.Categories.Where((ModeSelectorCategory t) => t.Name == category.PolyGroup.Name).FirstOrDefault();
						break;
					}
				}
			}
			if (modeSelectorCategory != null)
			{
				ModeSelectorBlock modeSelectorBlock = modeSelectorCategory.AllBlocks.Where((ModeSelectorBlock t) => t.DisplayName == portClaim.Block.DisplayName).FirstOrDefault();
				if (modeSelectorBlock != null)
				{
					DatalogExpPortConfigInfo unconfiguredEntry = ConfigurationManager.UnconfiguredEntry;
					if (unconfiguredEntry != null)
					{
						ConfigurationManager.ModifyConfiguration(unconfiguredEntry, "SelectedHardware", modeSelectorCategory);
						ConfigurationManager.ModifyConfiguration(unconfiguredEntry, "SelectedMode", modeSelectorBlock);
						ConfigurationManager.ModifyConfiguration(unconfiguredEntry, "SelectedPort", portIndex);
					}
				}
			}
		}
		RefreshIsExperimentConfigured();
	}

	public bool IsDatasetNameValid(string datasetName)
	{
		if (IsDatasetNameUnique(datasetName))
		{
			return DoesDatasetNameContainOnlyAllowedCharacters(datasetName);
		}
		return false;
	}

	public bool IsDatasetNameUnique(string datasetName)
	{
		foreach (DatalogDataSet item in DataSetDictionary)
		{
			if (datasetName == item.Name)
			{
				return false;
			}
		}
		return true;
	}

	public bool DoesDatasetNameContainOnlyAllowedCharacters(string datasetName)
	{
		foreach (char c in datasetName)
		{
			if (!char.IsLetter(c) && !char.IsNumber(c) && c != '-' && c != '_')
			{
				return false;
			}
		}
		return true;
	}

	public string CreateUniqueDatasetName(string originalDatasetName, bool addInitialIndex)
	{
		originalDatasetName = originalDatasetName.Replace(" ", "_");
		int num = 1;
		string text = ((!addInitialIndex) ? originalDatasetName : (originalDatasetName + "_" + num.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')));
		while (!IsDatasetNameUnique(text))
		{
			text = originalDatasetName + "_" + num.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
			num++;
		}
		return text;
	}

	public string SanitizeDatasetName(string originalDatasetName, bool addInitialIndex)
	{
		return CreateUniqueDatasetName(originalDatasetName.Replace(' ', '_'), addInitialIndex);
	}

	public void ParseImportedDatalogFile(byte[] importedFile)
	{
		int num = 0;
		bool flag = false;
		_ = IsExperimentConfigured;
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Import datalog file", TransactionPurpose.User);
		using (MemoryStream stream = new MemoryStream(importedFile))
		{
			using DatalogFileReader datalogFileReader = new DatalogFileReader(stream, 1024);
			while (datalogFileReader.PeekChar() != -1 && !flag)
			{
				if (num < 15)
				{
					ParsedDatalogFileHeaderSection parsedDatalogFileHeader = ReadHeaderSection(datalogFileReader);
					ParsedDatalogFileDataSection parsedDatalogFileDataSection = ReadDataSection(datalogFileReader, parsedDatalogFileHeader);
					CreateImportedDatasets(parsedDatalogFileHeader, parsedDatalogFileDataSection);
					num++;
				}
				else
				{
					flag = true;
				}
			}
		}
		activeTransaction.Commit();
	}

	public static ParsedDatalogFileHeaderSection ReadHeaderSection(DatalogFileReader datalogFileReader)
	{
		string text = datalogFileReader.ReadHeaderLine();
		string[] array = text.Split(new char[1] { '\t' });
		int num = int.Parse(array[1]);
		int num2 = int.Parse(array[2]);
		int num3 = int.Parse(array[3]);
		double sampleIntervalMS = double.Parse(array[4]);
		double durationMS = double.Parse(array[5]);
		int num4 = (num3 - num2) / 1000000;
		DateTime timeStamp = new DateTime(1970, 1, 1).AddSeconds(num4 + num);
		string text2 = datalogFileReader.ReadHeaderLine();
		text2 = text2.Remove(0, "sData".Length);
		text2 = text2.Trim();
		string[] sensors = text2.Split(new char[1] { '\t' });
		return new ParsedDatalogFileHeaderSection(sampleIntervalMS, durationMS, sensors, timeStamp);
	}

	public static ParsedDatalogFileDataSection ReadDataSection(DatalogFileReader datalogFileReader, ParsedDatalogFileHeaderSection parsedDatalogFileHeader)
	{
		if (parsedDatalogFileHeader != null)
		{
			int numberOfColumns = parsedDatalogFileHeader.Sensors.Length + 1;
			bool flag = false;
			List<ParsedDatalogFileDataset> list = new List<ParsedDatalogFileDataset>();
			string[] sensors = parsedDatalogFileHeader.Sensors;
			for (int i = 0; i < sensors.Length; i++)
			{
				_ = sensors[i];
				list.Add(new ParsedDatalogFileDataset());
			}
			while (!flag)
			{
				double[] array = datalogFileReader.ReadDataSample(numberOfColumns);
				if (array == null)
				{
					flag = true;
				}
				if (!flag)
				{
					for (int j = 0; j < Enumerable.Count(list); j++)
					{
						list[j].AddPoint(array[0] / 1000.0, array[j + 1]);
					}
				}
			}
			return new ParsedDatalogFileDataSection(list);
		}
		return null;
	}

	private void CreateImportedDatasets(ParsedDatalogFileHeaderSection parsedDatalogFileHeader, ParsedDatalogFileDataSection parsedDatalogFileDataSection)
	{
		if (parsedDatalogFileHeader == null || parsedDatalogFileDataSection.Datasets == null)
		{
			return;
		}
		for (int i = 0; i < parsedDatalogFileHeader.Sensors.Length; i++)
		{
			DatalogExpPortConfigInfo datalogExpPortConfigInfo = CreateConfigInfoFromSensorConfigurationTokens(parsedDatalogFileHeader.Sensors[i]);
			if (datalogExpPortConfigInfo != null)
			{
				CreateVerticalAxis(datalogExpPortConfigInfo);
				double num = 0.0;
				if (parsedDatalogFileDataSection.Datasets[i].Size >= 2)
				{
					num = 1.0 / (parsedDatalogFileDataSection.Datasets[i].XValues[1] - parsedDatalogFileDataSection.Datasets[i].XValues[0]);
				}
				double num2 = ((parsedDatalogFileHeader.DurationMS == 0.0) ? (1.0 / num * (double)parsedDatalogFileDataSection.Datasets[i].Size - 1.0 / num) : parsedDatalogFileHeader.DurationMS);
				if (num2 > XAxisRange.Item2)
				{
					XAxisRange = new Tuple<double, double>(XAxisRange.Item1, num2);
				}
				CreateAcquiredDataSet(datalogExpPortConfigInfo, parsedDatalogFileHeader.TimeStamp, parsedDatalogFileHeader.DurationMS / 1000.0, num, parsedDatalogFileDataSection.Datasets[i]);
			}
		}
	}

	private DatalogExpPortConfigInfo CreateConfigInfoFromSensorConfigurationTokens(string sensorHeader)
	{
		string[] array = sensorHeader.Split(new char[1] { '_' });
		if (array.Count() == 3)
		{
			string selectedPort = array[0];
			string hardwareModeInfoName = array[1];
			_ = array[2];
			ModeSelectorBlock modeSelectorBlock = RootCategory.Categories.SelectMany((ModeSelectorCategory t) => t.AllBlocks.Where((ModeSelectorBlock block) => (block.BlockDefinition.HardwareModeInfo != null && (block.BlockDefinition.HardwareModeInfo.Name == hardwareModeInfoName || block.BlockDefinition.HardwareModeInfo.AlternativeName == hardwareModeInfoName)) ? true : false)).FirstOrDefault();
			ModeSelectorCategory modeSelectorCategory = RootCategory.Categories.Where((ModeSelectorCategory t) => t.Name == modeSelectorBlock.BlockDefinition.PolyGroupName).FirstOrDefault();
			if (modeSelectorCategory != null && modeSelectorBlock != null)
			{
				DatalogExpPortConfigInfo configInfo = new DatalogExpPortConfigInfo(this, RootCategory, PortClaimerModel);
				configInfo.InitializeSelection(modeSelectorCategory);
				configInfo.SelectedMode = modeSelectorBlock;
				configInfo.SelectedPort = selectedPort;
				DatalogExpPortConfigInfo datalogExpPortConfigInfo = ConfigurationManager.UniqueConfiguredEntries.Where((DatalogExpPortConfigInfo x) => x.ID == configInfo.ID).SingleOrDefault();
				if (datalogExpPortConfigInfo != null)
				{
					return datalogExpPortConfigInfo;
				}
				return configInfo;
			}
		}
		return null;
	}

	public DatalogExpPortConfigInfo GetConfigInfofromBlockDefinition(BlockDefinition blockDefinition)
	{
		List<DatalogExpPortConfigInfo> list = ConfigurationManager.UniqueConfiguredEntries.Where((DatalogExpPortConfigInfo x) => x.SelectedMode.BlockDefinition.UniqueID == blockDefinition.UniqueID).ToList();
		if (list.Count > 0)
		{
			return list[0];
		}
		return null;
	}

	public void ImportDatalogFile(FileStorageLocation storageLocation, string fileName, ImportSuccessAction successAction)
	{
		TheDeviceModel.ImportDatalogFile(storageLocation, fileName, ParseImportedDatalogFile, successAction);
	}

	public void RemoveValuesFromDataset(string datasetID, double startValue, double endValue)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet datalogDataSet = DataSetDictionary.Where((DatalogDataSet x) => x.ID == datasetID).SingleOrDefault();
		if (datalogDataSet == null)
		{
			return;
		}
		List<Tuple<int, int>> list = FindPointRangesToRemove(startValue, endValue, datalogDataSet.DataPoints);
		List<Point> list2 = new List<Point>(datalogDataSet.DataPoints);
		foreach (Tuple<int, int> item2 in list)
		{
			double rangeNeighborsAverage = GetRangeNeighborsAverage(item2, datalogDataSet.DataPoints);
			if (item2.Item1 == item2.Item2)
			{
				list2.RemoveAt(item2.Item1);
				int item = item2.Item1;
				Point val = datalogDataSet.DataPoints[item2.Item1];
				list2.Insert(item, new Point(val.X, rangeNeighborsAverage));
				continue;
			}
			int num = item2.Item2 - item2.Item1 + 1;
			List<Point> list3 = new List<Point>(num);
			for (int num2 = item2.Item1; num2 <= item2.Item2; num2++)
			{
				Point val2 = datalogDataSet.DataPoints[num2];
				list3.Add(new Point(val2.X, rangeNeighborsAverage));
			}
			list2.RemoveRange(item2.Item1, num);
			list2.InsertRange(item2.Item1, list3);
		}
		datalogDataSet.ReplaceAllPoints(list2);
	}

	private List<Tuple<int, int>> FindPointRangesToRemove(double startValue, double endValue, List<Point> points)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		for (int i = 0; i < points.Count; i++)
		{
			Point val = points[i];
			if (val.Y >= startValue)
			{
				Point val2 = points[i];
				if (val2.Y <= endValue)
				{
					list.Add(i);
				}
			}
		}
		List<Tuple<int, int>> list2 = new List<Tuple<int, int>>();
		if (list.Count > 0)
		{
			int item = list[0];
			int num = list[0];
			for (int j = 0; j < list.Count; j++)
			{
				if (j > 0 && j < list.Count - 1)
				{
					if (list[j - 1] != list[j] - 1)
					{
						num = list[j - 1];
						list2.Add(new Tuple<int, int>(item, num));
						item = list[j];
					}
				}
				else if (j == list.Count - 1)
				{
					num = list[j];
					list2.Add(new Tuple<int, int>(item, num));
				}
			}
		}
		return list2;
	}

	private double GetRangeNeighborsAverage(Tuple<int, int> indexRange, List<Point> points)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (indexRange.Item1 > 0 && indexRange.Item2 < points.Count - 1)
		{
			Point val = points[indexRange.Item1 - 1];
			double y = val.Y;
			Point val2 = points[indexRange.Item2 + 1];
			return (y + val2.Y) / 2.0;
		}
		if (indexRange.Item1 == 0 && indexRange.Item2 == points.Count - 1)
		{
			return 0.0;
		}
		if (indexRange.Item1 == 0)
		{
			Point val3 = points[indexRange.Item2 + 1];
			return val3.Y;
		}
		Point val4 = points[indexRange.Item1 - 1];
		return val4.Y;
	}

	public void ScriptCompanionVI()
	{
		double num = Duration;
		if (DurationUnits == DatalogDurationUnit.Minutes)
		{
			num /= 60.0;
		}
		VirtualInstrument scriptingCompanion = ScriptingCompanion;
		using IActiveTransaction activeTransaction = scriptingCompanion.TransactionManager.BeginTransaction("Setup datalog program", TransactionPurpose.NonUser);
		GPScriptHelper.ScriptDatalogProgram(scriptingCompanion.BlockDiagram, num, DurationUnits, Rate, RateMode, ConfigurationManager.SortedUniqueConfiguredEntries, Axes, GetSelfAndDescendantsBreadthFirst(null).OfType<VIDependency>());
		activeTransaction.Commit();
	}

	public void ConvertDatasetUnits(string datasetID, string oldUnit, string newUnit)
	{
		DatalogDataSet theDataset = GetDatasetByID(datasetID);
		if (!DataSetDictionary.Contains(theDataset))
		{
			return;
		}
		DatasetUnitConverter datasetUnitConverter = CreateDatasetUnitConverter(oldUnit, newUnit);
		if (datasetUnitConverter == null)
		{
			return;
		}
		DatalogDataSet datalogDataSet = theDataset;
		string selectedUnit = (theDataset.Unit = newUnit);
		datalogDataSet.SelectedUnit = selectedUnit;
		theDataset.ReplaceAllPoints(datasetUnitConverter.Convert(theDataset.DataPoints));
		DatalogVerticalAxisModel axis = GetAxis(theDataset.VerticalAxisID);
		IEnumerable<DatalogDataSet> enumerable = DataSetDictionary.SelectMany((DatalogDataSet x) => DataSetDictionary.Where((DatalogDataSet y) => y.VerticalAxisID == theDataset.VerticalAxisID)).Distinct();
		bool flag = true;
		foreach (DatalogDataSet item in enumerable)
		{
			if (item.SelectedUnit != theDataset.SelectedUnit)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			axis.Unit = theDataset.SelectedUnit;
		}
		else
		{
			axis.Unit = "---";
		}
		axis.IsAutoScale = false;
		axis.IsAutoScale = true;
	}

	private DatasetUnitConverter CreateDatasetUnitConverter(string oldUnit, string newUnit)
	{
		DatasetUnitConverter result = null;
		switch (oldUnit)
		{
		case "°C":
			if (newUnit == "°F")
			{
				result = new CToFUnitConverter();
			}
			break;
		case "°F":
			if (newUnit == "°C")
			{
				result = new FToCUnitConverter();
			}
			break;
		case "rot":
			if (newUnit == "deg")
			{
				result = new RotToDegUnitConverter();
			}
			break;
		case "deg":
			if (newUnit == "rot")
			{
				result = new DegToRotUnitConverter();
			}
			break;
		case "cm":
			if (newUnit == "in")
			{
				result = new CmToInUnitConverter();
			}
			break;
		case "in":
			if (newUnit == "cm")
			{
				result = new InToCmUnitConverter();
			}
			break;
		}
		return result;
	}

	public void CreateDataLoggingProgram(BlockDiagram blockDiagram)
	{
		double num = Duration;
		if (DurationUnits == DatalogDurationUnit.Minutes)
		{
			num /= 60.0;
		}
		using IActiveTransaction activeTransaction = blockDiagram.TransactionManager.BeginTransaction("Create data logging program", TransactionPurpose.NonUser);
		GPScriptHelper.ScriptCreateDataLoggingProgram(blockDiagram, num, DurationUnits, Rate, RateMode, ConfigurationManager.ConfiguredEntries);
		activeTransaction.Commit();
	}

	public void MoveDatasetToDifferentAxis(string datasetID, string axisID, bool isNewAxis)
	{
		DatalogDataSet datasetByID = GetDatasetByID(datasetID);
		if (isNewAxis)
		{
			axisID = ((!(axisID == "GenericAxis")) ? CreateVerticalAxisCopy(GetAxis(axisID)) : CreateGenericVerticalAxis());
		}
		datasetByID.VerticalAxisID = axisID;
	}

	private void NotifyModelCollectionChangedEvent(object sender, DatalogModelCollectionChangedEventArgs e)
	{
		if (OnDatasetCollectionChanged != null)
		{
			OnDatasetCollectionChanged(sender, e);
		}
	}

	public void RefreshIsExperimentConfigured()
	{
		if (ConfigurationManager.IsConfigured)
		{
			IsExperimentConfigured = true;
			return;
		}
		if (DataSetDictionary.Count > 0)
		{
			IsExperimentConfigured = true;
			return;
		}
		foreach (DatalogVerticalAxisModel axis in Axes)
		{
			if (axis.IsZone0Enabled || axis.IsZone1Enabled || axis.IsZone2Enabled)
			{
				IsExperimentConfigured = true;
				return;
			}
		}
		IsExperimentConfigured = false;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if (InOpenFile && (object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is PortClaimerModel)
			{
				PortClaimerModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DeviceModel)
			{
				DeviceModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DatalogExperimentConfigurationManager)
			{
				ConfigurationManagerPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
		}
		return true;
	}

	private void PortClaimerModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!ExperimentRunning && e.PropertyName.Contains("ClaimManager"))
		{
			string portIndex = e.PropertyName.Substring(4, 3);
			using IActiveTransaction transaction = ((TransactionManager != null && TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? TransactionManager.BeginTransaction("AutoID update experiment port configuration", TransactionPurpose.User) : null);
			UpdateConfigurationFromPortClaimer(portIndex);
			transaction.CheckNullCommit();
		}
	}

	private void DeviceModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "HighRateDatalogSessionRunning":
			IsHighFrequencyRate = TheDeviceModel.HighRateDatalogSessionRunning;
			break;
		case "LockUI":
			ExperimentRunning = TheDeviceModel.LockUI;
			break;
		case "RuntimeType":
			if (TheDeviceModel.RuntimeType == "NXT")
			{
				using IActiveTransaction transaction = ((TransactionManager != null && TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? TransactionManager.BeginTransaction("Coerce Rate for NXT", TransactionPurpose.NonUser) : null);
				Rate = 10.0;
				transaction.CheckNullCommit();
			}
			ConnectedDeviceRuntimeType = TheDeviceModel.RuntimeType;
			break;
		case "DatalogIsActiveDocument":
			OnPropertyChanged("IsGraphProgrammingDisabled");
			break;
		}
	}

	private void ConfigurationManagerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "ConfigInfoList":
			OnPropertyChanged("ConfigInfoList");
			break;
		case "IsConfigured":
			TheDeviceModel.IsDataloggerConfigured = ConfigurationManager.IsConfigured;
			OnPropertyChanged("IsExperimentConfigured");
			break;
		case "Parent":
			break;
		}
	}

	public void SetPlotVisibility(DatalogDataSet dataset, bool visibility)
	{
		if (!DataSetDictionary.Contains(dataset))
		{
			return;
		}
		List<DatalogDataSet> list = DataSetDictionary.SelectMany((DatalogDataSet x) => DataSetDictionary.Where((DatalogDataSet y) => y.ID.Contains(dataset.ID))).Distinct().ToList();
		foreach (DatalogDataSet item in list)
		{
			item.PlotVisibility = visibility;
			if (item.Source == DataSetSource.CurveFit && !visibility)
			{
				item.CurveFit = DatalogCurveFit.None;
				item.ReplaceAllPoints(null);
			}
		}
	}

	public void RefreshIsDataloggerConfigured()
	{
		TheDeviceModel.IsDataloggerConfigured = ConfigurationManager.IsConfigured;
	}

	public void CompleteTransaction(bool cancel)
	{
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CancelCurrent;
	}
}
