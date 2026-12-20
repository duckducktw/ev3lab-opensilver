using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.DeviceManager;

public class PortSelectorViewModel : IWeakEventListener, INotifyPropertyChanged
{
	public const string PortDirectionPropertyName = "PortDirection";

	public const string PortIDPropertyName = "PortID";

	public const string NEWSelectedHardwarePropertyName = "NEWSelectedHardware";

	public const string NewSelectedHardwarePolyGroupIconPathName = "NewSelectedHardwarePolyGroupIconPath";

	public const string NewSelectedHardwarePolyGroupLargeIconPathName = "NewSelectedHardwarePolyGroupLargeIconPath";

	public const string NewSelectedHardwareModeIconPathName = "NewSelectedHardwareModeIconPath";

	public const string NewSelectedHardwareModeLargeIconPathName = "NewSelectedHardwareModeLargeIconPath";

	public const string HardwareValuePropertyName = "HardwareValue";

	public const string IsManuallyConfiguredName = "IsManuallyConfigured";

	public const string IsAutoIDConfiguredName = "IsAutoIDConfigured";

	public const string IsResetEnabledName = "IsResetEnabled";

	private PortDirection _portDirection;

	private string _portID;

	private BlockDefinition _newSelectedHardware;

	private string _hardwareValue;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Configurator", Justification = "TODO")]
	public MEFPerformanceCache MEFPerformanceCache { get; set; }

	public PortClaimerModel PortConfigurator { get; set; }

	public DeviceModel DeviceModel { get; set; }

	public IClient Client { get; set; }

	public PortDirection PortDirection
	{
		get
		{
			return _portDirection;
		}
		set
		{
			if (value != _portDirection)
			{
				_portDirection = value;
				NotifyPropertyChanged("PortDirection");
			}
		}
	}

	public string PortID
	{
		get
		{
			return _portID;
		}
		set
		{
			if (value != _portID)
			{
				_portID = value;
				NotifyPropertyChanged("PortID");
			}
		}
	}

	public BlockDefinition NEWSelectedHardware
	{
		get
		{
			return _newSelectedHardware;
		}
		set
		{
			if (value != _newSelectedHardware)
			{
				_newSelectedHardware = value;
				NotifyPropertyChanged("NEWSelectedHardware");
				NotifyPropertyChanged("NewSelectedHardwarePolyGroupIconPath");
				NotifyPropertyChanged("NewSelectedHardwareModeIconPath");
				NotifyPropertyChanged("NewSelectedHardwarePolyGroupLargeIconPath");
				NotifyPropertyChanged("NewSelectedHardwareModeLargeIconPath");
				NotifyPropertyChanged("IsResetEnabled");
			}
		}
	}

	public Uri NewSelectedHardwarePolyGroupIconPath
	{
		get
		{
			if (_newSelectedHardware != null)
			{
				return Client.GetUriForFileRead(_newSelectedHardware.PolyGroup.GetDiagramIconPath());
			}
			return null;
		}
	}

	public Uri NewSelectedHardwarePolyGroupLargeIconPath
	{
		get
		{
			if (_newSelectedHardware != null)
			{
				string diagramIconPath = _newSelectedHardware.PolyGroup.GetDiagramIconPath();
				int startIndex = diagramIconPath.IndexOf(".png", StringComparison.Ordinal);
				diagramIconPath = diagramIconPath.Insert(startIndex, "_2x");
				return Client.GetUriForFileRead(diagramIconPath);
			}
			return null;
		}
	}

	public Uri NewSelectedHardwareModeIconPath
	{
		get
		{
			if (_newSelectedHardware != null)
			{
				return Client.GetUriForFileRead(_newSelectedHardware.BlockIconWithHardwarePath);
			}
			return null;
		}
	}

	public Uri NewSelectedHardwareModeLargeIconPath
	{
		get
		{
			if (_newSelectedHardware != null)
			{
				string blockIconWithHardwarePath = _newSelectedHardware.BlockIconWithHardwarePath;
				int startIndex = blockIconWithHardwarePath.IndexOf(".png", StringComparison.Ordinal);
				blockIconWithHardwarePath = blockIconWithHardwarePath.Insert(startIndex, "_2x");
				return Client.GetUriForFileRead(blockIconWithHardwarePath);
			}
			return null;
		}
	}

	public string HardwareValue
	{
		get
		{
			return _hardwareValue;
		}
		set
		{
			if (value != _hardwareValue)
			{
				_hardwareValue = value;
				NotifyPropertyChanged("HardwareValue");
			}
		}
	}

	public bool IsManuallyConfigured
	{
		get
		{
			PortClaim portClaim = PortConfigurator.GetPortClaim(PortID);
			if (portClaim != null)
			{
				return PortConfigurator.GetPortClaim(PortID).PortStatus == PortClaimerPortStatus.ManuallyConfigured;
			}
			return false;
		}
	}

	public bool IsAutoIDConfigured
	{
		get
		{
			PortClaim portClaim = PortConfigurator.GetPortClaim(PortID);
			if (portClaim != null)
			{
				if (portClaim.PortStatus != PortClaimerPortStatus.AutoIDConfigured)
				{
					return portClaim.PortStatus == PortClaimerPortStatus.AutoIDModeUpdatePending;
				}
				return true;
			}
			return false;
		}
	}

	public bool IsResetEnabled
	{
		get
		{
			PortClaim portClaim = PortConfigurator.GetPortClaim(PortID);
			if (portClaim != null && portClaim.IsPortClaimed)
			{
				return portClaim.Block.HardwareModeInfo.IsAccumulator;
			}
			return false;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void InitializeFromMEFPerformanceCache(MEFPerformanceCache mefPerformanceCache)
	{
		MEFPerformanceCache = mefPerformanceCache;
		PortConfigurator = MEFPerformanceCache.PortConfigurator;
		DeviceModel = MEFPerformanceCache.DeviceModel;
		Client = MEFPerformanceCache.Client;
	}

	public PortSelectorViewModel(PortDirection portDirection, string portID, MEFPerformanceCache mefPerformanceCache)
	{
		InitializeFromMEFPerformanceCache(mefPerformanceCache);
		_portDirection = portDirection;
		PortID = portID;
		PropertyChangedEventManager.AddListener(PortConfigurator, this, string.Empty);
		UpdateHardware();
	}

	public void ResetPortCount()
	{
		DeviceModel.ResetPortCount(PortID);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is PortClaimerModel)
		{
			ModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Port" + PortID + "ClaimManager")
		{
			UpdateHardware();
		}
		else if (e.PropertyName == "Port" + PortID + "Value")
		{
			PortClaim portClaim = PortConfigurator.GetPortClaim(PortID);
			HardwareValue = (portClaim.IsPortClaimed ? portClaim.Value.ToString() : string.Empty);
		}
	}

	private void UpdateHardware()
	{
		PortClaim portClaim = PortConfigurator.GetPortClaim(PortID);
		if (portClaim != null)
		{
			NEWSelectedHardware = portClaim.Block;
			HardwareValue = string.Empty;
			NotifyPropertyChanged("IsManuallyConfigured");
		}
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
