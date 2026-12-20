using System.ComponentModel;

namespace NationalInstruments.X3.X3VI.Design.View.Wireless;

public class WirelessPointViewModel : INotifyPropertyChanged
{
	public const string WirelessStatePropertyName = "WirelessState";

	public const string SSIDPropertyName = "SSID";

	public const string EncryptedPropertyName = "Encrypted";

	public const string PasswordPropertyName = "Password";

	private WirelessState _wirelessState;

	private string _ssid;

	private bool _encrypted;

	private string _password;

	public WirelessState WirelessState
	{
		get
		{
			return _wirelessState;
		}
		set
		{
			if (_wirelessState != value)
			{
				_wirelessState = value;
				RaisePropertyChanged("WirelessState");
			}
		}
	}

	public string SSID
	{
		get
		{
			return _ssid;
		}
		set
		{
			if (!(_ssid == value))
			{
				_ssid = value;
				RaisePropertyChanged("SSID");
			}
		}
	}

	public bool Encrypted
	{
		get
		{
			return _encrypted;
		}
		set
		{
			if (_encrypted != value)
			{
				_encrypted = value;
				RaisePropertyChanged("Encrypted");
			}
		}
	}

	public string Password
	{
		get
		{
			return _password;
		}
		set
		{
			if (!(_password == value))
			{
				_password = value;
				RaisePropertyChanged("Password");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public WirelessPointViewModel()
	{
	}

	public WirelessPointViewModel(WirelessState wirelessState, string ssid, bool encrypted, string password)
	{
		WirelessState = wirelessState;
		SSID = ssid;
		Encrypted = encrypted;
		Password = password;
	}

	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
