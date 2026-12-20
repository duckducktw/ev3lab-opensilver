using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater;

public partial class FirmwareUpdater : UserControl, IToolChildWindowContent, IPartImportsSatisfiedNotification
{
	private ToolChildWindow _parentChildWindow;

	private ObservableCollection<Tuple<string, string>> _fileList;

	private UpdateTimer _myBrickTimer;

	private string _startUpdateFilePath;

	private bool _importsSatisfied;

	private bool _showFirmwareSuccessMessage;

	private bool _firmwareUpdateAttempted;

	private bool _download_update;

	private string _download_path = string.Empty;

	private bool _advancedDialog = true;



















	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigItems ConfigItems { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public X3Editor X3Editor { get; set; }

	public ModalityState ModalityState => ModalityState.Modal;

	public bool Closing { get; set; }

	private bool AdvancedDialog
	{
		get
		{
			return _advancedDialog;
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			if (_advancedDialog != value)
			{
				Visibility visibility = (!value ? Visibility.Collapsed : Visibility.Visible);
				Visibility visibility2 = (value ? Visibility.Collapsed : Visibility.Visible);
				_advancedDialog = value;
				((FrameworkElement)LayoutRoot).Height = (value ? 360 : 150);
				((UIElement)BorderForListBox).Visibility = visibility;
				((UIElement)BorderFoBrowseButton).Visibility = visibility;
				((UIElement)_browseButton).Visibility = visibility;
				((UIElement)HideDetailsButton).Visibility = visibility;
				((UIElement)ShowDetailsButton).Visibility = visibility2;
				((UIElement)CancelButton).Visibility = visibility2;
			}
		}
	}

	public FirmwareUpdater(string startUpdateFilePath)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		InitializeComponent();
		_fileList = new ObservableCollection<Tuple<string, string>>();
		((ItemsControl)_fileListBox).ItemsSource = _fileList;
		((Selector)_fileListBox).SelectionChanged += _fileListBox_SelectionChanged;
		((FrameworkElement)this).Loaded += FirmwareUpdater_Loaded;
		_myBrickTimer = new UpdateTimer(this);
		Closing = false;
		_startUpdateFilePath = startUpdateFilePath;
		AdvancedDialog = false;
	}

	private void FirmwareUpdater_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		if (!RootEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			((FrameworkElement)this).Loaded -= FirmwareUpdater_Loaded;
			RootEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			if (!string.IsNullOrEmpty(_startUpdateFilePath) && DeviceModel.IsDeviceSelected)
			{
				StartUpdatingFirmware(_startUpdateFilePath);
			}
		}
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = NationalInstruments.X3.Localization.FirmwareUpdater.Title;
		_parentChildWindow.Closing += _parentChildWindow_Closing;
	}

	public void OnImportsSatisfied()
	{
		DeviceModel.PropertyChanged += DeviceModel_PropertyChanged;
		string defaultDirectory = Client.AbsolutizePath(Pseudopaths.FirmwareDirectory);
		UpdateFileList(defaultDirectory);
		_importsSatisfied = true;
		if (_download_update && !string.IsNullOrEmpty(_download_path))
		{
			StartUpdatingFirmware(_download_path);
			_download_update = false;
		}
		if (_parentChildWindow != null)
		{
			DeviceModel.FirmwareUpdaterShowing = true;
			Refresh();
		}
	}

	private void CheckWebForUpdate_Click(object sender, RoutedEventArgs e)
	{
		X3Editor.OpenUrl(ConfigItems.FirmwareUpdateURL);
	}

	private void DeviceModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if ((e.PropertyName == "ConnectedDevice" || e.PropertyName == "ErasingMemoryPercent" || e.PropertyName == "UpdateFirmwarePercent" || e.PropertyName == "IsFirmwareUpdating" || e.PropertyName == "FirmwareVersion") && _parentChildWindow != null)
		{
			Refresh();
		}
	}

	private void _fileListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Refresh();
	}

	public void Refresh()
	{
		if (!DeviceModel.IsDeviceSelected && !_myBrickTimer.WaitingForBrickRestart && !DeviceModel.IsFirmwareUpdating)
		{
			_currentFirmwareVersionTextBlock.Text = string.Empty;
			_brickNameTextBlock.Text = MessagesWarningsErrors.NoBrickDetected;
			((UIElement)CancelButton).Visibility = (Visibility)1;
			((Control)HideDetailsButton).IsEnabled = true;
			((Control)CloseButton).IsEnabled = true;
			_parentChildWindow.ShowCloseButton();
			((Control)DownloadButton).IsEnabled = false;
			DownloadText.Text = string.Empty;
		}
		else
		{
			_currentFirmwareVersionTextBlock.Text = DeviceModel.FirmwareVersion;
			_brickNameTextBlock.Text = ((DeviceModel.Name == "EV3 Firmware Update") ? string.Empty : DeviceModel.Name);
			if (DeviceModel.IsDeviceSelected && DeviceModel.IsRecoveryMode && DeviceModel.IsFirmwareUpdating)
			{
				DownloadText.Text = (((double)DeviceModel.ErasingMemoryPercent < 99.9) ? NationalInstruments.X3.Localization.FirmwareUpdater.PreparingEV3Label : NationalInstruments.X3.Localization.FirmwareUpdater.DownloadingEV3Label);
				((UIElement)CancelButton).Visibility = (Visibility)0;
				((UIElement)CloseButton).Visibility = (Visibility)1;
				_parentChildWindow.HideCloseButton();
			}
			else
			{
				DownloadText.Text = string.Empty;
				((UIElement)CancelButton).Visibility = (Visibility)1;
				((UIElement)CloseButton).Visibility = (Visibility)0;
				_parentChildWindow.ShowCloseButton();
			}
			((Control)DownloadButton).IsEnabled = DeviceModel.IsDeviceSelected && !_myBrickTimer.WaitingForBrickRestart && !DeviceModel.IsFirmwareUpdating && (!AdvancedDialog || ((Selector)_fileListBox).SelectedIndex >= 0);
		}
		if (DeviceModel.IsFirmwareUpdating)
		{
			int num = (int)(DeviceModel.ErasingMemoryPercent + DeviceModel.UpdateFirmwarePercent) / 2;
			((Control)_browseButton).IsEnabled = false;
			if (DeviceModel.ErasingMemoryPercent > 0f)
			{
				_firmwareUpdateAttempted = true;
			}
			((RangeBase)Downloading).Value = num;
			DownloadPercent.Text = $"{num}%";
			DownloadText.Text = (((double)DeviceModel.ErasingMemoryPercent < 99.9) ? NationalInstruments.X3.Localization.FirmwareUpdater.PreparingEV3Label : NationalInstruments.X3.Localization.FirmwareUpdater.DownloadingEV3Label);
			if (DeviceModel.UpdateFirmwarePercent > 99f)
			{
				_showFirmwareSuccessMessage = true;
				((RangeBase)Downloading).Value = 100.0;
				DownloadPercent.Text = $"{100}%";
			}
			return;
		}
		((Control)_browseButton).IsEnabled = true;
		((RangeBase)Downloading).Value = 0.0;
		DownloadPercent.Text = $"{0}%";
		if (_showFirmwareSuccessMessage)
		{
			if (!string.IsNullOrEmpty(_startUpdateFilePath))
			{
				_parentChildWindow.Close();
				_startUpdateFilePath = null;
			}
			MessageDialog.ShowMessage(MessagesWarningsErrors.FirmwareUpdateSuccessMessage, GeneralEditor.OkButton, null, null, null, null, null, null);
			DeviceModel.IsDeviceVersionOld = false;
			_showFirmwareSuccessMessage = false;
			_firmwareUpdateAttempted = false;
		}
		else if (_firmwareUpdateAttempted)
		{
			_myBrickTimer.ShowFirmwareUpdateFailedErrorMessage();
			_firmwareUpdateAttempted = false;
		}
	}

	private void Cancel_Click(object sender, RoutedEventArgs e)
	{
		if (_myBrickTimer.WaitingForBrickRestart)
		{
			_myBrickTimer.StopRestartTimer();
			return;
		}
		_showFirmwareSuccessMessage = false;
		DeviceModel.AbortUpdateFirmware();
	}

	private void Hide_Details_Click(object sender, RoutedEventArgs e)
	{
		AdvancedDialog = false;
		Refresh();
	}

	private void Show_Details_Click(object sender, RoutedEventArgs e)
	{
		AdvancedDialog = true;
		Refresh();
	}

	private void Close_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

	private void _parentChildWindow_Closing(object sender, CancelEventArgs e)
	{
		Closing = true;
		DeviceModel.FirmwareUpdaterShowing = false;
		DeviceModel.PropertyChanged -= DeviceModel_PropertyChanged;
	}

	public void StartUpdatingFirmware(string path)
	{
		if (path == null)
		{
			path = _download_path;
		}
		else
		{
			_download_path = path;
		}
		if (!_importsSatisfied)
		{
			_download_update = true;
			_download_path = path;
		}
		else if (DeviceModel.IsDeviceSelected)
		{
			UpdateFirmwareIfOk(path, _myBrickTimer);
		}
	}

	private void Download_Click(object sender, RoutedEventArgs e)
	{
		string text = string.Empty;
		if (AdvancedDialog)
		{
			if (((Selector)_fileListBox).SelectedIndex >= 0)
			{
				text = ((Tuple<string, string>)((Selector)_fileListBox).SelectedItem).Item2;
			}
		}
		else
		{
			text = DeviceModel.MostRecentFile(Client.AbsolutizePath(Pseudopaths.FirmwareDirectory), ".bin", ConfigTokens.EducationVersion ? "E" : "H");
		}
		if (text != string.Empty)
		{
			StartUpdatingFirmware(text);
		}
	}

	private void Browse_Click(object sender, RoutedEventArgs e)
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.InitialDirectory = Client.AbsolutizePath(Pseudopaths.FirmwareDirectory);
		ofd.Multiselect = false;
		ofd.Filter = FileFilters.Firmware;
		ofd.ShowDialog((bool result) =>
		{
			try
			{
				if (result)
				{
					UpdateFileList(System.IO.Path.GetDirectoryName(ofd.File.FullName));
					((Selector)_fileListBox).SelectedItem = _fileList.Where((Tuple<string, string> a) => a.Item2 == ofd.File.FullName).Single();
				}
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading Firmware File" + ex);
			}
		});
	}

	private void UpdateFileList(string defaultDirectory)
	{
		Path.Text = defaultDirectory;
		if (!Directory.Exists(defaultDirectory))
		{
			return;
		}
		_fileList.Clear();
		foreach (string item in Directory.EnumerateFiles(defaultDirectory))
		{
			if (System.IO.Path.GetExtension(item) == ".bin")
			{
				_fileList.Add(new Tuple<string, string>(System.IO.Path.GetFileNameWithoutExtension(item), item));
			}
		}
		string text = DeviceModel.MostRecentFile(defaultDirectory, ".bin", ConfigTokens.EducationVersion ? "E" : "H");
		if (string.IsNullOrEmpty(text))
		{
			FirmwareVersionText.Text = MessagesWarningsErrors.UpdateCheckNoUpdatesAvailable;
			AdvancedDialog = true;
		}
		else
		{
			FirmwareVersionText.Text = string.Format(MLS.FirmwareUpdateVersion, System.IO.Path.GetFileNameWithoutExtension(text));
		}
	}

	private void UpdateFirmwareIfOk(string path, UpdateTimer brickTimer)
	{
		if (!DeviceModel.IsDeviceSelected)
		{
			return;
		}
		if (DeviceModel.ConnectedDevice.USBConnected)
		{
			if (DeviceModel.IsRecoveryMode)
			{
				DeviceModel.UpdateFirmware(path);
			}
			else
			{
				brickTimer.RestartBrickIntoFirmwareUpdateMode(DeviceModel);
			}
		}
		else
		{
			MessageDialog.ShowError(MessagesWarningsErrors.FirmwareNoUSBError);
		}
	}

}
