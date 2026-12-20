using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogExpPortConfigInfo : Content
{
	public const string ModesListPropertyName = "ModesList";

	public const string PortsListPropertyName = "PortsList";

	public const string AvailablePlotColorsPropertyName = "AvailablePlotColors";

	public const string SelectedHardwarePropertyName = "SelectedHardware";

	public const string SelectedHardwareIconPathPropertyName = "SelectedHardwareIconPath";

	public const string SelectedModePropertyName = "SelectedMode";

	public const string SelectedPortPropertyName = "SelectedPort";

	public const string SelectedPlotColorPropertyName = "SelectedPlotColor";

	public const string IsPortConfiguredPropertyName = "IsPortConfigured";

	public const string IDPropertyName = "ID";

	public const string IsValidPropertyName = "IsValid";

	public const string IsUniquePropertyName = "IsUnique";

	public const string IsConflictingPropertyName = "IsConflicting";

	private List<string> _inputPorts;

	private List<string> _outputPorts;

	private PortDirection _hardwareDirection;

	private DataLogExperimentDataService _datalogExperimentModel;

	private List<string> _availablePlotColors;

	private ModeSelectorCategory _selectedHardware;

	private string _selectedHardwareIconPath;

	private ModeSelectorBlock _selectedMode;

	private string _selectedPort;

	private string _selectedPlotColor;

	private bool _isPortConfigured;

	private bool _isValid;

	private bool _isUnique;

	private bool _isConflicting;

	public PortClaimerModel PortClaimerModel { get; set; }

	public List<ModeSelectorCategory> AvailableSensors { get; private set; }

	public ObservableCollection<ModeSelectorBlock> ModesList { get; set; }

	public List<string> PortsList { get; set; }

	public List<string> AvailablePlotColors
	{
		get
		{
			return _availablePlotColors;
		}
		set
		{
			if (value != _availablePlotColors)
			{
				_availablePlotColors = value;
				OnPropertyChanged("AvailablePlotColors");
			}
		}
	}

	public ModeSelectorCategory SelectedHardware
	{
		get
		{
			return _selectedHardware;
		}
		set
		{
			if (value != _selectedHardware)
			{
				ModeSelectorCategory selectedHardware = _selectedHardware;
				_selectedHardware = value;
				InitializeSelection(value);
				TransactionRecruiter.EnlistPropertyItem(this, "SelectedHardware", selectedHardware, _selectedHardware, (ModeSelectorCategory d, TransactionItemCallbackReason _) =>
				{
					_selectedHardware = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string SelectedHardwareIconPath
	{
		get
		{
			return _selectedHardwareIconPath;
		}
		set
		{
			if (value != _selectedHardwareIconPath)
			{
				string selectedHardwareIconPath = _selectedHardwareIconPath;
				_selectedHardwareIconPath = value;
				TransactionRecruiter.EnlistPropertyItem(this, "SelectedHardwareIconPath", selectedHardwareIconPath, _selectedHardwareIconPath, (string d, TransactionItemCallbackReason _) =>
				{
					_selectedHardwareIconPath = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public ModeSelectorBlock SelectedMode
	{
		get
		{
			return _selectedMode;
		}
		set
		{
			if (value != _selectedMode)
			{
				ModeSelectorBlock selectedMode = _selectedMode;
				_selectedMode = value;
				TransactionRecruiter.EnlistPropertyItem(this, "SelectedMode", selectedMode, _selectedMode, (ModeSelectorBlock d, TransactionItemCallbackReason _) =>
				{
					_selectedMode = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string SelectedPort
	{
		get
		{
			return _selectedPort;
		}
		set
		{
			if (value != _selectedPort)
			{
				string selectedPort = _selectedPort;
				_selectedPort = value;
				TransactionRecruiter.EnlistPropertyItem(this, "SelectedPort", selectedPort, _selectedPort, (string d, TransactionItemCallbackReason _) =>
				{
					_selectedPort = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string SelectedPlotColor
	{
		get
		{
			return _selectedPlotColor;
		}
		set
		{
			if (value != _selectedPlotColor)
			{
				string selectedPlotColor = _selectedPlotColor;
				_selectedPlotColor = value;
				TransactionRecruiter.EnlistPropertyItem(this, "SelectedPlotColor", selectedPlotColor, _selectedPlotColor, (string d, TransactionItemCallbackReason _) =>
				{
					_selectedPlotColor = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsPortConfigured
	{
		get
		{
			return _isPortConfigured;
		}
		set
		{
			if (value != _isPortConfigured)
			{
				bool isPortConfigured = _isPortConfigured;
				_isPortConfigured = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsPortConfigured", isPortConfigured, _isPortConfigured, (bool d, TransactionItemCallbackReason _) =>
				{
					_isPortConfigured = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string ID => CreateID();

	public bool IsValid
	{
		get
		{
			return _isValid;
		}
		set
		{
			if (value != _isValid)
			{
				bool isValid = _isValid;
				_isValid = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsValid", isValid, _isValid, (bool d, TransactionItemCallbackReason _) =>
				{
					_isValid = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsUnique
	{
		get
		{
			return _isUnique;
		}
		set
		{
			if (value != _isUnique)
			{
				bool isUnique = _isUnique;
				_isUnique = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsUnique", isUnique, _isUnique, (bool d, TransactionItemCallbackReason _) =>
				{
					_isUnique = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsConflicting
	{
		get
		{
			return _isConflicting;
		}
		set
		{
			if (value != _isConflicting)
			{
				bool isConflicting = _isConflicting;
				_isConflicting = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsConflicting", isConflicting, _isConflicting, (bool d, TransactionItemCallbackReason _) =>
				{
					_isConflicting = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool ConfigurationIsOK
	{
		get
		{
			if (IsValid)
			{
				return !IsConflicting;
			}
			return false;
		}
	}

	public DatalogExpPortConfigInfo(DataLogExperimentDataService datalogExperimentModel, ModeSelectorCategory rootCategory, PortClaimerModel portClaimerModel)
	{
		_datalogExperimentModel = datalogExperimentModel;
		PortClaimerModel = portClaimerModel;
		AvailableSensors = new List<ModeSelectorCategory>();
		List<ModeSelectorCategory> categories = rootCategory.Categories;
		Action<ModeSelectorCategory> action = (ModeSelectorCategory category) =>
		{
			AvailableSensors.Add(category);
		};
		categories.ForEach(action);
		ModesList = new ObservableCollection<ModeSelectorBlock>();
		PortsList = new List<string>();
		SelectedPlotColor = "#FF000000";
		AvailablePlotColors = new List<string>
		{
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Black0),
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Red0),
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Purple0),
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Magenta0),
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Yellow0),
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Orange0),
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Brown0),
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Blue0),
			DatalogPlotColor.GetColorFromIndex(DatalogPlotColorIndex.Green0)
		};
		IsPortConfigured = false;
		_isValid = true;
		_isUnique = true;
		SelectedHardwareIconPath = string.Empty;
		_inputPorts = new List<string>();
		_outputPorts = new List<string>();
		_inputPorts.Add("1");
		_inputPorts.Add("2");
		_inputPorts.Add("3");
		_inputPorts.Add("4");
		_outputPorts.Add("A");
		_outputPorts.Add("B");
		_outputPorts.Add("C");
		_outputPorts.Add("D");
	}

	public void InitializeSelection(ModeSelectorCategory hardware)
	{
		_selectedHardware = hardware;
		for (int num = ModesList.Count - 1; num >= 0; num--)
		{
			ModeSelectorBlock item = ModesList[num];
			ModesList.RemoveAt(num);
			TransactionRecruiter.EnlistCollectionItem(this, ModesList, CollectionChangeTypes.Remove, item, TransactionHints.Semantic);
		}
		if (hardware != null && hardware.PolyGroup != null)
		{
			PolyGroup polyGroup = hardware.PolyGroup;
			SelectedHardwareIconPath = polyGroup.GetDiagramIconPath();
			foreach (ModeSelectorBlock item2 in hardware.AllBlocks.Where((ModeSelectorBlock t) => t.BlockDefinition.HardwareModeInfo != null))
			{
				ModesList.Add(item2);
				TransactionRecruiter.EnlistCollectionItem(this, ModesList, CollectionChangeTypes.Add, item2, TransactionHints.Semantic);
			}
			bool flag = false;
			string selectedPort = string.Empty;
			if (_hardwareDirection == polyGroup.Hardware.Direction && !string.IsNullOrEmpty(_selectedPort))
			{
				flag = true;
				selectedPort = _selectedPort;
			}
			_hardwareDirection = polyGroup.Hardware.Direction;
			string selectedPort2 = string.Empty;
			List<string> list = new List<string>();
			foreach (string ports in PortsList)
			{
				list.Add(ports);
			}
			UndoRedoPortsListPolicy oldValue = new UndoRedoPortsListPolicy(list);
			UndoRedoPortsListPolicy undoRedoPortsListPolicy = null;
			List<string> list2 = null;
			if (_hardwareDirection == PortDirection.Input)
			{
				list2 = _inputPorts;
				selectedPort2 = PortClaimerModel.GetPortIDForAvailableHardware(polyGroup, PortType.InputPort, searchDaisyChainPorts: false);
			}
			else if (_hardwareDirection == PortDirection.Output)
			{
				list2 = _outputPorts;
				selectedPort2 = PortClaimerModel.GetPortIDForAvailableHardware(polyGroup, PortType.OutputPort, searchDaisyChainPorts: false);
			}
			PortsList.Clear();
			foreach (string item3 in list2)
			{
				PortsList.Add(item3);
			}
			undoRedoPortsListPolicy = new UndoRedoPortsListPolicy(list2);
			TransactionRecruiter.EnlistPropertyItem(this, "PortsList", oldValue, undoRedoPortsListPolicy, (ReplacePortsListPolicy d, TransactionItemCallbackReason _) =>
			{
				d.Apply(PortsList);
			}, TransactionHints.Semantic);
			if (flag)
			{
				SelectedPort = selectedPort;
			}
			else
			{
				SelectedPort = selectedPort2;
			}
			if (ModesList.Count > 0)
			{
				SelectedMode = ModesList[0];
			}
			foreach (string availablePlotColor in AvailablePlotColors)
			{
				if (availablePlotColor == polyGroup.Hardware.EV3PlotColor)
				{
					SelectedPlotColor = availablePlotColor;
					break;
				}
			}
			IsPortConfigured = true;
		}
		else
		{
			SelectedHardwareIconPath = string.Empty;
			IsPortConfigured = false;
		}
	}

	private string CreateID()
	{
		if (SelectedHardware != null && SelectedMode != null && SelectedPort != null)
		{
			return SelectedMode.BlockDefinition.PolyGroupName + ":" + SelectedMode.BlockDefinition.Mode + ":" + PortClaimerModel.GetPorts(SelectedPort);
		}
		return string.Empty;
	}

	public static string AddLayerToPort(string port)
	{
		return "1" + '.' + port;
	}
}
