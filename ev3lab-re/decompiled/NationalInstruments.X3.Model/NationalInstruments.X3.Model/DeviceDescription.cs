using System.ComponentModel;
using NationalInstruments.X3.BrickServerShared;

namespace NationalInstruments.X3.Model;

public sealed class DeviceDescription : INotifyPropertyChanged
{
	private bool _connected;

	private string _name;

	private bool _updatingFirmware;

	private string _availableTransports;

	private string _connectedTransport;

	public bool Connected
	{
		get
		{
			return _connected;
		}
		set
		{
			if (value != _connected)
			{
				_connected = value;
				NotifyPropertyChanged("Connected");
				NotifyPropertyChanged("USBConnected");
				NotifyPropertyChanged("BTConnected");
				NotifyPropertyChanged("WIFIConnected");
			}
		}
	}

	public bool USBConnected
	{
		get
		{
			if (_connectedTransport == "USB")
			{
				return _connected;
			}
			return false;
		}
	}

	public bool BTConnected
	{
		get
		{
			if (_connectedTransport == "BTH")
			{
				return _connected;
			}
			return false;
		}
	}

	public bool WIFIConnected
	{
		get
		{
			if (_connectedTransport == "TCP")
			{
				return _connected;
			}
			return false;
		}
	}

	public string ConnectedTransport
	{
		get
		{
			return _connectedTransport;
		}
		set
		{
			if (value != _connectedTransport)
			{
				_connectedTransport = value;
				NotifyPropertyChanged("USBConnected");
				NotifyPropertyChanged("BTConnected");
				NotifyPropertyChanged("WIFIConnected");
			}
		}
	}

	public bool USBAvailable => _availableTransports.Contains("USB");

	public bool BTAvailable => _availableTransports.Contains("BTH");

	public bool WIFIAvailable => _availableTransports.Contains("TCP");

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
				NotifyPropertyChanged("Name");
			}
		}
	}

	public string AvailableTransports
	{
		get
		{
			return _availableTransports;
		}
		set
		{
			if (_availableTransports != value)
			{
				_availableTransports = value;
				NotifyPropertyChanged("USBAvailable");
				NotifyPropertyChanged("BTAvailable");
				NotifyPropertyChanged("WIFIAvailable");
			}
		}
	}

	public bool SwitchToPortView { get; set; }

	public string TransportState { get; set; }

	public string SerialNumber { get; set; }

	public string RuntimeType { get; set; }

	public bool StillValid { get; set; }

	public bool UpdatingFirmware
	{
		get
		{
			return _updatingFirmware;
		}
		set
		{
			if (value != _updatingFirmware)
			{
				_updatingFirmware = value;
				NotifyPropertyChanged("UpdatingFirmware");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public DeviceDescription()
	{
		Connected = false;
		AvailableTransports = string.Empty;
		SerialNumber = string.Empty;
		Name = string.Empty;
		RuntimeType = string.Empty;
		UpdatingFirmware = false;
	}

	public void Update(AvailableDeviceInfo info)
	{
		Name = info.Name;
		TransportState = info.TransportState;
		SerialNumber = info.SerialNumber;
		RuntimeType = info.RuntimeType;
		AvailableTransports = info.AvailableTransports;
		UpdatingFirmware = info.RecoveryMode;
		ConnectedTransport = info.ConnectedTransport;
	}

	private void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
