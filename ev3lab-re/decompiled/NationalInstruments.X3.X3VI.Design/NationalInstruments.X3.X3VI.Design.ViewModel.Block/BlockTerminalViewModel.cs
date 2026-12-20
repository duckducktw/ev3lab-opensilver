using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

public class BlockTerminalViewModel : ViewModelBase, IWeakEventListener, IDisposable
{
	public const string MaxValueAttributeName = "MaxValue";

	public const string MinValueAttributeName = "MinValue";

	public const string SliderHideMidpointAttributeName = "Slider.HideMidpoint";

	public const string SliderMidpointSnapRadius = "Slider.MidpointSnapRadius";

	public const string DirectionPropertyName = "Direction";

	public const string AlwaysHiddenPropertyName = "AlwaysHidden";

	public const string SpecialHiddenPropertyName = "SpecialHidden";

	public const string HiddenPropertyName = "Hidden";

	public const string SpecialPropertyName = "Special";

	public const string IsPortPropertyName = "IsPort";

	public const string PortIndicatorErrorPropertyName = "PortIndicatorError";

	public const string IsFirstVisibleTerminalPropertyName = "IsFirstVisibleTerminal";

	public const string BlockFamilyPropertyName = "BlockFamily";

	public const string EndPointRotationPropertyName = "EndPointRotation";

	public const string BlockOutputVisibilityPropertyName = "BlockOutputVisibility";

	public const string X3TypePropertyName = "X3Type";

	public const string DataTypePropertyName = "DataType";

	public const string NamePropertyName = "Name";

	public const string ConfiguredValuePropertyName = "ConfiguredValue";

	public const string InMemoryConfiguredValuePropertyName = "InMemoryConfiguredValue";

	public const string ConnectedPropertyName = "Connected";

	public const string ToolTipPropertyName = "ToolTip";

	public const string DisplayNamePropertyName = "DisplayName";

	public const string ConfigurationPathPropertyName = "ConfigurationPath";

	public const string ConfigurationTypePropertyName = "ConfigurationType";

	public const string ValueDisplayPathPropertyName = "ValueDisplayPath";

	public const string IdentificationPathPropertyName = "IdentificationPath";

	private bool _alwaysHidden;

	private bool _specialHidden;

	private bool _hidden;

	private bool _special;

	private bool _isPort;

	private bool _portIndicatorError;

	private bool _isFirstVisibleTerminal;

	private string _displayName;

	private string _configurationPath;

	private TerminalConfigurationType _configurationType;

	private string _valueDisplayPath;

	private string _identificationPath;

	private int _maxInputLength = -1;

	private bool _specialTerminalIsBrickFileName;

	private bool _disposed;

	public MEFPerformanceCache MEFPerformanceCache { get; set; }

	public IClient Client { get; set; }

	public PortClaimerModel PortClaimerModel { get; set; }

	public DeviceModel DeviceModel { get; set; }

	public BlockHelpSupport BlockHelpSupport { get; set; }

	public AdobeAnalyticsLogger Logger { get; set; }

	public BlockNodeViewModel Owner { get; private set; }

	public ConfigurableMethodTerminal Model { get; private set; }

	public string ContextHelpId => BlockHelpSupport.CreateBlockParameterHelpInfoId(Owner.BlockDefinition, Owner.LinkingPolyGroupName, Name);

	public TerminalDirection Direction
	{
		get
		{
			if (Model.Direction != NationalInstruments.SourceModel.Modeling.Direction.Input)
			{
				return TerminalDirection.Output;
			}
			return TerminalDirection.Input;
		}
	}

	public bool AlwaysHidden
	{
		get
		{
			return _alwaysHidden;
		}
		private set
		{
			if (value != _alwaysHidden)
			{
				_alwaysHidden = value;
				RaisePropertyChanged("AlwaysHidden");
				RefreshHidden();
			}
		}
	}

	public bool SpecialHidden
	{
		get
		{
			return _specialHidden;
		}
		private set
		{
			if (value != _specialHidden)
			{
				_specialHidden = value;
				RaisePropertyChanged("SpecialHidden");
				RefreshHidden();
			}
		}
	}

	public bool Hidden
	{
		get
		{
			return _hidden;
		}
		private set
		{
			if (value != _hidden)
			{
				_hidden = value;
				RaisePropertyChanged("Hidden");
			}
		}
	}

	public bool Special
	{
		get
		{
			return _special;
		}
		private set
		{
			if (value != _special)
			{
				_special = value;
				RaisePropertyChanged("Special");
				RefreshSpecialHidden();
			}
		}
	}

	public bool IsPort
	{
		get
		{
			return _isPort;
		}
		private set
		{
			if (value != _isPort)
			{
				_isPort = value;
				if (_isPort)
				{
					PropertyChangedEventManager.AddListener(PortClaimerModel, this, string.Empty);
				}
				else
				{
					PropertyChangedEventManager.RemoveListener(PortClaimerModel, this, string.Empty);
				}
				RaisePropertyChanged("IsPort");
				RefreshPortIndicatorError();
			}
		}
	}

	public PortType PortType { get; private set; }

	public bool PortIndicatorError
	{
		get
		{
			return _portIndicatorError;
		}
		set
		{
			if (value != _portIndicatorError)
			{
				_portIndicatorError = value;
				RaisePropertyChanged("PortIndicatorError");
			}
		}
	}

	public bool IsFirstVisibleTerminal
	{
		get
		{
			return _isFirstVisibleTerminal;
		}
		set
		{
			if (value != _isFirstVisibleTerminal)
			{
				_isFirstVisibleTerminal = value;
				RaisePropertyChanged("IsFirstVisibleTerminal");
			}
		}
	}

	public BlockFamily BlockFamily => Owner.BlockFamily;

	public bool IsOnlyConfigurableWaitForBlock => Owner.IsConfigurableWaitForBlock;

	public int EndPointRotation
	{
		get
		{
			if (Direction == TerminalDirection.Output)
			{
				return 0;
			}
			return 180;
		}
	}

	public Visibility BlockOutputVisibility
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (Connected || Direction == TerminalDirection.Input)
			{
				return (Visibility)1;
			}
			return (Visibility)0;
		}
	}

	public X3Type X3Type => X3DataTypeHelper.GetX3TypeFromDataType(Model.DataType);

	public IDataType DataType => Model.DataType;

	public string Name => Model.Name;

	public string ConfiguredValue => Model.ConfiguredValue;

	public object InMemoryConfiguredValue => Model.InMemoryConfiguredValue;

	public bool Connected => Model.Connected;

	public string ToolTip
	{
		get
		{
			if (string.IsNullOrWhiteSpace(ConfiguredValue) || ConfiguredValueIndicatesWireable(ConfiguredValue))
			{
				return _displayName;
			}
			if (Model.Connected)
			{
				return _displayName;
			}
			if (PortType != PortType.None)
			{
				return _displayName + ": " + PortClaimerModel.GetPorts(ConfiguredValue);
			}
			return string.Concat(str2: (!InMemoryConfiguredValue.GetDataType().Equals(BuiltinDataType.Boolean)) ? ConfiguredValueUtilities.GetUserValueString(InMemoryConfiguredValue) : ((!(bool)InMemoryConfiguredValue) ? GeneralEditor.BooleanFalse : GeneralEditor.BooleanTrue), str0: _displayName, str1: ": ");
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			if (!(_displayName == value))
			{
				_displayName = value;
				RaisePropertyChanged("DisplayName");
				RaisePropertyChanged("ToolTip");
			}
		}
	}

	public string ConfigurationPath
	{
		get
		{
			return _configurationPath;
		}
		set
		{
			if (!(_configurationPath == value))
			{
				_configurationPath = value;
				RaisePropertyChanged("ConfigurationPath");
			}
		}
	}

	public Dictionary<string, string> Attributes { get; private set; }

	public TerminalConfigurationType ConfigurationType
	{
		get
		{
			return _configurationType;
		}
		set
		{
			if (_configurationType != value)
			{
				_configurationType = value;
				RaisePropertyChanged("ConfigurationType");
			}
		}
	}

	public string ValueDisplayPath
	{
		get
		{
			return _valueDisplayPath;
		}
		set
		{
			if (!(_valueDisplayPath == value))
			{
				_valueDisplayPath = value;
				RaisePropertyChanged("ValueDisplayPath");
			}
		}
	}

	public string IdentificationPath
	{
		get
		{
			return _identificationPath;
		}
		set
		{
			if (!(_identificationPath == value))
			{
				_identificationPath = value;
				RaisePropertyChanged("IdentificationPath");
			}
		}
	}

	public ITransactionManager TransactionManager => Model.TransactionManager;

	public bool HasMaxInputLength => MaxInputLength >= 0;

	public int MaxInputLength => _maxInputLength;

	public bool SpecialTerminalIsBrickFileName => _specialTerminalIsBrickFileName;

	private void InitializeFromMEFPerformanceCache(MEFPerformanceCache mefPerformanceCache)
	{
		MEFPerformanceCache = mefPerformanceCache;
		Client = MEFPerformanceCache.Client;
		PortClaimerModel = MEFPerformanceCache.PortClaimerModel;
		DeviceModel = MEFPerformanceCache.DeviceModel;
		BlockHelpSupport = MEFPerformanceCache.BlockHelpSupport;
		Logger = MEFPerformanceCache.Logger;
	}

	public BlockTerminalViewModel(MEFPerformanceCache mefPerformanceCache)
	{
		InitializeFromMEFPerformanceCache(mefPerformanceCache);
	}

	public bool IsViewModelFor(ConfigurableMethodTerminal terminal)
	{
		return Model == terminal;
	}

	public void Initialize(ConfigurableMethodTerminal model, BlockNodeViewModel owner, ParamInfo paramInfo)
	{
		Model = model;
		Owner = owner;
		PropertyChangedEventManager.AddListener(Model, this, string.Empty);
		InitializeBlockDefinitionControlledProperties(paramInfo);
	}

	private void InitializeBlockDefinitionControlledProperties(ParamInfo paramInfo)
	{
		if (Model.HasDirectiveToHide)
		{
			AlwaysHidden = true;
		}
		if (paramInfo.Visibility == ParamVisibilityType.Hidden)
		{
			AlwaysHidden = true;
		}
		else if (paramInfo.Visibility == ParamVisibilityType.Special)
		{
			Special = true;
		}
		if (paramInfo.IsPort)
		{
			IsPort = true;
			PortType = paramInfo.PortType;
		}
		if (Owner.IsCaseStructureSelector && Model.Direction == NationalInstruments.SourceModel.Modeling.Direction.Output)
		{
			AlwaysHidden = true;
		}
		else if (Owner.IsBuiltInStopCondition && Model.Direction == NationalInstruments.SourceModel.Modeling.Direction.Output)
		{
			AlwaysHidden = true;
		}
		else if (Owner.IsStopBlock && Model.HasDirective(X3TerminalCompilerDirective.Result))
		{
			AlwaysHidden = true;
		}
		else if (Owner.IsStartOrConfigurableWaitForBlock && Model.HasDirective(X3TerminalCompilerDirective.Result))
		{
			AlwaysHidden = true;
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		Dictionary<string, string> dictionary = null;
		string displayName = Model.Name;
		TerminalConfigurationType terminalConfigurationType = TerminalConfigurationType.Single;
		text3 = paramInfo.IdentificationPath;
		text = paramInfo.ConfigurationPath;
		text2 = paramInfo.ValueDisplayPath;
		if (!Owner.IsMyBlock && !string.IsNullOrEmpty(paramInfo.DisplayName))
		{
			displayName = paramInfo.DisplayName;
		}
		terminalConfigurationType = paramInfo.ConfigurationType;
		dictionary = paramInfo.Attributes;
		_maxInputLength = paramInfo.MaxInputLength;
		_specialTerminalIsBrickFileName = paramInfo.SpecialTerminalIsBrickFileName;
		DisplayName = displayName;
		Attributes = dictionary;
		if (text == null)
		{
			if (IsPort)
			{
				text = "Port.custom";
			}
			else if (Special)
			{
				if (X3Type == X3Type.X3Boolean)
				{
					text = Client.AbsolutizePath(Path.Combine(Pseudopaths.BuiltinBlockImagesDirectory, "ValueDisplay_Boolean.xml"));
				}
				else if (X3Type == X3Type.X3NumericArray)
				{
					text = "NumericArray.custom";
				}
				else
				{
					text = ((X3Type != X3Type.X3BooleanArray) ? "SpecialTextWired.custom" : "BooleanArray.custom");
				}
			}
			else if (X3Type == X3Type.X3Boolean)
			{
				text = Client.AbsolutizePath(Path.Combine(Pseudopaths.BuiltinBlockImagesDirectory, "ValueDisplay_Boolean.xml"));
			}
			else if (X3Type == X3Type.X3NumericArray)
			{
				text = "NumericArray.custom";
			}
			else
			{
				text = ((X3Type != X3Type.X3BooleanArray) ? "TextBox.custom" : "BooleanArray.custom");
			}
		}
		if (text2 == null)
		{
			if (IsPort)
			{
				text2 = "Port.custom";
			}
			else if (Special)
			{
				text2 = "SpecialTextBlock.custom";
			}
			else
			{
				text2 = ((X3Type != X3Type.X3Boolean) ? "TextBlock.custom" : Client.AbsolutizePath(Path.Combine(Pseudopaths.BuiltinBlockImagesDirectory, "ValueDisplay_Boolean.xml")));
			}
		}
		if (text3 == null && IsPort)
		{
			text3 = Client.AbsolutizePath(Path.Combine(Pseudopaths.BuiltinBlockImagesDirectory, "Identification_Port.png"));
		}
		ConfigurationPath = text;
		ValueDisplayPath = text2;
		IdentificationPath = text3;
		ConfigurationType = terminalConfigurationType;
		if (Owner.IsMyBlock && Model.TransactionManager != null && Model.ConfiguredValue == null && paramInfo.DefaultValue != null)
		{
			SetConfiguredValue(paramInfo.DefaultValue);
		}
	}

	public void SetConfiguredValue(string value)
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("SetTerminalValue", TransactionPurpose.NonUser);
		Model.ConfiguredValue = value;
		activeTransaction.Commit();
		if (value != null)
		{
			_ = Model.ConfigurableMethodCall;
		}
	}

	private void RefreshSpecialHidden()
	{
		SpecialHidden = Special && !ConfiguredValueIndicatesWireable(ConfiguredValue);
	}

	private void RefreshHidden()
	{
		Hidden = AlwaysHidden || SpecialHidden;
	}

	public static bool ConfiguredValueIndicatesWireable(string configuredValue)
	{
		return configuredValue?.Contains("Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF") ?? false;
	}

	public void RefreshPortIndicatorError()
	{
		if (!IsPort || ConfiguredValueIndicatesWireable(ConfiguredValue))
		{
			PortIndicatorError = false;
		}
		else
		{
			PortIndicatorError = !PortClaimerModel.IsPortClaimValid(ConfiguredValue, Owner.BlockDefinition.PolyGroup);
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if (_disposed)
		{
			return true;
		}
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == Model)
			{
				switch (propertyName)
				{
				case "Connected":
				case "ConnectedTerminal":
					RaisePropertyChanged("Connected");
					RaisePropertyChanged("BlockOutputVisibility");
					RaisePropertyChanged("ToolTip");
					break;
				case "ConfiguredValue":
					RaisePropertyChanged("ConfiguredValue");
					RaisePropertyChanged("ToolTip");
					RefreshSpecialHidden();
					RefreshPortIndicatorError();
					break;
				case "InMemoryConfiguredValue":
					RaisePropertyChanged("InMemoryConfiguredValue");
					break;
				case "Direction":
					X3Log.DebugLog.Assert(condition: false, " 'Direction' unexpected");
					RaisePropertyChanged("Direction");
					RaisePropertyChanged("EndPointRotation");
					RaisePropertyChanged("BlockOutputVisibility");
					break;
				case "Name":
					X3Log.DebugLog.Assert(condition: false, " 'Name' unexpected");
					RaisePropertyChanged("Name");
					break;
				case "DataType":
					X3Log.DebugLog.Assert(condition: false, " 'DataType' unexpected");
					RaisePropertyChanged("X3Type");
					RaisePropertyChanged("DataType");
					break;
				}
			}
			else if (sender is PortClaimerModel && propertyName.Contains("Claim"))
			{
				RefreshPortIndicatorError();
			}
		}
		return true;
	}

	public IEnumerable<string> GetPortSelectorData()
	{
		PortDirection direction = ((PortType != PortType.InputPort) ? PortDirection.Output : PortDirection.Input);
		return DeviceModel.GetPorts(direction);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
		}
	}
}
