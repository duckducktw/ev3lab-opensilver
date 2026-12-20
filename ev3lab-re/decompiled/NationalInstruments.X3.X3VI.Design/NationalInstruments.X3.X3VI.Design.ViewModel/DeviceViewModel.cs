using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

[Export]
public class DeviceViewModel : IWeakEventListener, INotifyPropertyChanged, IPartImportsSatisfiedNotification
{
	private const int PollMessageRate = 200;

	private const int PollSensorRate = 200;

	private const string BrickOnImageSource = "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/HWPage_Brick_On.png";

	private const string BrickOffImageSource = "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/HWPage_Brick_Zzz.png";

	public const string RecognizedSpeechPropertyName = "RecognizedSpeech";

	public const string HardwarePageEnabledPropertyName = "HardwarePageEnabled";

	public const string ConnectedDeviceImagePathPropertyName = "ConnectedDeviceImagePath";

	public const string FreeMemoryPropertyName = "FreeMemory";

	public const string ApplicationMemoryPropertyName = "ApplicationMemory";

	public const string ProjectsMemoryPropertyName = "ProjectsMemory";

	public const string DaisyChainModePropertyName = "DaisyChainMode";

	private bool _hardwarePageEnabled = true;

	public static string CanDownloadOrRunSelectedPropertyName = "CanDownloadOrRunSelected";

	public static string CanDownloadOrRunPropertyName = "CanDownloadOrRun";

	public static string CanUploadDatalogFilePropertyName = "CanUploadDatalogFile";

	public static string LockUIPropertyName = "LockUI";

	public static string IsDataloggerConfiguredPropertyName = "IsDataloggerConfigured";

	public static string IsDeviceVersionOldPropertyName = "IsDeviceVersionOld";

	public static string RuntimeTypePropertyName = "RuntimeType";

	public static string DatalogIsActiveDocumentPropertyName = "DatalogIsActiveDocument";

	private long _freeMemory;

	private long _applicationMemory;

	private long _projectsMemory;

	public bool IsHWPageLarge
	{
		get
		{
			return DeviceModel.IsHWPageLarge;
		}
		set
		{
			DeviceModel.IsHWPageLarge = value;
		}
	}

	public bool IsPConfVisible
	{
		get
		{
			return DeviceModel.IsPConfVisible;
		}
		set
		{
			DeviceModel.IsPConfVisible = value;
		}
	}

	public string RecognizedSpeech => DeviceModel.RecognizedSpeech;

	public bool HardwarePageEnabled
	{
		get
		{
			return _hardwarePageEnabled;
		}
		set
		{
			if (_hardwarePageEnabled != value)
			{
				_hardwarePageEnabled = value;
				NotifyPropertyChanged("HardwarePageEnabled");
				NotifyPropertyChanged(CanDownloadOrRunPropertyName);
				NotifyPropertyChanged(CanDownloadOrRunSelectedPropertyName);
				NotifyPropertyChanged(CanUploadDatalogFilePropertyName);
			}
		}
	}

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public IUserInterface EditorUserInterface { get; set; }

	[Import]
	public ITopLevelProjectProvider TopLevelProjectProvider { get; set; }

	public ObservableCollection<DeviceDescription> AvailableDevices => DeviceModel.AvailableDevices;

	public DeviceDescription ConnectedDevice => DeviceModel.ConnectedDevice;

	public string ConnectedDeviceImagePath
	{
		get
		{
			if (!DeviceModel.IsFakeDevice(ConnectedDevice))
			{
				return "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/HWPage_Brick_On.png";
			}
			return "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/HWPage_Brick_Zzz.png";
		}
	}

	public bool Running => DeviceModel.Running;

	public bool IsDeploying => DeviceModel.IsDeploying;

	public bool PortControlEnabled
	{
		get
		{
			if (!DeviceModel.ConfirmedRunning && !LockUI)
			{
				return !DeviceModel.OscilloscopeModeRunning;
			}
			return false;
		}
	}

	public string Name
	{
		get
		{
			return DeviceModel.Name;
		}
		set
		{
			DeviceModel.RenameDevice(value);
		}
	}

	public string BatteryLevel => string.Format(X3Localizer.CultureForNumericTypes, "{0:0}%", new object[1] { DeviceModel.BatteryLevel });

	public double BatteryLevelSlider => DeviceModel.BatteryLevel;

	public bool IsBluetoothScanRunning => DeviceModel.IsBluetoothScanRunning;

	public string ConnectionTransport => DeviceModel.ConnectedTransport;

	public IList<DeviceFileFolderInfo> Files => DeviceModel.Files;

	public int FlashFreeKb => DeviceModel.FlashFreeKb;

	public int SDFreeKb => DeviceModel.SDFreeKb;

	public int FlashTotalKb => DeviceModel.FlashTotalKb;

	public int SDTotalKb => DeviceModel.SDTotalKb;

	public string FirmwareVersion => DeviceModel.FirmwareVersion;

	public bool IsSDCardPresent => DeviceModel.IsSDCardPresent;

	public bool IsRecoveryMode => DeviceModel.IsRecoveryMode;

	public bool IsDeviceSelected => DeviceModel.IsDeviceSelected;

	public bool CanDownloadOrRunSelected
	{
		get
		{
			if (CanDownloadOrRun && !LockUI)
			{
				if (DatalogIsActiveDocument)
				{
					if (RuntimeType != "NXT")
					{
						return DatalogIsActiveDocument;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanDownloadOrRun
	{
		get
		{
			// OpenSilver/WASM port: allow compiling/downloading in-browser even when no physical brick is attached
			if ((DeviceModel.IsDeviceSelected || OperatingSystem.IsBrowser()) && HardwarePageEnabled && !IsBluetoothScanRunning)
			{
				return IsDataloggerConfigured;
			}
			return false;
		}
	}

	public bool CanUploadDatalogFile
	{
		get
		{
			if (DeviceModel.IsDeviceSelected && HardwarePageEnabled && !IsBluetoothScanRunning && !LockUI)
			{
				return RuntimeType != "NXT";
			}
			return false;
		}
	}

	public bool LockUI => DeviceModel.LockUI;

	public bool IsDataloggerConfigured
	{
		get
		{
			if (DatalogIsActiveDocument)
			{
				return DeviceModel.IsDataloggerConfigured;
			}
			return true;
		}
	}

	public bool IsDeviceVersionOld => DeviceModel.IsDeviceVersionOld;

	public string RuntimeType => DeviceModel.RuntimeType;

	public bool DatalogIsActiveDocument
	{
		get
		{
			return DeviceModel.DatalogIsActiveDocument;
		}
		set
		{
			DeviceModel.DatalogIsActiveDocument = value;
		}
	}

	public long FreeMemory
	{
		get
		{
			return _freeMemory;
		}
		set
		{
			if (value != _freeMemory)
			{
				_freeMemory = value;
				NotifyPropertyChanged("FreeMemory");
			}
		}
	}

	public long ApplicationMemory
	{
		get
		{
			return _applicationMemory;
		}
		set
		{
			if (value != _applicationMemory)
			{
				_applicationMemory = value;
				NotifyPropertyChanged("ApplicationMemory");
			}
		}
	}

	public long ProjectsMemory
	{
		get
		{
			return _projectsMemory;
		}
		set
		{
			if (value != _projectsMemory)
			{
				_projectsMemory = value;
				NotifyPropertyChanged("ProjectsMemory");
			}
		}
	}

	[Import(typeof(DaisyChainModel))]
	public DaisyChainModel DaisyChainModel { get; set; }

	public bool DaisyChainMode => DaisyChainModel.DaisyChainMode;

	[Import]
	public CreateRunSelectedVI CreateRunSelected { get; set; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public void OnImportsSatisfied()
	{
		PropertyChangedEventManager.AddListener(DeviceModel, this, string.Empty);
		EditorUserInterface.ActiveDocumentChanged += UserInterface_ActiveDocumentChanged;
		PropertyChangedEventManager.AddListener(DaisyChainModel, this, "DaisyChainMode");
		PropertyChangedEventManager.AddListener(TopLevelProjectProvider, this, "ActiveX3ProjectInstance");
		UpdateMemorySizes();
	}

	private void UserInterface_ActiveDocumentChanged(object sender, ActiveDocumentChangedArgs e)
	{
		if (e.ActiveDocument != null)
		{
			if (e.ActiveDocument is VIDocument)
			{
				DatalogIsActiveDocument = false;
			}
			else
			{
				DatalogIsActiveDocument = true;
			}
		}
	}

	public void ConnectDevice(DeviceDescription device, string desiredTransport, string passkey)
	{
		HardwarePageEnabled = false;
		DeviceModel.ConnectDevice(device, desiredTransport, passkey);
	}

	public void DisconnectDevice()
	{
		DeviceModel.Disconnect();
	}

	public void DownloadProgram()
	{
		DeviceModel.DownloadButtonPressed();
	}

	public bool CanRun()
	{
		if (EditorUserInterface.ActiveDocument is VIDocument { CompilerService: not null } vIDocument)
		{
			if (IsDeviceSelected)
			{
				return !vIDocument.CompilerService.HasSourceErrors();
			}
			return false;
		}
		if (EditorUserInterface.ActiveDocument is DataLogExperimentDocument dataLogExperimentDocument)
		{
			if (IsDeviceSelected)
			{
				return dataLogExperimentDocument.CanDownloadAndRun;
			}
			return false;
		}
		return false;
	}

	public void RunSelected()
	{
		if (EditorUserInterface.ActiveDocument is VIDocument && CreateRunSelected.Create())
		{
			DeviceModel.RunSelectedButtonPressed();
		}
	}

	public void DownloadAndRunProgram()
	{
		DeviceModel.DownloadAndRunButtonPressed();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Disassembler", Justification = "TODO")]
	public void ShowDisassemblerInfo()
	{
		DocumentEditSite.GetEditSite((DependencyObject)(object)Application.Current.RootVisual)?.ShowToolWindow(new Guid("{BD4709B6-D2E4-4926-81F5-FF2EFBF0AFB6}"), activate: false);
	}

	public void PlayTone()
	{
		DeviceModel.PlayTone(440, 500);
	}

	public void StopProgram()
	{
		DeviceModel.StopButtonPressed();
	}

	[SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times", Justification = "It's fine.")]
	public void DownloadFile(FileStorageLocation? destinationStorageLocation, string destinationFilePath, byte[] data, SuccessAction successAction)
	{
		if (DeviceModel != null)
		{
			DeviceModel.DownloadFile(destinationStorageLocation, destinationFilePath, data, successAction);
		}
	}

	public void DisplayState(NXTDisplayState state)
	{
		switch (state)
		{
		case NXTDisplayState.Small:
			DeviceModel.IsHWPageLarge = false;
			break;
		case NXTDisplayState.Large:
			DeviceModel.IsHWPageLarge = true;
			break;
		}
	}

	public void ListFiles(FileStorageLocation storageLocation, SuccessAction finishedAction)
	{
		DeviceModel.ListFiles(storageLocation, finishedAction);
	}

	public void ScanForAvailableDevices(bool searchBluetooth)
	{
		DeviceModel.ScanForAvailableDevices(searchBluetooth);
	}

	public void RefreshBluetooth(Action refreshFinished)
	{
		DeviceModel.RefreshBluetooth(refreshFinished);
	}

	public void UploadFile(FileStorageLocation storageLocation, string fileName, bool saveToDisk, UploadSuccessAction successAction)
	{
		if (DeviceModel != null)
		{
			DeviceModel.UploadFile(storageLocation, fileName, saveToDisk, successAction);
		}
	}

	public void DeleteFileOrFolder(FileStorageLocation storageLocation, string path, SuccessAction successAction)
	{
		DeviceModel.DeleteFileOrFolder(storageLocation, path, successAction);
	}

	public void CopyFileOrFolder(FileStorageLocation sourceStorageLocation, string sourcePath, FileStorageLocation destinationStorageLocation, string destinationPath, SuccessAction successAction)
	{
		DeviceModel.CopyFile(sourceStorageLocation, sourcePath, destinationStorageLocation, destinationPath, successAction);
	}

	private void ModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "AvailableDevices":
			NotifyPropertyChanged("AvailableDevices");
			break;
		case "Name":
			NotifyPropertyChanged("Name");
			NotifyPropertyChanged("TempName");
			break;
		case "BatteryLevel":
			NotifyPropertyChanged("BatteryLevel");
			NotifyPropertyChanged("BatteryLevelSlider");
			break;
		case "IsBluetoothScanRunning":
			NotifyPropertyChanged("IsBluetoothScanRunning");
			NotifyPropertyChanged(CanDownloadOrRunPropertyName);
			NotifyPropertyChanged(CanDownloadOrRunSelectedPropertyName);
			NotifyPropertyChanged(CanUploadDatalogFilePropertyName);
			break;
		case "Connected":
			NotifyPropertyChanged("Connected");
			break;
		case "ConnectionTransport":
			NotifyPropertyChanged("ConnectionTransport");
			break;
		case "FirmwareVersion":
			NotifyPropertyChanged("FirmwareVersion");
			break;
		case "IsSDCardPresent":
			NotifyPropertyChanged("IsSDCardPresent");
			UpdateMemorySizes();
			break;
		case "IsRecoveryMode":
			NotifyPropertyChanged("IsRecoveryMode");
			break;
		case "Files":
			NotifyPropertyChanged("Files");
			break;
		case "Running":
			NotifyPropertyChanged("Running");
			break;
		case "ConfirmedRunning":
			NotifyPropertyChanged("PortControlEnabled");
			break;
		case "LockUI":
			NotifyPropertyChanged("PortControlEnabled");
			NotifyPropertyChanged(CanUploadDatalogFilePropertyName);
			NotifyPropertyChanged(CanDownloadOrRunSelectedPropertyName);
			NotifyPropertyChanged(LockUIPropertyName);
			CommandManager.InvalidateRequerySuggested();
			break;
		case "OscilloscopeModeRunning":
			NotifyPropertyChanged("PortControlEnabled");
			break;
		case "ConnectedDevice":
			NotifyPropertyChanged("ConnectedDevice");
			NotifyPropertyChanged("ConnectedDeviceImagePath");
			HardwarePageEnabled = true;
			break;
		case "RecognizedSpeech":
			NotifyPropertyChanged("RecognizedSpeech");
			break;
		case "IsDeviceSelected":
			NotifyPropertyChanged("IsDeviceSelected");
			NotifyPropertyChanged(CanDownloadOrRunPropertyName);
			NotifyPropertyChanged(CanDownloadOrRunSelectedPropertyName);
			NotifyPropertyChanged(CanUploadDatalogFilePropertyName);
			UpdateMemorySizes();
			break;
		case "RuntimeType":
			NotifyPropertyChanged(RuntimeTypePropertyName);
			NotifyPropertyChanged(CanDownloadOrRunPropertyName);
			NotifyPropertyChanged(CanDownloadOrRunSelectedPropertyName);
			NotifyPropertyChanged(CanUploadDatalogFilePropertyName);
			break;
		case "DaisyChainMode":
			NotifyPropertyChanged("DaisyChainMode");
			break;
		case "IsDeploying":
			NotifyPropertyChanged("IsDeploying");
			break;
		case "IsDataloggerConfigured":
			NotifyPropertyChanged(CanDownloadOrRunPropertyName);
			NotifyPropertyChanged(CanDownloadOrRunSelectedPropertyName);
			break;
		case "DatalogIsActiveDocument":
			NotifyPropertyChanged(DatalogIsActiveDocumentPropertyName);
			NotifyPropertyChanged(CanUploadDatalogFilePropertyName);
			NotifyPropertyChanged(CanDownloadOrRunSelectedPropertyName);
			NotifyPropertyChanged(CanDownloadOrRunPropertyName);
			break;
		}
	}

	private void UpdateMemorySizes()
	{
		if (!IsDeviceSelected)
		{
			FreeMemory = 0L;
			ApplicationMemory = 0L;
			ProjectsMemory = 0L;
			return;
		}
		DeviceModel.UpdateStorageInfo((bool s) =>
		{
			if (RuntimeType == "NXT")
			{
				ProjectsMemory = (long)(FlashTotalKb - FlashFreeKb) * 1024L;
				ApplicationMemory = 0L;
				FreeMemory = (long)FlashFreeKb * 1024L;
			}
			else if (DeviceModel.IsDeviceSelected && DeviceModel.IsSDCardPresent)
			{
				ProjectsMemory = (long)(SDTotalKb - SDFreeKb) * 1024L;
				ApplicationMemory = 0L;
				FreeMemory = (long)SDFreeKb * 1024L;
			}
			else
			{
				FreeMemory = (long)FlashFreeKb * 1024L;
				ListFiles(FileStorageLocation.Brick, (bool success) =>
				{
					if (success && Files != null)
					{
						IOrderedEnumerable<DeviceFileFolderInfo> orderedEnumerable = Files.OrderBy((DeviceFileFolderInfo a) => a.Name);
						long num = 0L;
						long num2 = 0L;
						foreach (DeviceFileFolderInfo item in orderedEnumerable)
						{
							string[] array = item.Name.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
							if ((array.Length != 2 || !(array[0] == "Projects") || !(array[1] != "SD_Card")) && array.Length == 3)
							{
								_ = array[2];
								string text = array[1];
								int fileSize = item.FileSize;
								if (!(text == "SD_Card"))
								{
									if (array[0] == "Projects")
									{
										num += fileSize;
									}
									else
									{
										num2 += fileSize;
									}
								}
							}
						}
						ProjectsMemory = num;
						ApplicationMemory = num2;
					}
				});
			}
		});
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is DeviceModel)
			{
				ModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else
			{
				if (sender is ProjectPropertiesModel)
				{
					NotifyPropertyChanged("DaisyChainMode");
					return true;
				}
				if (sender is ITopLevelProjectProvider)
				{
					if (TopLevelProjectProvider.ActiveX3ProjectInstance != null)
					{
						DatalogIsActiveDocument = !(TopLevelProjectProvider.ActiveX3ProjectInstance.RootVisual.ActiveDocument is VIDocument);
					}
					return true;
				}
			}
		}
		return true;
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
