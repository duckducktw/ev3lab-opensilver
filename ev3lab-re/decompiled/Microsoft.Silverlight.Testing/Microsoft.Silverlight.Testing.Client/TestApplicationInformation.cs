using System;
using System.Windows;

namespace Microsoft.Silverlight.Testing.Client;

public class TestApplicationInformation : PropertyChangedBase
{
	private bool _installed;

	public bool OutOfBrowserApplicationInstalled
	{
		get
		{
			return _installed;
		}
		private set
		{
			bool installed = _installed;
			_installed = value;
			if (installed != value)
			{
				NotifyPropertyChanged("OutOfBrowserApplicationInstalled");
			}
		}
	}

	public string InstallationStateText
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected I4, but got Unknown
			InstallState installState = Application.Current.InstallState;
			return ((int)installState) switch
			{
				2 => "Installed", 
				3 => "Install failed", 
				1 => "Installing...", 
				0 => "Install test application", 
				_ => string.Empty, 
			};
		}
	}

	public bool SupportsOutOfBrowserAndNotInstalled
	{
		get
		{
			if (SupportsOutOfBrowser)
			{
				return !OutOfBrowserApplicationInstalled;
			}
			return false;
		}
	}

	public bool SupportsOutOfBrowser => Deployment.Current.OutOfBrowserSettings != null;

	public TestApplicationInformation()
	{
		Application.Current.InstallStateChanged += OnInstallStateChanged;
		OnInstallStateChanged(this, EventArgs.Empty);
	}

	private void OnInstallStateChanged(object sender, EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		OutOfBrowserApplicationInstalled = (int)Application.Current.InstallState == 2;
		NotifyPropertyChanged("InstallationStateText");
		NotifyPropertyChanged("SupportsOutOfBrowserAndNotInstalled");
	}
}
