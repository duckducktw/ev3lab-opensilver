using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Target;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model;

[Export(typeof(DeviceModel))]
[Export(typeof(ITargetCommunication))]
[PartMetadata("ForRootCatalog", null)]
public class DeviceModel : INotifyPropertyChanged, IPartImportsSatisfiedNotification, IWeakEventListener, ITargetCommunication, IDisposable
{
	private const string FakeNXTGuid = "{9BBCE26C-8AF6-4544-97F7-7972CCFA4ADC}";

	private const string FakePBrickGuid = "{A003A9CE-8907-4D02-A550-24A06F7411E2}";

	private const int BrickPollTimerRate = 50;

	private const double NXTCurrentFirmwareVersion = 1.31;

	public const string IsBluetoothScanRunningPropertyName = "IsBluetoothScanRunning";

	public const string IsDeviceVersionOldPropertyName = "IsDeviceVersionOld";

	public const string IsSDCardPresentPropertyName = "IsSDCardPresent";

	public const string IsRecoveryModePropertyName = "IsRecoveryMode";

	public const string RunningPropertyName = "Running";

	public const string ConfirmedRunningPropertyName = "ConfirmedRunning";

	public const string IsDeployingPropertyName = "IsDeploying";

	public const string OscilloscopeModeRunningPropertyName = "OscilloscopeModeRunning";

	public const string RuntimeTypePropertyName = "RuntimeType";

	public const string IsFirmwareUpdatingPropertyName = "IsFirmwareUpdating";

	public const string HighRateDatalogSessionRunningPropertyName = "HighRateDatalogSessionRunning";

	public const string IsDataloggerConfiguredPropertyName = "IsDataloggerConfigured";

	public const string RunPendingPropertyName = "RunPending";

	public const string LockUIPropertyName = "LockUI";

	public const string DatalogIsActiveDocumentPropertyName = "DatalogIsActiveDocument";

	public const string FirmWareVersionRegExp = "V([0-9]*)\\.([0-9]*)([A-Z]?)";

	private const string MinimumVersionString = "0.0.0";

	private const double MinimumVersion = 0.0;

	public const string RunningVIDocumentPropertyName = "RunningVIDocument";

	private ObservableCollection<DeviceDescription> _availableDevices;

	private float _batteryLevel;

	private bool _isBluetoothScanRunning;

	private DeviceDescription _defaultBrick;

	private AvailableDeviceInfo _defaultPBrick;

	private AvailableDeviceInfo _defaultNxtBrick;

	private IList<DeviceFileFolderInfo> _files;

	private string _firmwareVersion;

	private int _flashFreeKb;

	private int _flashTotalKb;

	private int _sdFreeKb;

	private int _sdTotalKb;

	private bool _isHWPageLarge;

	private bool _isPConfVisible;

	private Queue<Tuple<ClientRequest, EventHandler<RequestCompletedEventArgs>>> _pendingRequests = new Queue<Tuple<ClientRequest, EventHandler<RequestCompletedEventArgs>>>();

	private string _probeIdentifier;

	private SymbolInfo _probeSymbolInfo;

	private bool _readProbeInProgress;

	private bool _readExHighlightInProgress;

	private DispatcherTimer _brickPollTimer;

	private string _probeSymbol = string.Empty;

	private string _probeValue = "----";

	private IEnumerable<ExHighlightInfo> _executionHighlightInfo;

	private ExecutionHighlighting _execHighlighting;

	private string _recognizedSpeech;

	private bool _running;

	private UpdateDataLogValue _theDataLogDelegate;

	private FailedDatalogSession _failedDatalogSessionDelegate;

	private ParseImportedDatalogFile _parseImportedDatalogFileDelgate;

	private HighRateDatalogSessionInfo _highRateDatalogSessionInfo;

	private float _updateFirmwarePercent;

	private float _erasingMemoryPercent;

	private bool _isFirmwareUpdating;

	private bool _isRecoveryMode;

	private bool _isSDCardPresent;

	private bool _isProbesAndExecutionHighlightingEnabled;

	private bool _pingRequestCurrentlyOutstanding;

	private double _currentFirmwareVersion = 1.03;

	private bool _isDeviceVersionOld;

	private RateLimitedOneAtATimeError _usbLowSpeedError = new RateLimitedOneAtATimeError(MessagesWarningsErrors.USBHighSpeedError);

	private RateLimitedOneAtATimeError _connectionTipsError = new RateLimitedOneAtATimeError(FakeEmpire.ConnectionTips);

	private RateLimitedOneAtATimeError _deviceManagerBrickProtocolError = new RateLimitedOneAtATimeError(MessagesWarningsErrors.DeviceManagerBrickProtocolError);

	private DeviceDescription _connectedDevice;

	private bool _confirmedRunning;

	private InteractionBlocker _interactionBlocker = new InteractionBlocker();

	private bool _isDeploying;

	private bool _oscilloscopeModeRunning;

	private bool _highRateDataLogSessionRunning;

	private bool _isDataloggerConfigured;

	private bool _runPending;

	private bool _datalogIsActiveDocument;

	private string _allowedCharacters = "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789_";

	private string _appNamefilter = "[^a-zA-Z0-9_]";

	private int _appNameMaxLength = 28;

	private DateTime _startDownloadDateTime;

	private bool _firmwareUpdaterShowing;

	private List<OscilloscopePortConfigInfo> _portSensorPairs;

	private double _oscilloscopeModeSamplingRate = 0.2;

	private double _oscilloscopeModeSampleCounter;

	private VIDocument _runningVIDocument;

	internal Dictionary<string, string> ExecutionVIPathToBrickPath = new Dictionary<string, string>();

	private bool _disposed;

	[Import]
	public ITopLevelProjectProvider TopLevelProjectProvider { get; set; }

	[Import]
	public IIsProjectNameValid IsProjectNameValid { get; set; }

	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }

	public IDocumentManager DocumentManager => TopLevelProjectProvider.GetActiveX3ProjectInstanceExportedValue<IDocumentManager>();

	public ObservableCollection<DeviceDescription> AvailableDevices
	{
		get
		{
			return _availableDevices;
		}
		private set
		{
			_availableDevices = value;
			NotifyPropertyChanged("AvailableDevices");
		}
	}

	public float BatteryLevel
	{
		get
		{
			return _batteryLevel;
		}
		set
		{
			if (value != _batteryLevel)
			{
				_batteryLevel = value;
				NotifyPropertyChanged("BatteryLevel");
			}
		}
	}

	public bool IsBluetoothScanRunning
	{
		get
		{
			return _isBluetoothScanRunning;
		}
		set
		{
			if (value != _isBluetoothScanRunning)
			{
				_isBluetoothScanRunning = value;
				NotifyPropertyChanged("IsBluetoothScanRunning");
			}
		}
	}

	public bool IsDeviceVersionOld
	{
		get
		{
			return _isDeviceVersionOld;
		}
		set
		{
			if (value != _isDeviceVersionOld)
			{
				_isDeviceVersionOld = value;
				NotifyPropertyChanged("IsDeviceVersionOld");
			}
		}
	}

	[Import]
	public IBrickServerClient BrickServerClient { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public DeviceDescription ConnectedDevice
	{
		get
		{
			return _connectedDevice;
		}
		private set
		{
			_connectedDevice = value;
			NotifyPropertyChanged("RuntimeType");
		}
	}

	public string AvailableTransports => ConnectedDevice.AvailableTransports;

	public string ConnectedTransport => ConnectedDevice.ConnectedTransport;

	public int FlashTotalKb
	{
		get
		{
			return _flashTotalKb;
		}
		set
		{
			if (_flashTotalKb != value)
			{
				_flashTotalKb = value;
			}
		}
	}

	public int SDTotalKb
	{
		get
		{
			return _sdTotalKb;
		}
		set
		{
			if (_sdTotalKb != value)
			{
				_sdTotalKb = value;
			}
		}
	}

	public int FlashFreeKb
	{
		get
		{
			return _flashFreeKb;
		}
		set
		{
			if (value != _flashFreeKb)
			{
				_flashFreeKb = value;
			}
		}
	}

	public int SDFreeKb
	{
		get
		{
			return _sdFreeKb;
		}
		set
		{
			if (value != _sdFreeKb)
			{
				_sdFreeKb = value;
			}
		}
	}

	public string FirmwareVersion
	{
		get
		{
			return _firmwareVersion;
		}
		set
		{
			if (value != _firmwareVersion)
			{
				_firmwareVersion = value;
				NotifyPropertyChanged("FirmwareVersion");
			}
		}
	}

	public bool IsSDCardPresent
	{
		get
		{
			return _isSDCardPresent;
		}
		set
		{
			if (value != _isSDCardPresent)
			{
				_isSDCardPresent = value;
				NotifyPropertyChanged("IsSDCardPresent");
			}
		}
	}

	public bool IsRecoveryMode
	{
		get
		{
			return _isRecoveryMode;
		}
		set
		{
			if (value != _isRecoveryMode)
			{
				_isRecoveryMode = value;
				NotifyPropertyChanged("IsRecoveryMode");
			}
		}
	}

	public IList<DeviceFileFolderInfo> Files
	{
		get
		{
			return _files;
		}
		private set
		{
			_files = value;
			NotifyPropertyChanged("Files");
		}
	}

	public bool IsPConfVisible
	{
		get
		{
			return _isPConfVisible;
		}
		set
		{
			if (value != _isPConfVisible)
			{
				_isPConfVisible = value;
			}
		}
	}

	public bool IsHWPageLarge
	{
		get
		{
			return _isHWPageLarge;
		}
		set
		{
			if (value != _isHWPageLarge)
			{
				_isHWPageLarge = value;
			}
		}
	}

	public bool IsDeviceSelected
	{
		get
		{
			DeviceDescription deviceDescription = AvailableDevices.Find((DeviceDescription d) => d.SerialNumber == ConnectedDevice.SerialNumber);
			if (deviceDescription != null)
			{
				return true;
			}
			return false;
		}
	}

	public string Name
	{
		get
		{
			return ConnectedDevice.Name;
		}
		private set
		{
			if (value != ConnectedDevice.Name)
			{
				ConnectedDevice.Name = value;
				NotifyPropertyChanged("Name");
			}
		}
	}

	[Import]
	public PortClaimerModel PortConfigurator { get; set; }

	public string ProbeSymbol
	{
		get
		{
			return _probeSymbol;
		}
		set
		{
			_probeSymbol = value;
			_probeSymbolInfo = GetSymbolInfo(_probeSymbol);
			NotifyPropertyChanged("ProbeSymbol");
		}
	}

	public string ProbeValue
	{
		get
		{
			return _probeValue;
		}
		set
		{
			if (_probeValue != value)
			{
				_probeValue = value;
				NotifyPropertyChanged("ProbeValue");
			}
		}
	}

	public IEnumerable<ExHighlightInfo> ExecutionHighlightInfo
	{
		get
		{
			return _executionHighlightInfo;
		}
		set
		{
			_executionHighlightInfo = value;
			NotifyPropertyChanged("ExecutionHighlightInfo");
		}
	}

	public string RecognizedSpeech
	{
		get
		{
			return _recognizedSpeech;
		}
		set
		{
			_recognizedSpeech = value;
			NotifyPropertyChanged("RecognizedSpeech");
		}
	}

	public bool Running
	{
		get
		{
			return _running;
		}
		set
		{
			if (_running != value)
			{
				_running = value;
				if (value)
				{
					_isProbesAndExecutionHighlightingEnabled = true;
				}
				else
				{
					_isProbesAndExecutionHighlightingEnabled = false;
				}
				NotifyPropertyChanged("Running");
				NotifyPropertyChanged("LockUI");
			}
		}
	}

	public bool ConfirmedRunning
	{
		get
		{
			return _confirmedRunning;
		}
		set
		{
			if (value != _confirmedRunning)
			{
				_confirmedRunning = value;
				NotifyPropertyChanged("ConfirmedRunning");
			}
		}
	}

	public bool IsDeploying
	{
		get
		{
			return _isDeploying;
		}
		set
		{
			if (value != _isDeploying)
			{
				if (value)
				{
					_interactionBlocker.StartBlocking();
				}
				else
				{
					_interactionBlocker.StopBlocking();
				}
				_isDeploying = value;
				NotifyPropertyChanged("IsDeploying");
			}
		}
	}

	public bool OscilloscopeModeRunning
	{
		get
		{
			return _oscilloscopeModeRunning;
		}
		set
		{
			if (value != _oscilloscopeModeRunning)
			{
				_oscilloscopeModeRunning = value;
				NotifyPropertyChanged("OscilloscopeModeRunning");
			}
		}
	}

	public string RuntimeType => ConnectedDevice.RuntimeType;

	public ShowBluetoothPairDialog ShowBluetoothPairDialog { get; set; }

	public string UserSelectedStartBlock { get; set; }

	public float UpdateFirmwarePercent
	{
		get
		{
			return _updateFirmwarePercent;
		}
		set
		{
			if (value != _updateFirmwarePercent)
			{
				_updateFirmwarePercent = value;
				NotifyPropertyChanged("UpdateFirmwarePercent");
			}
		}
	}

	public bool IsFirmwareUpdating
	{
		get
		{
			return _isFirmwareUpdating;
		}
		set
		{
			if (value != _isFirmwareUpdating)
			{
				_isFirmwareUpdating = value;
				NotifyPropertyChanged("IsFirmwareUpdating");
			}
		}
	}

	public float ErasingMemoryPercent
	{
		get
		{
			return _erasingMemoryPercent;
		}
		set
		{
			if (value != _erasingMemoryPercent)
			{
				_erasingMemoryPercent = value;
				NotifyPropertyChanged("ErasingMemoryPercent");
			}
		}
	}

	public bool HighRateDatalogSessionRunning
	{
		get
		{
			return _highRateDataLogSessionRunning;
		}
		set
		{
			_highRateDataLogSessionRunning = value;
			NotifyPropertyChanged("HighRateDatalogSessionRunning");
		}
	}

	public bool IsDataloggerConfigured
	{
		get
		{
			return _isDataloggerConfigured;
		}
		set
		{
			_isDataloggerConfigured = value;
			NotifyPropertyChanged("IsDataloggerConfigured");
		}
	}

	public bool RunPending
	{
		get
		{
			return _runPending;
		}
		set
		{
			if (value != _runPending)
			{
				_runPending = value;
				NotifyPropertyChanged("RunPending");
				NotifyPropertyChanged("LockUI");
			}
		}
	}

	public bool LockUI
	{
		get
		{
			if (!RunPending)
			{
				return Running;
			}
			return true;
		}
	}

	public bool DatalogIsActiveDocument
	{
		get
		{
			return _datalogIsActiveDocument;
		}
		set
		{
			if (value != _datalogIsActiveDocument)
			{
				_datalogIsActiveDocument = value;
				NotifyPropertyChanged("DatalogIsActiveDocument");
			}
		}
	}

	public bool FirmwareUpdaterShowing
	{
		get
		{
			return _firmwareUpdaterShowing;
		}
		set
		{
			_firmwareUpdaterShowing = value;
		}
	}

	public IProvideProjectDeploymentInfo ProjectDeploymentInfo => TopLevelProjectProvider.GetActiveX3ProjectInstanceExportedValue<IProvideProjectDeploymentInfo>();

	public VIDocument RunningVIDocument
	{
		get
		{
			return _runningVIDocument;
		}
		set
		{
			if (value != _runningVIDocument)
			{
				_runningVIDocument = value;
				NotifyPropertyChanged("RunningVIDocument");
			}
		}
	}

	public event EventHandler<TargetStatusChangedEventArgs> OnTargetStatusChanged;

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnImportsSatisfied()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		_recognizedSpeech = "None";
		_isProbesAndExecutionHighlightingEnabled = false;
		_brickPollTimer = new DispatcherTimer();
		_brickPollTimer.Tick += BrickPollTimer_Tick;
		_brickPollTimer.Interval = new TimeSpan(0, 0, 0, 0, 50);
		_brickPollTimer.Start();
		_execHighlighting = new ExecutionHighlighting();
		UserSelectedStartBlock = null;
		_availableDevices = new ObservableCollection<DeviceDescription>();
		_defaultPBrick = MakeDefaultFakePBR();
		_defaultNxtBrick = MakeDefaultFakeNXT();
		_defaultBrick = new DeviceDescription();
		if (ConfigTokens.DefaultBrickType == "NXT")
		{
			_defaultBrick.Update(_defaultNxtBrick);
		}
		else
		{
			_defaultBrick.Update(_defaultPBrick);
		}
		ParseLatestFirmwareVersion();
		ConnectDevice(_defaultBrick, string.Empty, null);
		PropertyChangedEventManager.AddListener(PortConfigurator, this, string.Empty);
		ScanForAvailableDevices(searchBluetooth: false);
	}

	private void BrickPollTimer_Tick(object sender, EventArgs e)
	{
		if (!_pingRequestCurrentlyOutstanding)
		{
			_pingRequestCurrentlyOutstanding = true;
			IssueQueuedRequest(new PingRequest(), PingRequestCompletedEventHandler);
		}
		if (!_isProbesAndExecutionHighlightingEnabled || !ConfirmedRunning)
		{
			return;
		}
		if (_probeSymbolInfo != null && !_readProbeInProgress)
		{
			if (_probeSymbolInfo.Offset == -1)
			{
				ProbeValue = BytesToString(_probeSymbolInfo.DefaultValue, _probeSymbolInfo.TargetDataType);
			}
			else
			{
				_readProbeInProgress = true;
				bool isHandle = _probeSymbolInfo.TargetDataType.IsArray || _probeSymbolInfo.TargetDataType.TypeCode == TypeCode.String;
				ReadTargetMemory(_probeSymbolInfo.Segment, _probeSymbolInfo.Offset, ByteCountForData(_probeSymbolInfo.TargetDataType), isHandle, OnProbeReadCompletedEventHandler);
			}
		}
		if (_execHighlighting.MemoryLength > 0 && !_readExHighlightInProgress && !ConfigTokens.DisableExecutionHighlighting)
		{
			_readExHighlightInProgress = true;
			ReadTargetMemory(0, _execHighlighting.MemoryOffset, _execHighlighting.MemoryLength, isHandle: false, OnExHighlightReadCompletedEventHandler);
		}
	}

	private int ByteCountForData(IDataType theType)
	{
		return theType.TypeCode switch
		{
			TypeCode.Double => 4, 
			TypeCode.Single => 4, 
			TypeCode.UInt32 => 4, 
			TypeCode.Int32 => 4, 
			TypeCode.UInt16 => 2, 
			TypeCode.Int16 => 2, 
			TypeCode.SByte => 1, 
			TypeCode.Byte => 1, 
			TypeCode.String => 22, 
			TypeCode.Object => 20, 
			TypeCode.Boolean => 1, 
			_ => 1, 
		};
	}

	private string BytesToString(byte[] data, IDataType theType)
	{
		string result = string.Empty;
		try
		{
			switch (theType.TypeCode)
			{
			case TypeCode.Single:
			case TypeCode.Double:
			{
				float f = BitConverter.ToSingle(data, 0);
				result = ((!float.IsNaN(f)) ? f.ToString("0.####", CultureInfo.InvariantCulture) : "----");
				break;
			}
			case TypeCode.Int32:
				result = BitConverter.ToInt32(data, 0).ToString(CultureInfo.InvariantCulture);
				break;
			case TypeCode.Int16:
				result = BitConverter.ToInt16(data, 0).ToString(CultureInfo.InvariantCulture);
				break;
			case TypeCode.UInt16:
				result = BitConverter.ToUInt16(data, 0).ToString(CultureInfo.InvariantCulture);
				break;
			case TypeCode.Byte:
				result = data[0].ToString(CultureInfo.InvariantCulture);
				break;
			case TypeCode.Boolean:
				result = ((data[0] != 0) ? "True" : "False");
				break;
			case TypeCode.String:
				result = Encoding.UTF8.GetString(data, 0, data.Count());
				break;
			default:
				if (theType.IsArray)
				{
					switch (theType.GetElementType().TypeCode)
					{
					case TypeCode.Single:
					case TypeCode.Double:
					{
						float[] array = new float[data.Length / 4];
						Buffer.BlockCopy(data, 0, array, 0, data.Length);
						result = X3Serialization.CreateSerializedArrayStringFromSerializedElements(array.Select((float t) => t.ToString()));
						break;
					}
					case TypeCode.Boolean:
						result = X3Serialization.CreateSerializedArrayStringFromSerializedElements(data.Select((byte t) => (t == 0) ? "False" : "True"));
						break;
					default:
						result = "?";
						break;
					}
				}
				else
				{
					result = "?";
				}
				break;
			}
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	public void ConnectDevice(DeviceDescription theDeviceInfo, string desiredTransport, string passkey)
	{
		if (theDeviceInfo == null)
		{
			RefreshProperties();
			return;
		}
		if (theDeviceInfo.RuntimeType == "EV3:LowSpeed")
		{
			_usbLowSpeedError.Show();
			RefreshProperties();
			return;
		}
		if (theDeviceInfo.TransportState == "Broken")
		{
			_connectionTipsError.Show();
			RefreshProperties();
			return;
		}
		if (ConnectedDevice == null || ConnectedDevice.SerialNumber != theDeviceInfo.SerialNumber)
		{
			DisconnectDevice();
		}
		if (IsFakeDevice(theDeviceInfo))
		{
			ConnectedDevice = theDeviceInfo;
			ConnectedDevice.Connected = true;
			ConnectedDevice.ConnectedTransport = string.Empty;
			PortConfigurator.Initialize(ConnectedDevice.RuntimeType);
			ConfirmedRunning = false;
			FirmwareVersion = null;
			Running = false;
			RefreshProperties();
			return;
		}
		ConnectDeviceRequest connectDeviceRequest = new ConnectDeviceRequest();
		connectDeviceRequest.DeviceID = theDeviceInfo.SerialNumber;
		connectDeviceRequest.DesiredTransport = desiredTransport;
		connectDeviceRequest.BluetoothPasskey = passkey;
		ConnectDeviceRequest request = connectDeviceRequest;
		IssueQueuedRequest(request, (object theSender2, RequestCompletedEventArgs theE2) =>
		{
			if (theE2.Cancelled)
			{
				X3Log.DebugLog.WriteLine("Connection transaction cancelled");
			}
			else
			{
				ConnectDeviceResponse connectDeviceResponse = (ConnectDeviceResponse)theE2.Response;
				switch (connectDeviceResponse.Result)
				{
				default:
					ConnectedDevice = _defaultBrick;
					ConnectedDevice.Connected = true;
					ConnectedDevice.ConnectedTransport = string.Empty;
					theDeviceInfo.ConnectedTransport = string.Empty;
					if (desiredTransport == "BTH")
					{
						_deviceManagerBrickProtocolError.Show();
					}
					else
					{
						_connectionTipsError.Show();
					}
					break;
				case ConnectionResult.Failure:
					ConnectedDevice = _defaultBrick;
					ConnectedDevice.Connected = true;
					ConnectedDevice.ConnectedTransport = string.Empty;
					theDeviceInfo.ConnectedTransport = string.Empty;
					_connectionTipsError.Show();
					break;
				case ConnectionResult.Success:
					ConnectedDevice = theDeviceInfo;
					ConnectedDevice.Connected = true;
					ConnectedDevice.ConnectedTransport = ((ConnectDeviceResponse)theE2.Response).ConnectedTransport;
					FirmwareVersion = ((ConnectDeviceResponse)theE2.Response).FirmwareVersionString;
					CheckFirmwareVersion();
					break;
				case ConnectionResult.PromptForPasskey:
					ShowBluetoothPairDialog(theDeviceInfo.SerialNumber);
					break;
				}
			}
			ConfirmedRunning = false;
			Running = false;
			PortConfigurator.Initialize(ConnectedDevice.RuntimeType);
			RefreshProperties();
		});
	}

	public void Disconnect()
	{
		ConnectDevice(_defaultBrick, string.Empty, null);
	}

	private void DisconnectDevice()
	{
		if (ConnectedDevice != null)
		{
			HighRateDatalogSessionRunning = false;
			ConnectedDevice.Connected = false;
			ConnectedDevice.ConnectedTransport = string.Empty;
			if (!IsFakeDevice(ConnectedDevice))
			{
				StopPollingPingServerRequest(ConnectedDevice.SerialNumber);
				DisconnectDeviceRequest request = new DisconnectDeviceRequest();
				IssueQueuedRequest(request, null);
			}
		}
	}

	public static bool ShouldDeploy(Element element)
	{
		return element.Parent is TargetEnvoy;
	}

	public void DownloadAsApp()
	{
		MessageDialog.ShowStringPrompt(MessagesWarningsErrors.AppDownloadAppNamePrompt, NationalInstruments.X3.Localization.DeviceManager.DownloadButton, (string appName) =>
		{
			ListFiles(FileStorageLocation.Brick, (bool success) =>
			{
				if (success)
				{
					DownloadAppFileNameCheck(appName);
				}
				else
				{
					MessageDialog.ShowError(MessagesWarningsErrors.DownloadAppBrickCommunicationsError);
				}
			});
		}, null, _appNamefilter, string.Format(MessagesWarningsErrors.StringValidationAppName, _allowedCharacters), _appNameMaxLength, MenuStrings.ToolsDownloadAsApp.Replace("_", string.Empty), GeneralDialogs.DownloadAsAppAppNameWatermark, null);
	}

	private void DownloadAppFileNameCheck(string appNameOverride)
	{
		ICompositionHost activeX3ProjectInstanceExportedValue = TopLevelProjectProvider.GetActiveX3ProjectInstanceExportedValue<ICompositionHost>();
		IProvideProjectDeploymentInfo exportedValue = activeX3ProjectInstanceExportedValue.GetExportedValue<IProvideProjectDeploymentInfo>();
		string text = ((appNameOverride != null) ? appNameOverride : exportedValue.DeploymentFolderName) + "/";
		string text2 = "Applications/" + text;
		string text3 = text2 + ((appNameOverride != null) ? appNameOverride : exportedValue.DeploymentFolderName) + ".rbf";
		foreach (DeviceFileFolderInfo file in Files)
		{
			if (!(file.Name == text3))
			{
				continue;
			}
			if (file.ReadOnly)
			{
				MessageDialog.ShowStringPrompt(MessagesWarningsErrors.AppDownloadNameConflictError, MessagesWarningsErrors.RenameAppButton, (string newName) =>
				{
					DownloadAppFileNameCheck(newName);
				}, null, _appNamefilter, string.Format(MessagesWarningsErrors.StringValidationAppName, _allowedCharacters), _appNameMaxLength, MenuStrings.ToolsDownloadAsApp.Replace("_", string.Empty), GeneralDialogs.DownloadAsAppAppNameWatermark, DialogType.Error);
				return;
			}
			MessageDialog.ShowWarning(MessagesWarningsErrors.AppDownloadNameConflictWarning, GeneralEditor.OverwriteButton, () =>
			{
				DownloadCore(DeploymentType.Application, appNameOverride);
			}, MessagesWarningsErrors.RenameAppButton, () =>
			{
				MessageDialog.ShowStringPrompt(MessagesWarningsErrors.AppDownloadAppNamePrompt, MessagesWarningsErrors.RenameAppButton, (string newName) =>
				{
					DownloadAppFileNameCheck(newName);
				}, null, _appNamefilter, string.Format(MessagesWarningsErrors.StringValidationAppName, _allowedCharacters), _appNameMaxLength, MenuStrings.ToolsDownloadAsApp.Replace("_", string.Empty), GeneralDialogs.DownloadAsAppAppNameWatermark, null);
			}, GeneralEditor.CancelButton, null, null);
			return;
		}
		DownloadCore(DeploymentType.Application, appNameOverride);
	}

	public void DownloadAndRunButtonPressed()
	{
		DownloadCore(DeploymentType.DownloadAndRun);
	}

	public void DownloadButtonPressed()
	{
		DownloadCore(DeploymentType.Download);
	}

	public void RunSelectedButtonPressed()
	{
		DownloadCore(DeploymentType.RunSelected);
	}

	private void DownloadCore(DeploymentType deployment)
	{
		DownloadCore(deployment, null);
	}

	private void DownloadCore(DeploymentType deployment, string newAppName)
	{
		_startDownloadDateTime = DateTime.Now;
		if (!IsDeviceSelected && !OperatingSystem.IsBrowser())
		{
			RunPending = false;
		}
		else
		{
			if (IsDeploying)
			{
				return;
			}
			ICompositionHost activeX3ProjectInstanceExportedValue = TopLevelProjectProvider.GetActiveX3ProjectInstanceExportedValue<ICompositionHost>();
			if (IsProjectNameValid.IsProjectNameValid(activeX3ProjectInstanceExportedValue))
			{
				X3Deployment x3Deployment = new X3Deployment(activeX3ProjectInstanceExportedValue, deployment, newAppName);
				if (ConfirmedRunning)
				{
					IssueQueuedRequest(new StopProgramRequest(), (object theSender, RequestCompletedEventArgs e) =>
					{
						x3Deployment.StartDownload();
					});
				}
				else
				{
					x3Deployment.StartDownload();
				}
			}
			else
			{
				RunPending = false;
			}
		}
	}

	internal void RunExecutionVI(IExecutionVI executionVI)
	{
		_ = DateTime.Now;
		executionVI.StartRun(null);
	}

	public void UploadFile(FileStorageLocation storageLocation, string fileName, bool saveToDisk, UploadSuccessAction successAction)
	{
		UploadFileFromDeviceRequest uploadFileFromDeviceRequest = new UploadFileFromDeviceRequest();
		uploadFileFromDeviceRequest.FileName = fileName;
		uploadFileFromDeviceRequest.StorageLocation = storageLocation;
		UploadFileFromDeviceRequest request = uploadFileFromDeviceRequest;
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs e) =>
		{
			UploadFileFromDeviceResponse response = (UploadFileFromDeviceResponse)e.Response;
			if (e.Error == null && !e.Cancelled && !response.Error)
			{
				if (!saveToDisk)
				{
					successAction(brickSuccess: true, true, response.Data);
				}
				else
				{
					X3SaveFileDialog sfd = new X3SaveFileDialog(Client);
					string[] array = fileName.Split(new char[1] { '/' });
					sfd.DefaultFileName = array[^1];
					sfd.ShowDialog((bool result) =>
					{
						if (result)
						{
							try
							{
								Stream stream = sfd.OpenFile();
								BinaryWriter binaryWriter = new BinaryWriter(stream);
								binaryWriter.Write(response.Data);
								binaryWriter.Close();
								stream.Close();
								successAction(brickSuccess: true, true, null);
								return;
							}
							catch
							{
								successAction(brickSuccess: true, false, null);
								return;
							}
						}
						successAction(brickSuccess: true, true, null);
					});
				}
			}
			else
			{
				successAction(brickSuccess: false, null, null);
			}
		});
	}

	public void CopyFile(FileStorageLocation sourceStorageLocation, string sourcePath, FileStorageLocation destinationStorageLocation, string destinationPath, SuccessAction successAction)
	{
		CopyFileOnBrickRequest copyFileOnBrickRequest = new CopyFileOnBrickRequest();
		copyFileOnBrickRequest.SourceStorageLocation = sourceStorageLocation;
		copyFileOnBrickRequest.SourcePath = sourcePath;
		copyFileOnBrickRequest.DestinationStorageLocation = destinationStorageLocation;
		copyFileOnBrickRequest.DestinationPath = destinationPath;
		CopyFileOnBrickRequest request = copyFileOnBrickRequest;
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs e) =>
		{
			if (e.Error == null && !e.Cancelled)
			{
				successAction(brickSuccess: true);
			}
			else
			{
				successAction(brickSuccess: false);
			}
		});
	}

	public void DeleteFileOrFolder(FileStorageLocation storageLocation, string path, SuccessAction successAction)
	{
		DeleteFileFromBrickRequest deleteFileFromBrickRequest = new DeleteFileFromBrickRequest();
		deleteFileFromBrickRequest.StorageLocation = storageLocation;
		deleteFileFromBrickRequest.FilePath = path;
		DeleteFileFromBrickRequest request = deleteFileFromBrickRequest;
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs e) =>
		{
			if (e.Error == null && !e.Cancelled && !((DeleteFileFromBrickResponse)e.Response).Error)
			{
				successAction(brickSuccess: true);
			}
			else
			{
				successAction(brickSuccess: false);
			}
		});
	}

	public void ImportDatalogFile(FileStorageLocation storageLocation, string fileName, ParseImportedDatalogFile parseImportedDatalogFileDelegate, ImportSuccessAction successAction)
	{
		UploadFileFromDeviceRequest uploadFileFromDeviceRequest = new UploadFileFromDeviceRequest();
		uploadFileFromDeviceRequest.StorageLocation = storageLocation;
		uploadFileFromDeviceRequest.FileName = fileName;
		UploadFileFromDeviceRequest request = uploadFileFromDeviceRequest;
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs e) =>
		{
			if (e.Error == null && !e.Cancelled)
			{
				UploadFileFromDeviceResponse uploadFileFromDeviceResponse = (UploadFileFromDeviceResponse)e.Response;
				if (!uploadFileFromDeviceResponse.Error)
				{
					try
					{
						parseImportedDatalogFileDelegate(uploadFileFromDeviceResponse.Data);
						successAction(brickSuccess: true, true);
						return;
					}
					catch (Exception)
					{
						successAction(brickSuccess: true, false);
						return;
					}
				}
				successAction(brickSuccess: false, null);
			}
			else
			{
				successAction(brickSuccess: false, null);
			}
		});
	}

	public string MostRecentFirmwareFile()
	{
		return MostRecentFile(Client.AbsolutizePath(Pseudopaths.FirmwareDirectory), ".bin", ConfigTokens.EducationVersion ? "E" : "H");
	}

	private void ParseLatestFirmwareVersion()
	{
		string market = (ConfigTokens.EducationVersion ? "E" : "H");
		string version = "0.0.0";
		string seekExt = ".bin";
		double parsedVersion = 0.0;
		string filePath = MostRecentFile(Client.AbsolutizePath(Pseudopaths.FirmwareDirectory), ".bin", ConfigTokens.EducationVersion ? "E" : "H");
		if (ParseVersionFromFilePath(filePath, seekExt, ref version, ref market, ref parsedVersion))
		{
			_currentFirmwareVersion = parsedVersion;
		}
	}

	private void CheckFirmwareVersion()
	{
		if (ConfigTokens.DisableFirmwareUpdateCheck)
		{
			return;
		}
		double result = 0.0;
		double num = 0.0;
		bool flag = false;
		_ = MessagesWarningsErrors.FirmwarePleaseUpdateMessage;
		IsDeviceVersionOld = false;
		if (FirmwareVersion != null)
		{
			if (RuntimeType == "NXT")
			{
				num = 1.31;
				X3Serialization.TryParseDouble(FirmwareVersion, out result);
				flag = false;
			}
			else
			{
				string version = string.Empty;
				string market = string.Empty;
				double parsedVersion = 0.0;
				num = _currentFirmwareVersion;
				if (ParseVersionFromString(FirmwareVersion, ref version, ref market, ref parsedVersion))
				{
					flag = ConfigTokens.EducationVersion && market != "E";
					result = parsedVersion;
				}
			}
		}
		if (result < num)
		{
			IsDeviceVersionOld = true;
		}
	}

	public static string MostRecentFile(string directory, string seekExtension, string seekMarket)
	{
		string result = string.Empty;
		double num = 0.0;
		if (directory != null && Directory.Exists(directory))
		{
			foreach (string item in Directory.EnumerateFiles(directory))
			{
				string version = string.Empty;
				string market = string.Empty;
				double parsedVersion = 0.0;
				if (ParseVersionFromFilePath(item, seekExtension, ref version, ref market, ref parsedVersion) && market == seekMarket && parsedVersion > num)
				{
					result = item;
					num = parsedVersion;
				}
			}
		}
		return result;
	}

	public static bool ParseVersionFromFilePath(string filePath, string seekExt, ref string version, ref string market, ref double parsedVersion)
	{
		bool result = false;
		version = "0.0.0";
		if (Path.GetExtension(filePath) == seekExt)
		{
			result = ParseVersionFromString(Path.GetFileNameWithoutExtension(filePath), ref version, ref market, ref parsedVersion);
		}
		return result;
	}

	public static bool ParseVersionFromString(string versionstring, ref string version, ref string market, ref double parsedVersion)
	{
		Match match = Regex.Match(versionstring, "V([0-9]*)\\.([0-9]*)([A-Z]?)");
		bool result = false;
		if (match.Success)
		{
			result = true;
			market = match.Groups[3].Value;
			version = match.Groups[1].Value + "." + match.Groups[2].Value;
			parsedVersion = 0.0;
			if (!X3Serialization.TryParseDouble(version, out parsedVersion) || !X3Serialization.TryParseInt16(match.Groups[2].Value, out var result2))
			{
				result = false;
				result2 = 0;
			}
			version = match.Groups[1].Value + "." + result2;
		}
		return result;
	}

	public bool CanUpdateFirmware()
	{
		return !LockUI;
	}

	public void RestartBrickIntoFirmwareUpdateMode()
	{
		UpdateFirmwareRequest updateFirmwareRequest = new UpdateFirmwareRequest();
		updateFirmwareRequest.FileName = null;
		updateFirmwareRequest.Abort = false;
		UpdateFirmwareRequest request = updateFirmwareRequest;
		ErasingMemoryPercent = 0f;
		UpdateFirmwarePercent = 0f;
		IsFirmwareUpdating = true;
		IssueQueuedRequest(request, null);
	}

	public void UpdateFirmware(string fileName)
	{
		UpdateFirmwareRequest updateFirmwareRequest = new UpdateFirmwareRequest();
		updateFirmwareRequest.FileName = fileName;
		updateFirmwareRequest.Abort = false;
		UpdateFirmwareRequest request = updateFirmwareRequest;
		ErasingMemoryPercent = 0f;
		UpdateFirmwarePercent = 0f;
		IsFirmwareUpdating = true;
		IssueQueuedRequest(request, null);
	}

	public void AbortUpdateFirmware()
	{
		UpdateFirmwareRequest updateFirmwareRequest = new UpdateFirmwareRequest();
		updateFirmwareRequest.Abort = true;
		UpdateFirmwareRequest request = updateFirmwareRequest;
		IsFirmwareUpdating = false;
		IssueQueuedRequest(request, null);
	}

	public void DownloadFile(FileStorageLocation? storageLocation, string filePath, byte[] data, SuccessAction successAction)
	{
		DownloadFileToDeviceRequest downloadFileToDeviceRequest = new DownloadFileToDeviceRequest();
		downloadFileToDeviceRequest.FilePath = filePath;
		downloadFileToDeviceRequest.Data = data;
		downloadFileToDeviceRequest.StorageLocation = storageLocation;
		downloadFileToDeviceRequest.Overwrite = true;
		DownloadFileToDeviceRequest request = downloadFileToDeviceRequest;
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs e) =>
		{
			if (e.Error == null && !e.Cancelled && !((DownloadFileToDeviceResponse)e.Response).Error)
			{
				successAction(brickSuccess: true);
			}
			else
			{
				successAction(brickSuccess: false);
			}
		});
	}

	public void DownloadFile(string filePath, byte[] data)
	{
		DownloadFileToDeviceRequest downloadFileToDeviceRequest = new DownloadFileToDeviceRequest();
		downloadFileToDeviceRequest.FilePath = filePath;
		downloadFileToDeviceRequest.Data = data;
		downloadFileToDeviceRequest.Overwrite = true;
		DownloadFileToDeviceRequest request = downloadFileToDeviceRequest;
		IssueQueuedRequest(request, (object theSender, RequestCompletedEventArgs e) =>
		{
			DownloadFileToDeviceResponse downloadFileToDeviceResponse = (DownloadFileToDeviceResponse)e.Response;
			if (e.Error != null || e.Cancelled || downloadFileToDeviceResponse.Error)
			{
				MessageDialog.ShowError(string.Format(CultureInfo.InvariantCulture, MessagesWarningsErrors.DeployFileError, new object[1] { filePath }));
			}
		});
	}

	public void EnableProbePolling(string identifier)
	{
		if (identifier != _probeIdentifier)
		{
			_probeIdentifier = identifier;
			ProbeValue = string.Empty;
		}
		_probeSymbolInfo = GetSymbolInfo(identifier);
	}

	public SymbolInfo GetSymbolInfo(string identifier)
	{
		SymbolInfo value = null;
		ExecutionAndDebugVI executionAndDebugVI = null;
		VIDocument runningVIDocument = RunningVIDocument;
		if (runningVIDocument != null && runningVIDocument.CompilerService != null)
		{
			executionAndDebugVI = runningVIDocument.CompilerService.ExecutionVI as ExecutionAndDebugVI;
		}
		if (executionAndDebugVI != null && !string.IsNullOrEmpty(identifier) && executionAndDebugVI.DeployedPackage != null)
		{
			executionAndDebugVI.DeployedPackage.Package?.SymbolOffsets?.TryGetValue(identifier, out value);
		}
		return value;
	}

	private void StartExecutionHighlight()
	{
		if (RunningVIDocument != null)
		{
			IExecutionVI executionVI = RunningVIDocument.CompilerService.ExecutionVI;
			_execHighlighting.SetupExHighlightSymbols(executionVI);
			ExecutionHighlightInfo = _execHighlighting.HighlightInfo.Values;
		}
	}

	private List<int> SelectStartBlockOffsets()
	{
		List<int> list = new List<int>();
		IExecutionVI executionVI = ((RunningVIDocument != null) ? RunningVIDocument.CompilerService.ExecutionVI : null);
		if (executionVI != null && UserSelectedStartBlock != null)
		{
			ExecutionAndDebugVI executionAndDebugVI = executionVI as ExecutionAndDebugVI;
			BuiltPackage package = executionAndDebugVI.DeployedPackage.Package;
			Dictionary<string, SymbolInfo> symbolOffsets = package.SymbolOffsets;
			foreach (KeyValuePair<string, SymbolInfo> item in symbolOffsets)
			{
				if (item.Key.StartsWith("StartBlock:" + RunningVIDocument.FileName + ":") && item.Key != UserSelectedStartBlock)
				{
					list.Add(item.Value.Offset);
				}
			}
		}
		UserSelectedStartBlock = null;
		return list;
	}

	public void InvokeOnTargetStatusChanged(TargetStatusChangedEventArgs e)
	{
		OnTargetStatusChanged?.Invoke(this, e);
	}

	public static bool IsFakeDevice(DeviceDescription deviceInfo)
	{
		if (deviceInfo.SerialNumber == "{A003A9CE-8907-4D02-A550-24A06F7411E2}" || deviceInfo.SerialNumber == "{9BBCE26C-8AF6-4544-97F7-7972CCFA4ADC}")
		{
			return true;
		}
		return false;
	}

	internal void IssueQueuedRequest(ClientRequest request, EventHandler<RequestCompletedEventArgs> handler)
	{
		bool flag = false;
		lock (_pendingRequests)
		{
			_pendingRequests.Enqueue(new Tuple<ClientRequest, EventHandler<RequestCompletedEventArgs>>(request, handler));
			if (_pendingRequests.Count == 1)
			{
				flag = true;
			}
		}
		if (flag)
		{
			ProcessQueuedRequest();
		}
	}

	public void ListFiles(FileStorageLocation storageLocation, SuccessAction successAction)
	{
		List<DeviceFileFolderInfo> fileList = new List<DeviceFileFolderInfo>();
		if (ConnectedDevice.SerialNumber == null || ConnectedDevice.UpdatingFirmware)
		{
			return;
		}
		ListFilesRequest listFilesRequest = new ListFilesRequest();
		listFilesRequest.StorageLocation = storageLocation;
		ListFilesRequest request = listFilesRequest;
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs theE) =>
		{
			if (theE.Cancelled || theE.Error != null)
			{
				successAction(brickSuccess: false);
			}
			else
			{
				ListFilesResponse listFilesResponse = (ListFilesResponse)theE.Response;
				if (listFilesResponse.Error || listFilesResponse.FileList == null)
				{
					successAction(brickSuccess: false);
				}
				else
				{
					foreach (DeviceFileFolderInfo file in listFilesResponse.FileList)
					{
						try
						{
							Path.GetFileName(file.Name);
						}
						catch
						{
							StringBuilder stringBuilder = new StringBuilder();
							string name = file.Name;
							foreach (char c in name)
							{
								int num = c;
								stringBuilder.Append(num + " ");
							}
							X3Log.DebugLog.WriteLine("Brick sent invalid filename to software. Filename: " + file.Name + " Character Values: " + stringBuilder.ToString());
							continue;
						}
						fileList.Add(file);
					}
					Files = fileList;
					successAction(brickSuccess: true);
				}
			}
		});
	}

	public void UpdateStorageInfo(SuccessAction successAction)
	{
		if (ConnectedDevice.SerialNumber == null || ConnectedDevice.UpdatingFirmware)
		{
			return;
		}
		GetStorageInfoRequest request = new GetStorageInfoRequest();
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs theE) =>
		{
			if (theE.Cancelled || theE.Error != null)
			{
				successAction(brickSuccess: false);
			}
			else
			{
				GetStorageInfoResponse getStorageInfoResponse = (GetStorageInfoResponse)theE.Response;
				SDFreeKb = getStorageInfoResponse.SDCardFreeKB;
				SDTotalKb = getStorageInfoResponse.SDCardTotalKB;
				FlashFreeKb = getStorageInfoResponse.FlashFreeKB;
				FlashTotalKb = getStorageInfoResponse.FlashTotalKB;
				successAction(brickSuccess: true);
			}
		});
	}

	private AvailableDeviceInfo MakeDefaultFakeNXT()
	{
		AvailableDeviceInfo availableDeviceInfo = new AvailableDeviceInfo();
		availableDeviceInfo.PhysicalBrickType = "NXT";
		availableDeviceInfo.AvailableTransports = "USB";
		availableDeviceInfo.RuntimeType = "NXT";
		availableDeviceInfo.Name = "FakeNXT";
		availableDeviceInfo.ResourceId = "{9BBCE26C-8AF6-4544-97F7-7972CCFA4ADC}";
		availableDeviceInfo.SerialNumber = "{9BBCE26C-8AF6-4544-97F7-7972CCFA4ADC}";
		return availableDeviceInfo;
	}

	private AvailableDeviceInfo MakeDefaultFakePBR()
	{
		AvailableDeviceInfo availableDeviceInfo = new AvailableDeviceInfo();
		availableDeviceInfo.PhysicalBrickType = "PBR";
		availableDeviceInfo.AvailableTransports = "USB";
		availableDeviceInfo.RuntimeType = "PBR";
		availableDeviceInfo.Name = "FakePBrick";
		availableDeviceInfo.ResourceId = "{A003A9CE-8907-4D02-A550-24A06F7411E2}";
		availableDeviceInfo.SerialNumber = "{A003A9CE-8907-4D02-A550-24A06F7411E2}";
		return availableDeviceInfo;
	}

	private void OnProbeReadCompletedEventHandler(object sender, ReadCompletedEventArgs e)
	{
		if (_probeSymbolInfo != null && e.Buffer != null && e.Buffer.Any())
		{
			ProbeValue = BytesToString(e.Buffer, _probeSymbolInfo.TargetDataType);
		}
		_readProbeInProgress = false;
	}

	private void OnExHighlightReadCompletedEventHandler(object sender, ReadCompletedEventArgs e)
	{
		if (ConfirmedRunning)
		{
			_execHighlighting.ProcessUpdate(e.Buffer);
			ExecutionHighlightInfo = _execHighlighting.HighlightInfo.Values;
		}
		_readExHighlightInProgress = false;
	}

	public void PingRequestCompletedEventHandler(object sender, RequestCompletedEventArgs e)
	{
		_pingRequestCurrentlyOutstanding = false;
		if (e.Error == null && !e.Cancelled)
		{
			foreach (BrickServerResponse item in ((PingResponse)e.Response).ResponseBuffer)
			{
				if ((object)item.GetType() == typeof(DataLogSessionDataResponse))
				{
					if (_theDataLogDelegate != null)
					{
						_theDataLogDelegate(((DataLogSessionDataResponse)item).Data);
					}
				}
				else if ((object)item.GetType() == typeof(StopDataLogSessionResponse))
				{
					if (_theDataLogDelegate != null)
					{
						_theDataLogDelegate(null);
					}
				}
				else if ((object)item.GetType() == typeof(DeviceListUpdateResponse))
				{
					DeviceListUpdateResponse deviceListUpdateResponse = (DeviceListUpdateResponse)item;
					if (deviceListUpdateResponse.DeviceListChanged)
					{
						ScanForAvailableDevices(searchBluetooth: false);
					}
				}
				else if ((object)item.GetType() == typeof(SpeechRecognizedResponse))
				{
					RecognizedSpeech = ((SpeechRecognizedResponse)item).Utterance;
				}
				else if ((object)item.GetType() == typeof(DetectedHardwareResponse))
				{
					UpdateHardware(((DetectedHardwareResponse)item).PortID, ((DetectedHardwareResponse)item).HardwareID, ((DetectedHardwareResponse)item).ModeID, ((DetectedHardwareResponse)item).DataSetIndex);
				}
				else if ((object)item.GetType() == typeof(LiveSensorResponse))
				{
					UpdateLiveSensors(((LiveSensorResponse)item).HardwarePortValues);
				}
				else if ((object)item.GetType() == typeof(GetCurrentProgramNameResponse))
				{
					string fileName = ((GetCurrentProgramNameResponse)item).FileName;
					ConfirmedRunning = !string.IsNullOrEmpty(fileName);
					if (fileName != "UnknownUserProgram")
					{
						Running = ConfirmedRunning;
						if (!Running)
						{
							if (RunningVIDocument != null && RunningVIDocument.CompilerService != null)
							{
								RunningVIDocument.Abort();
								ProbeSymbol = null;
								ProbeValue = "----";
							}
							if (HighRateDatalogSessionRunning)
							{
								HighRateDatalogSessionRunning = false;
								ImportDatalogFile(_highRateDatalogSessionInfo.StorageLocation, _highRateDatalogSessionInfo.ResolvedLogFilePath, _parseImportedDatalogFileDelgate, (bool notUsed1, bool? notUsed2) =>
								{
								});
							}
						}
						VIExecutionState state = ((!Running) ? VIExecutionState.viIdle : VIExecutionState.viActive);
						if (OnTargetStatusChanged != null)
						{
							OnTargetStatusChanged(this, new TargetStatusChangedEventArgs
							{
								TargetSerialNumber = ConnectedDevice.SerialNumber,
								ModuleName = fileName,
								State = state
							});
						}
					}
				}
				else if ((object)item.GetType() == typeof(GetConnectedDeviceInfoResponse))
				{
					UpdateConnectedDeviceInfo(((GetConnectedDeviceInfoResponse)item).DeviceInfoUpdate);
				}
				else if ((object)item.GetType() == typeof(UpdateFirmwareResponse))
				{
					UpdateFirmwareResponse updateFirmwareResponse = item as UpdateFirmwareResponse;
					if (updateFirmwareResponse.Aborted)
					{
						IsFirmwareUpdating = false;
					}
					else if (updateFirmwareResponse.Done)
					{
						ErasingMemoryPercent = 100f;
						UpdateFirmwarePercent = 100f;
						IsFirmwareUpdating = false;
					}
					else if (updateFirmwareResponse.BytesSoFar > 1)
					{
						ErasingMemoryPercent = 100f;
						float num = (float)updateFirmwareResponse.BytesSoFar / (float)updateFirmwareResponse.BytesTotal * 100f;
						if (num > 100f)
						{
							num = 100f;
						}
						UpdateFirmwarePercent = num;
					}
					else
					{
						ErasingMemoryPercent += 1.1f;
						if (ErasingMemoryPercent > 100f)
						{
							ErasingMemoryPercent = 100f;
						}
					}
				}
				else if ((object)item.GetType() == typeof(BluetoothScanFinishedResponse))
				{
					IsBluetoothScanRunning = false;
				}
			}
			return;
		}
		Console.WriteLine("Something went wrong.  Horribly, horribly wrong.");
		if (e.Error != null)
		{
			Console.WriteLine("Ping Response had error");
			Console.WriteLine("Exception: " + e.Error.Message);
			Console.WriteLine("Stack Trace: " + e.Error.StackTrace);
		}
		if (e.Cancelled)
		{
			Console.WriteLine("Ping Request was Cancelled");
		}
	}

	public void PlayTone(int tone, int duration)
	{
		PlayToneRequest playToneRequest = new PlayToneRequest();
		playToneRequest.Tone = tone;
		playToneRequest.Duration = duration;
		PlayToneRequest request = playToneRequest;
		BrickServerClient.IssueRequest(request, null);
	}

	private void ProcessQueuedRequest()
	{
		lock (_pendingRequests)
		{
			if (_pendingRequests.Count <= 0)
			{
				return;
			}
			Tuple<ClientRequest, EventHandler<RequestCompletedEventArgs>> requestAndHandler = _pendingRequests.Peek();
			BrickServerClient.IssueRequest(requestAndHandler.Item1, (object theSender, RequestCompletedEventArgs theE) =>
			{
				if (!_disposed)
				{
					lock (_pendingRequests)
					{
						if (requestAndHandler.Item2 != null)
						{
							requestAndHandler.Item2(theSender, theE);
						}
						_pendingRequests.Dequeue();
					}
					ProcessQueuedRequest();
				}
			});
		}
	}

	public void ReadTargetMemory(int targetSegment, int targetOffset, int count, bool isHandle, ReadCompletedEventHandler handler)
	{
		ReadVMMemoryRequest readVMMemoryRequest = new ReadVMMemoryRequest();
		readVMMemoryRequest.Segment = targetSegment;
		readVMMemoryRequest.Offset = targetOffset;
		readVMMemoryRequest.NumberBytesToRead = count;
		readVMMemoryRequest.IsHandle = isHandle;
		ReadVMMemoryRequest request = readVMMemoryRequest;
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs theE) =>
		{
			if (handler != null)
			{
				if (!theE.Cancelled && theE.Error == null)
				{
					ReadCompletedEventArgs e = new ReadCompletedEventArgs(targetOffset, ((ReadVMMemoryResponse)theE.Response).BytesRead);
					handler(this, e);
				}
				else
				{
					handler(this, new ReadCompletedEventArgs(-1, null));
				}
			}
		});
	}

	public void RefreshProperties()
	{
		NotifyPropertyChanged("BatteryLevel");
		NotifyPropertyChanged("ConnectedTransport");
		NotifyPropertyChanged("FirmwareVersion");
		NotifyPropertyChanged("Name");
		NotifyPropertyChanged("RuntimeType");
		NotifyPropertyChanged("ConnectedDevice");
		NotifyPropertyChanged("PortClaimSummaries");
		NotifyPropertyChanged("IsDeviceSelected");
	}

	public void RenameDevice(string name)
	{
		string text = name.Trim();
		RenameDeviceRequest renameDeviceRequest = new RenameDeviceRequest();
		renameDeviceRequest.NewName = text;
		RenameDeviceRequest request = renameDeviceRequest;
		BrickServerClient.IssueRequest(request, null);
		Name = text;
	}

	public void ResetPortCount(string port)
	{
		ResetPortCountRequest resetPortCountRequest = new ResetPortCountRequest();
		resetPortCountRequest.Port = port;
		ResetPortCountRequest request = resetPortCountRequest;
		BrickServerClient.IssueRequest(request, null);
	}

	public void ScanForAvailableDevices(bool searchBluetooth)
	{
		ScanForDevicesRequest scanForDevicesRequest = new ScanForDevicesRequest();
		scanForDevicesRequest.SearchBluetooth = searchBluetooth;
		ScanForDevicesRequest request = scanForDevicesRequest;
		IBrickServerClient brickServerClient = BrickServerClient;
		EventHandler<RequestCompletedEventArgs> handler = (object theSender, RequestCompletedEventArgs theE) =>
		{
			if (theE.Error == null && !theE.Cancelled)
			{
				UpdateAvailableDevices(((ScanForDevicesResponse)theE.Response).AvailableDevices);
			}
		};
		brickServerClient.IssueRequest(request, handler);
	}

	public void WifiTurnWifiAdapterOn(WifiTurnWifiAdapterOnAction action)
	{
		WifiTurnAdapterOnRequest request = new WifiTurnAdapterOnRequest();
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs theE) =>
		{
			if (theE.Error == null && !theE.Cancelled)
			{
				WifiTurnAdapterOnResponse wifiTurnAdapterOnResponse = (WifiTurnAdapterOnResponse)theE.Response;
				action(errorOrCanceled: false, wifiTurnAdapterOnResponse.WifiAdapterConnected, wifiTurnAdapterOnResponse.WifiAdapterOn);
			}
			else
			{
				action(errorOrCanceled: true, wifiAdapterConnected: false, wifiAdapterOn: false);
			}
		});
	}

	public void WifiSearchForAccessPoints(WifiAccessPointsAction accessPointsAction)
	{
		WifiSearchForAccessPointsRequest request = new WifiSearchForAccessPointsRequest();
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs theE) =>
		{
			if (theE.Error == null && !theE.Cancelled)
			{
				WifiSearchForAccessPointsResponse wifiSearchForAccessPointsResponse = (WifiSearchForAccessPointsResponse)theE.Response;
				accessPointsAction(wifiSearchForAccessPointsResponse.AccessPoints);
			}
			else
			{
				accessPointsAction(null);
			}
		});
	}

	public void WifiConnectToAccessPoint(string ssid, string pin, SuccessAction action)
	{
		WifiConnectToAccessPointRequest wifiConnectToAccessPointRequest = new WifiConnectToAccessPointRequest();
		wifiConnectToAccessPointRequest.SSID = ssid;
		wifiConnectToAccessPointRequest.Pin = pin;
		WifiConnectToAccessPointRequest request = wifiConnectToAccessPointRequest;
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs theE) =>
		{
			if (theE.Error == null && !theE.Cancelled)
			{
				WifiConnectToAccessPointResponse wifiConnectToAccessPointResponse = (WifiConnectToAccessPointResponse)theE.Response;
				action(wifiConnectToAccessPointResponse.Success);
			}
			else
			{
				action(brickSuccess: false);
			}
		});
	}

	public void SetDataLogDelegate(UpdateDataLogValue dataLogDelegate)
	{
		if (dataLogDelegate != null)
		{
			_theDataLogDelegate = dataLogDelegate;
		}
		else
		{
			_theDataLogDelegate = null;
		}
	}

	public bool CurrentlyHasGivenDataLogDelegate(UpdateDataLogValue dataLogDelegate)
	{
		return _theDataLogDelegate == dataLogDelegate;
	}

	public void SetFailedDatalogSessionDelegate(FailedDatalogSession delgate)
	{
		if (delgate != null)
		{
			_failedDatalogSessionDelegate = delgate.Invoke;
		}
		else
		{
			_failedDatalogSessionDelegate = null;
		}
	}

	public void SetParseImportedDatalFileDelegate(ParseImportedDatalogFile dataLogDelegate)
	{
		if (dataLogDelegate != null)
		{
			_parseImportedDatalogFileDelgate = dataLogDelegate.Invoke;
		}
		else
		{
			_parseImportedDatalogFileDelgate = null;
		}
	}

	public void StartBlockTrigger(string identifier)
	{
		if (!Running)
		{
			if (IsDeviceSelected)
			{
				UserSelectedStartBlock = "StartBlock:" + identifier;
				DownloadAndRunButtonPressed();
			}
			return;
		}
		SymbolInfo symbolInfo = GetSymbolInfo("StartBlock:" + identifier);
		if (symbolInfo != null)
		{
			int offset = symbolInfo.Offset;
			byte[] buffer = new byte[1];
			WriteTargetMemory(0, offset, buffer);
		}
	}

	public void StartDataLogSession(List<DataLogPortConfigInfo> portSensorPairs, double duration, double rate, bool isHighRate, string logFileBaseName, Action action)
	{
		if (ConnectedDevice.SerialNumber == null)
		{
			return;
		}
		StartDataLogSessionRequest startDataLogSessionRequest = new StartDataLogSessionRequest();
		startDataLogSessionRequest.Duration = duration;
		startDataLogSessionRequest.Rate = rate;
		startDataLogSessionRequest.PortSensorPairs = portSensorPairs;
		startDataLogSessionRequest.DeploymentFolderName = ProjectDeploymentInfo.DeploymentFolderName;
		startDataLogSessionRequest.LogFileBaseName = logFileBaseName;
		startDataLogSessionRequest.IsHighRate = isHighRate;
		StartDataLogSessionRequest request = startDataLogSessionRequest;
		IssueQueuedRequest(request, (object theSender, RequestCompletedEventArgs e) =>
		{
			StartDataLogSessionResponse startDataLogSessionResponse = (StartDataLogSessionResponse)e.Response;
			if (e.Error == null && !e.Cancelled && !startDataLogSessionResponse.SessionInfo.Error)
			{
				if (action != null)
				{
					action();
				}
				if (isHighRate)
				{
					HighRateDatalogSessionRunning = !startDataLogSessionResponse.SessionInfo.Error;
					_highRateDatalogSessionInfo = startDataLogSessionResponse.SessionInfo;
				}
				else
				{
					HighRateDatalogSessionRunning = false;
				}
			}
			else
			{
				_failedDatalogSessionDelegate();
				MessageDialog.ShowError(MessagesWarningsErrors.DatalogVMLogNameError);
			}
		});
	}

	public void StartOscilloscopeMode(List<OscilloscopePortConfigInfo> portSensorPairs)
	{
		if (ConnectedDevice.SerialNumber == null)
		{
			return;
		}
		_oscilloscopeModeSampleCounter = 0.0;
		ResetPortCount(string.Empty);
		foreach (OscilloscopePortConfigInfo portSensorPair in portSensorPairs)
		{
			PortConfigurator.AddPortClaim(new PortClaim(portSensorPair.Port, PortClaimerPortStatus.DataloggerConfigured, portSensorPair.BlockDefinition));
		}
		_portSensorPairs = portSensorPairs;
		OscilloscopeModeRunning = true;
	}

	public void StartProgram(string fileName, string topVIName)
	{
		Running = true;
		RunPending = false;
		if (ExecutionVIPathToBrickPath.ContainsKey(fileName))
		{
			fileName = ExecutionVIPathToBrickPath[fileName];
		}
		StartProgramRequest startProgramRequest = new StartProgramRequest();
		startProgramRequest.FileName = fileName;
		startProgramRequest.StartBlockOffsets = SelectStartBlockOffsets();
		StartProgramRequest request = startProgramRequest;
		StartExecutionHighlight();
		IssueQueuedRequest(request, null);
	}

	public void StopButtonPressed()
	{
		if (IsDeviceSelected && RunningVIDocument != null && RunningVIDocument.CompilerService != null)
		{
			RunningVIDocument.Abort();
		}
		else
		{
			Running = false;
			RunningVIDocument = null;
		}
		if (HighRateDatalogSessionRunning)
		{
			HighRateDatalogSessionRunning = false;
			if (_failedDatalogSessionDelegate != null)
			{
				_failedDatalogSessionDelegate();
			}
		}
	}

	public void StopDataLogSession()
	{
		IssueQueuedRequest(new StopDataLogSessionRequest(), null);
	}

	public void StopOscilloscopeMode()
	{
		OscilloscopeModeRunning = false;
		_theDataLogDelegate = null;
	}

	public void StopPollingPingServerRequest(string pollingRequestID)
	{
		BrickServerClient.StopPollingRequest(pollingRequestID);
	}

	public void StopProgram(string name)
	{
		StopProgram();
	}

	public void StopProgram()
	{
		if (Running)
		{
			StopProgramRequest request = new StopProgramRequest();
			IssueQueuedRequest(request, null);
		}
		Running = false;
		RunningVIDocument = null;
		ProbeSymbol = string.Empty;
	}

	private void UpdateAvailableDevices(IEnumerable<AvailableDeviceInfo> newDeviceListIn)
	{
		bool flag = false;
		newDeviceListIn.ForEach((AvailableDeviceInfo t) =>
		{
			if (t.Name == "FantomIsConfused")
			{
				t.Name = MessagesWarningsErrors.UnavailableNXT;
			}
		});
		List<AvailableDeviceInfo> list = new List<AvailableDeviceInfo>(newDeviceListIn);
		if (ConfigTokens.EnableFakePBrick)
		{
			list.Add(_defaultPBrick);
		}
		if (ConfigTokens.EnableFakeNXT)
		{
			list.Add(_defaultNxtBrick);
		}
		List<DeviceDescription> list2 = AvailableDevices.Where((DeviceDescription s) => !newDeviceListIn.Any((AvailableDeviceInfo t) => t.SerialNumber == s.SerialNumber)).ToList();
		List<AvailableDeviceInfo> itemsWithNewUSB = newDeviceListIn.Where((AvailableDeviceInfo s) => s.AvailableTransports.Contains("USB") && !AvailableDevices.Any((DeviceDescription t) => t.SerialNumber == s.SerialNumber && t.AvailableTransports.Contains("USB"))).ToList();
		foreach (AvailableDeviceInfo newDevice in list)
		{
			if (IsDeviceSelected && ConnectedDevice.SerialNumber == newDevice.SerialNumber)
			{
				if (ConnectedDevice.BTConnected && newDevice.TransportState != "Connected")
				{
					flag = true;
					_defaultBrick.RuntimeType = ConnectedDevice.RuntimeType;
					_deviceManagerBrickProtocolError.Show();
				}
				if (newDevice.TransportState == "Broken")
				{
					flag = true;
					_defaultBrick.RuntimeType = ConnectedDevice.RuntimeType;
					_connectionTipsError.Show();
				}
				if (ConnectedDevice.Name != newDevice.Name)
				{
					Name = newDevice.Name;
				}
			}
			DeviceDescription deviceDescription = AvailableDevices.SingleOrDefault((DeviceDescription s) => s.SerialNumber == newDevice.SerialNumber);
			if (deviceDescription == null)
			{
				deviceDescription = new DeviceDescription();
				AvailableDevices.Add(deviceDescription);
			}
			deviceDescription.Update(newDevice);
		}
		foreach (DeviceDescription item in list2)
		{
			if (item.SerialNumber == ConnectedDevice.SerialNumber)
			{
				flag = true;
				_defaultBrick.RuntimeType = ConnectedDevice.RuntimeType;
			}
			AvailableDevices.Remove(item);
		}
		if (!IsDeviceSelected && itemsWithNewUSB.Any())
		{
			DeviceDescription deviceDescription2 = AvailableDevices.FirstOrDefault((DeviceDescription t) => t.SerialNumber == itemsWithNewUSB[0].SerialNumber && t.TransportState == "Available");
			if (deviceDescription2 != null)
			{
				deviceDescription2.SwitchToPortView = true;
				Thread.Sleep(1500);
				ConnectDevice(deviceDescription2, "USB", null);
			}
		}
		else if (flag)
		{
			if (ConnectedDevice != null)
			{
				_defaultBrick.Update((ConnectedDevice.RuntimeType == "NXT") ? _defaultNxtBrick : _defaultPBrick);
			}
			IsFirmwareUpdating = false;
			ConnectDevice(_defaultBrick, string.Empty, null);
		}
	}

	private void UpdateConnectedDeviceInfo(ConnectedDeviceInfo deviceInfoUpdate)
	{
		BatteryLevel = deviceInfoUpdate.BatteryLevel;
		IsSDCardPresent = deviceInfoUpdate.SDCardPresent;
		IsRecoveryMode = deviceInfoUpdate.RecoveryMode;
	}

	public List<string> GetPorts(PortDirection direction)
	{
		List<string> list = new List<string>();
		switch (direction)
		{
		case PortDirection.Input:
		case PortDirection.Output:
		{
			foreach (PortClaim portClaim in PortConfigurator.PortClaims)
			{
				if (portClaim.PortDirection == direction && PortClaimerModel.GetDaisyChain(portClaim.Port) == "1")
				{
					list.Add(PortClaimerModel.GetPorts(portClaim.Port));
				}
			}
			return list;
		}
		default:
			return list;
		}
	}

	private void UpdateHardware(string portId, string hardwareId, sbyte modeId, byte datasetIndex)
	{
		BlockDefinition blockDefinitionFromAutoID = PortConfigurator.GetBlockDefinitionFromAutoID(hardwareId, modeId, datasetIndex);
		PortConfigurator.AddPortClaim(new PortClaim(portId, PortClaimerPortStatus.AutoIDConfigured, blockDefinitionFromAutoID));
	}

	private void UpdateLiveSensors(List<HardwarePortValue> hardwarePortValues)
	{
		List<DataLogDataPoint> list = new List<DataLogDataPoint>();
		foreach (HardwarePortValue hardwarePortValue in hardwarePortValues)
		{
			PortConfigurator.SetPortValue(hardwarePortValue.PortId, Math.Round(hardwarePortValue.Value, 2));
			if (OscilloscopeModeRunning)
			{
				IEnumerable<OscilloscopePortConfigInfo> source = _portSensorPairs.Where((OscilloscopePortConfigInfo x) => x.Port == hardwarePortValue.PortId && x.BlockDefinition.HardwareModeInfo.DataloggingDatasetIndex == hardwarePortValue.DataSetIndex);
				if (source.Any())
				{
					DataLogDataPoint dataLogDataPoint = new DataLogDataPoint();
					dataLogDataPoint.DataSetId = source.SingleOrDefault().DataSetId;
					dataLogDataPoint.X = _oscilloscopeModeSampleCounter * _oscilloscopeModeSamplingRate;
					dataLogDataPoint.Y = hardwarePortValue.Value;
					DataLogDataPoint item = dataLogDataPoint;
					list.Add(item);
				}
			}
		}
		if (_oscilloscopeModeRunning)
		{
			DataLogSessionDataResponse dataLogSessionDataResponse = new DataLogSessionDataResponse();
			dataLogSessionDataResponse.Data = list;
			DataLogSessionDataResponse dataLogSessionDataResponse2 = dataLogSessionDataResponse;
			if (_theDataLogDelegate != null)
			{
				_theDataLogDelegate(dataLogSessionDataResponse2.Data);
			}
			_oscilloscopeModeSampleCounter++;
		}
	}

	public void WriteTargetMemory(int segment, int targetOffset, byte[] buffer)
	{
		WriteVMMemoryRequest writeVMMemoryRequest = new WriteVMMemoryRequest();
		writeVMMemoryRequest.Data = buffer;
		writeVMMemoryRequest.Segment = segment;
		writeVMMemoryRequest.Offset = targetOffset;
		WriteVMMemoryRequest request = writeVMMemoryRequest;
		BrickServerClient.IssueRequest(request, null);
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
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is PortClaimerModel)
		{
			PortClaimModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		return false;
	}

	private void PortClaimModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!e.PropertyName.Contains("Claim"))
		{
			return;
		}
		string portID = e.PropertyName.Substring(4, 3);
		PortClaim portClaim = PortConfigurator.GetPortClaim(portID);
		if (portClaim.PortStatus == PortClaimerPortStatus.AutoIDConfigured || portClaim.PortStatus == PortClaimerPortStatus.NotConfigured)
		{
			return;
		}
		AddRemovePortHardwareRequest addRemovePortHardwareRequest = new AddRemovePortHardwareRequest();
		if (portClaim.IsPortClaimed)
		{
			addRemovePortHardwareRequest.AddHardwareFlag = true;
			addRemovePortHardwareRequest.PortID = portID;
			addRemovePortHardwareRequest.InputHardware = portClaim.Block.PolyGroup.Hardware.EV3AutoID;
			if (portClaim.Block.HardwareModeInfo != null)
			{
				addRemovePortHardwareRequest.Mode = (sbyte)portClaim.Block.HardwareModeInfo.DataloggingModeID;
				addRemovePortHardwareRequest.DatasetIndex = (byte)portClaim.Block.HardwareModeInfo.DataloggingDatasetIndex;
			}
			else
			{
				addRemovePortHardwareRequest.Mode = 0;
				addRemovePortHardwareRequest.DatasetIndex = 0;
			}
		}
		else
		{
			addRemovePortHardwareRequest.AddHardwareFlag = false;
			addRemovePortHardwareRequest.PortID = portID;
			addRemovePortHardwareRequest.InputHardware = string.Empty;
			addRemovePortHardwareRequest.Mode = 0;
			addRemovePortHardwareRequest.DatasetIndex = 0;
		}
		if (addRemovePortHardwareRequest.InputHardware != "-1")
		{
			BrickServerClient.IssueRequest(addRemovePortHardwareRequest, null);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				_brickPollTimer.Stop();
			}
		}
	}

	public void RefreshBluetooth(Action refreshFinished)
	{
		BrickServerClient.IssueRequest(new RefreshBluetoothRequest(), (object a, RequestCompletedEventArgs b) =>
		{
			refreshFinished();
		});
	}
}
