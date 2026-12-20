using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogVerticalAxisModel : Content
{
	public const string IDPropertyName = "ID";

	public const string LabelPropertyName = "Label";

	public const string OrientationPropertyName = "Orientation";

	public const string RangePropertyName = "Range";

	public const string IsSelectedPropertyName = "IsSelected";

	public const string PortPropertyName = "Port";

	public const string NamePropertyName = "Name";

	public const string HardwareIconPathName = "HardwareIconPath";

	public const string UnitsPropertyName = "Units";

	public const string UnitPropertyName = "Unit";

	public const string ColorPropertyName = "Color";

	public const string IsAutoScalePropertyName = "IsAutoScale";

	public const string TriggerLockPropertyName = "TriggerLock";

	public const string IsTrigger0EnabledPropertyName = "IsTrigger0Enabled";

	public const string IsTrigger1EnabledPropertyName = "IsTrigger1Enabled";

	public const string Trigger0ValuePropertyName = "Trigger0Value";

	public const string Trigger1ValuePropertyName = "Trigger1Value";

	public const string IsZone0EnabledPropertyName = "IsZone0Enabled";

	public const string IsZone1EnabledPropertyName = "IsZone1Enabled";

	public const string IsZone2EnabledPropertyName = "IsZone2Enabled";

	private const string DatalogProgrammingDependencyPrefix = "__GraphProgramming_";

	public const string Zone0VINamePropertyName = "Zone0VIName";

	public const string Zone1VINamePropertyName = "Zone1VIName";

	public const string Zone2VINamePropertyName = "Zone2VIName";

	public const string EnabledZoneSymbol0PropertyName = "EnabledZoneSymbol0";

	public const string EnabledZoneSymbol1PropertyName = "EnabledZoneSymbol1";

	public const string EnabledZoneSymbol2PropertyName = "EnabledZoneSymbol2";

	public const string IsCalculatedAxisPropertyName = "IsCalculatedAxis";

	public const string IsCopiedAxisPropertyName = "IsCopiedAxis";

	public const string ModePropertyName = "Mode";

	public const string BlockDefinitionPropertyName = "BlockDefinition";

	private DatalogGraphProgram _graphProgram;

	private string _id;

	private string _label;

	private Orientation _orientation;

	private Tuple<double, double> _range;

	private bool _isSelected;

	private string _port;

	private string _name;

	private string _hardwareIconPath;

	private List<string> _units;

	private string _unit;

	private string _color;

	private bool _isAutoScale;

	private bool _triggerLock;

	private bool _isCalculatedAxis;

	private string _mode;

	private BlockDefinition _blockDefinition;

	public string ID
	{
		get
		{
			return _id;
		}
		set
		{
			if (_id != value)
			{
				_id = value;
				OnPropertyChanged("ID");
			}
		}
	}

	public string Label
	{
		get
		{
			return _label;
		}
		set
		{
			if (_label != value)
			{
				_label = value;
				OnPropertyChanged("Label");
			}
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _orientation;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (_orientation != value)
			{
				_orientation = value;
				OnPropertyChanged("Orientation");
			}
		}
	}

	public Tuple<double, double> Range
	{
		get
		{
			return _range;
		}
		set
		{
			if (_range != value)
			{
				Tuple<double, double> range = _range;
				_range = value;
				UpdateDefaultTriggerValues();
				TransactionRecruiter.EnlistPropertyItem(this, "Range", range, _range, (Tuple<double, double> d, TransactionItemCallbackReason _) =>
				{
					_range = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (_isSelected != value)
			{
				_isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public string Port
	{
		get
		{
			return _port;
		}
		set
		{
			if (_port != value && value != _port)
			{
				string port = _port;
				_port = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Port", port, _port, (string d, TransactionItemCallbackReason _) =>
				{
					_port = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (value != _name)
			{
				_name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public string HardwareIconPath
	{
		get
		{
			return _hardwareIconPath;
		}
		set
		{
			if (value != _hardwareIconPath)
			{
				_hardwareIconPath = value;
				OnPropertyChanged("HardwareIconPath");
			}
		}
	}

	public List<string> Units
	{
		get
		{
			return _units;
		}
		set
		{
			if (_units != value)
			{
				_units = value;
				OnPropertyChanged("Units");
			}
		}
	}

	public string Unit
	{
		get
		{
			return _unit;
		}
		set
		{
			if (_unit != value)
			{
				string unit = _unit;
				_unit = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Unit", unit, _unit, (string d, TransactionItemCallbackReason _) =>
				{
					_unit = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string Color
	{
		get
		{
			return _color;
		}
		set
		{
			if (_color != value)
			{
				string color = _color;
				_color = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Color", color, _color, (string d, TransactionItemCallbackReason _) =>
				{
					_color = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsAutoScale
	{
		get
		{
			return _isAutoScale;
		}
		set
		{
			if (value != _isAutoScale)
			{
				bool isAutoScale = _isAutoScale;
				_isAutoScale = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsAutoScale", isAutoScale, _isAutoScale, (bool d, TransactionItemCallbackReason _) =>
				{
					_isAutoScale = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool TriggerLock
	{
		get
		{
			return _triggerLock;
		}
		set
		{
			if (value != _triggerLock)
			{
				_triggerLock = value;
				OnPropertyChanged("TriggerLock");
			}
		}
	}

	public bool IsTrigger0Enabled => _graphProgram.AllTriggers[0].IsEnabled;

	public bool IsTrigger1Enabled => _graphProgram.AllTriggers[1].IsEnabled;

	public double Trigger0Value
	{
		get
		{
			return _graphProgram.AllTriggers[0].Value;
		}
		set
		{
			if (value != _graphProgram.AllTriggers[0].Value)
			{
				double value2 = _graphProgram.AllTriggers[0].Value;
				_graphProgram.AllTriggers[0].Value = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Trigger0Value", value2, _graphProgram.AllTriggers[0].Value, (double d, TransactionItemCallbackReason _) =>
				{
					_graphProgram.AllTriggers[0].Value = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public double Trigger1Value
	{
		get
		{
			return _graphProgram.AllTriggers[1].Value;
		}
		set
		{
			if (value != _graphProgram.AllTriggers[1].Value)
			{
				double value2 = _graphProgram.AllTriggers[1].Value;
				_graphProgram.AllTriggers[1].Value = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Trigger1Value", value2, _graphProgram.AllTriggers[1].Value, (double d, TransactionItemCallbackReason _) =>
				{
					_graphProgram.AllTriggers[1].Value = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsZone0Enabled
	{
		get
		{
			return _graphProgram.AllZones[0].IsEnabled;
		}
		set
		{
			if (value != _graphProgram.AllZones[0].IsEnabled)
			{
				bool isEnabled = _graphProgram.AllZones[0].IsEnabled;
				_graphProgram.EnableZone(0, value);
				RefreshTriggerAndZoneProperties();
				TransactionRecruiter.EnlistPropertyItem(this, "IsZone0Enabled", isEnabled, _graphProgram.AllZones[0].IsEnabled, (bool d, TransactionItemCallbackReason _) =>
				{
					_graphProgram.EnableZone(0, d);
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsZone1Enabled
	{
		get
		{
			return _graphProgram.AllZones[1].IsEnabled;
		}
		set
		{
			if (value != _graphProgram.AllZones[1].IsEnabled)
			{
				bool isEnabled = _graphProgram.AllZones[1].IsEnabled;
				_graphProgram.EnableZone(1, value);
				RefreshTriggerAndZoneProperties();
				TransactionRecruiter.EnlistPropertyItem(this, "IsZone1Enabled", isEnabled, _graphProgram.AllZones[1].IsEnabled, (bool d, TransactionItemCallbackReason _) =>
				{
					_graphProgram.EnableZone(1, d);
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsZone2Enabled
	{
		get
		{
			return _graphProgram.AllZones[2].IsEnabled;
		}
		set
		{
			if (value != _graphProgram.AllZones[2].IsEnabled)
			{
				bool isEnabled = _graphProgram.AllZones[2].IsEnabled;
				_graphProgram.EnableZone(2, value);
				RefreshTriggerAndZoneProperties();
				TransactionRecruiter.EnlistPropertyItem(this, "IsZone2Enabled", isEnabled, _graphProgram.AllZones[2].IsEnabled, (bool d, TransactionItemCallbackReason _) =>
				{
					_graphProgram.EnableZone(2, d);
				}, TransactionHints.Semantic);
			}
		}
	}

	[Import]
	public IX3VIDependencyCreator X3VIDependencyCreator { get; set; }

	public string Zone0VIName
	{
		get
		{
			return _graphProgram.AllZones[0].VIName;
		}
		internal set
		{
			if (value != _graphProgram.AllZones[0].VIName)
			{
				_graphProgram.AllZones[0].VIName = value;
				OnPropertyChanged("Zone0VIName");
			}
		}
	}

	public string Zone1VIName
	{
		get
		{
			return _graphProgram.AllZones[1].VIName;
		}
		internal set
		{
			if (value != _graphProgram.AllZones[1].VIName)
			{
				_graphProgram.AllZones[1].VIName = value;
				OnPropertyChanged("Zone1VIName");
			}
		}
	}

	public string Zone2VIName
	{
		get
		{
			return _graphProgram.AllZones[2].VIName;
		}
		internal set
		{
			if (value != _graphProgram.AllZones[2].VIName)
			{
				_graphProgram.AllZones[2].VIName = value;
				OnPropertyChanged("Zone2VIName");
			}
		}
	}

	public string EnabledZoneSymbol0
	{
		get
		{
			if (_graphProgram.EnabledZones.Count > 0)
			{
				return _graphProgram.EnabledZones[0].Index.ToString();
			}
			return string.Empty;
		}
	}

	public string EnabledZoneSymbol1
	{
		get
		{
			if (_graphProgram.EnabledZones.Count > 1)
			{
				return _graphProgram.EnabledZones[1].Index.ToString();
			}
			return string.Empty;
		}
	}

	public string EnabledZoneSymbol2
	{
		get
		{
			if (_graphProgram.EnabledZones.Count > 2)
			{
				return _graphProgram.EnabledZones[2].Index.ToString();
			}
			return string.Empty;
		}
	}

	public bool IsCalculatedAxis
	{
		get
		{
			return _isCalculatedAxis;
		}
		set
		{
			if (value != _isCalculatedAxis)
			{
				_isCalculatedAxis = value;
				OnPropertyChanged("IsCalculatedAxis");
			}
		}
	}

	public bool IsCopiedAxis => ID.Contains("_");

	public bool AllowDefaultTrigger0ValueChange => _graphProgram.AllTriggers[0].AllowDefaultValueChange;

	public bool AllowDefaultTrigger1ValueChange => _graphProgram.AllTriggers[1].AllowDefaultValueChange;

	public string Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			if (value != _mode)
			{
				string mode = _mode;
				_mode = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Mode", mode, _mode, (string d, TransactionItemCallbackReason _) =>
				{
					_mode = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public double FitToScaleMin { get; set; }

	public double FitToScaleMax { get; set; }

	public string ToolTipDisplayName { get; set; }

	public BlockDefinition BlockDefinition
	{
		get
		{
			return _blockDefinition;
		}
		set
		{
			if (value != _blockDefinition)
			{
				BlockDefinition blockDefinition = _blockDefinition;
				_blockDefinition = value;
				TransactionRecruiter.EnlistPropertyItem(this, "BlockDefinition", blockDefinition, _blockDefinition, (BlockDefinition d, TransactionItemCallbackReason _) =>
				{
					_blockDefinition = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsGenericAxis { get; set; }

	public bool UsingBlockShortDisplayName { get; set; }

	public void CreateGraphPrograms()
	{
		X3Log.DebugLog.Assert(string.IsNullOrEmpty(Zone0VIName), "Warning: Zone0VIName is not null or empty");
		X3Log.DebugLog.Assert(string.IsNullOrEmpty(Zone1VIName), "Warning: Zone1VIName is not null or empty");
		X3Log.DebugLog.Assert(string.IsNullOrEmpty(Zone2VIName), "Warning: Zone2VIName is not null or empty");
		Zone0VIName = X3VIDependencyCreator.CreateNewX3VI(this, "__GraphProgramming_", persistent: true);
		Zone1VIName = X3VIDependencyCreator.CreateNewX3VI(this, "__GraphProgramming_", persistent: true);
		Zone2VIName = X3VIDependencyCreator.CreateNewX3VI(this, "__GraphProgramming_", persistent: true);
	}

	public void RemoveGraphPrograms()
	{
		if (!string.IsNullOrEmpty(Zone0VIName) && !string.IsNullOrEmpty(Zone1VIName) && !string.IsNullOrEmpty(Zone2VIName))
		{
			X3VIDependencyCreator.DestroyX3VI(this, Zone0VIName);
			X3VIDependencyCreator.DestroyX3VI(this, Zone1VIName);
			X3VIDependencyCreator.DestroyX3VI(this, Zone2VIName);
		}
	}

	public DatalogVerticalAxisModel()
	{
		TriggerLock = true;
		Color = "#FFFFFFFF";
		Orientation = (Orientation)0;
		Units = new List<string>();
		IsAutoScale = false;
		IsGenericAxis = false;
		IsSelected = false;
		_graphProgram = new DatalogGraphProgram();
	}

	public void Initialize(DatalogExpPortConfigInfo configuration)
	{
		ID = configuration.ID;
		Range = new Tuple<double, double>(configuration.SelectedMode.BlockDefinition.HardwareModeInfo.RangeMin, configuration.SelectedMode.BlockDefinition.HardwareModeInfo.RangeMax);
		FitToScaleMin = configuration.SelectedMode.BlockDefinition.HardwareModeInfo.RangeMin;
		FitToScaleMax = configuration.SelectedMode.BlockDefinition.HardwareModeInfo.RangeMax;
		Orientation = (Orientation)0;
		Label = CreateAxisLabel(configuration);
		ToolTipDisplayName = Label;
		Name = configuration.SelectedHardware.Name;
		Color = configuration.SelectedPlotColor;
		HardwareIconPath = configuration.SelectedMode.BlockDefinition.PolyGroup.GetDiagramIconPath();
		Port = PortClaimerModel.GetPorts(configuration.SelectedPort);
		Unit = configuration.SelectedMode.BlockDefinition.HardwareModeInfo.Unit;
		Units = configuration.SelectedMode.BlockDefinition.PolyGroup.Hardware.Units;
		Mode = configuration.SelectedMode.BlockDefinition.Mode;
		BlockDefinition = configuration.SelectedMode.BlockDefinition;
	}

	private string CreateAxisLabel(DatalogExpPortConfigInfo configuration)
	{
		if (configuration.SelectedHardware != null && configuration.SelectedMode != null && configuration.SelectedPort != null)
		{
			string text = configuration.SelectedMode.BlockDefinition.ShortDisplayName.Replace(" ", string.Empty);
			UsingBlockShortDisplayName = true;
			if (text.Contains("MISSING"))
			{
				text = configuration.SelectedMode.BlockDefinition.DisplayName.Replace(" ", string.Empty);
				UsingBlockShortDisplayName = false;
			}
			return configuration.SelectedMode.BlockDefinition.PolyGroup.DisplayNamePrefix + ":" + text + ":" + PortClaimerModel.GetPorts(configuration.SelectedPort);
		}
		return string.Empty;
	}

	private void UpdateDefaultTriggerValues()
	{
		double num = Range.Item2 - Range.Item1;
		if (AllowDefaultTrigger0ValueChange)
		{
			Trigger0Value = Range.Item1 + num * 0.66;
		}
		if (AllowDefaultTrigger1ValueChange)
		{
			Trigger1Value = Range.Item1 + num * 0.33;
		}
	}

	private void RefreshTriggerAndZoneProperties()
	{
		TransactionRecruiter.EnlistPropertyChanged(this, "IsTrigger0Enabled");
		TransactionRecruiter.EnlistPropertyChanged(this, "IsTrigger1Enabled");
		TransactionRecruiter.EnlistPropertyChanged(this, "EnabledZoneSymbol0");
		TransactionRecruiter.EnlistPropertyChanged(this, "EnabledZoneSymbol1");
		TransactionRecruiter.EnlistPropertyChanged(this, "EnabledZoneSymbol2");
	}
}
