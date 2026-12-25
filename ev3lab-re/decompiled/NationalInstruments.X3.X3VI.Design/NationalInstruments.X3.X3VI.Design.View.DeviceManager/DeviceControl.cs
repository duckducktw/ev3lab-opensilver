using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Restricted;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Wireless;
using NationalInstruments.X3.X3VI.Design.ViewModel;
using NationalInstruments.X3.X3VI.Design.ViewModel.DeviceManager;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public partial class DeviceControl : UserControl, INotifyPropertyChanged, IWeakEventListener
{
	private enum DeployOverlayType
	{
		Download,
		Run,
		DownloadAndRun
	}

	private const string BrickNameAllowedCharacters = "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789_-";

	private const string BrickNameRegexPattern = "[^0-9a-zA-Z_-]";

	private string _targetDevice;

	private bool _isDeviceConnected;

	private bool _useAlternate;

	private List<Grid> _items = new List<Grid>();








































































































	public MEFPerformanceCache MEFPerformanceCache { get; set; }

	public DeviceViewModel DeviceViewModel { get; set; }

	public MultiProjectSupport MultiProjectSupport { get; set; }

	public CurrentProjectSupport CurrentProjectSupport { get; set; }

	public string TargetDevice
	{
		get
		{
			return _targetDevice;
		}
		set
		{
			if (value != _targetDevice)
			{
				_targetDevice = value;
				NotifyPropertyChanged("TargetDevice");
			}
		}
	}

	public bool IsDeviceConnected
	{
		get
		{
			return _isDeviceConnected;
		}
		set
		{
			if (value != _isDeviceConnected)
			{
				_isDeviceConnected = value;
				NotifyPropertyChanged("IsDeviceConnected");
			}
		}
	}

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public DeviceViewModel ViewModel => (DeviceViewModel)((FrameworkElement)this).DataContext;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void InitializeFromMEFPerformanceCache(MEFPerformanceCache mefPerformanceCache)
	{
		MEFPerformanceCache = mefPerformanceCache;
		DeviceViewModel = MEFPerformanceCache.DeviceViewModel;
		MultiProjectSupport = MEFPerformanceCache.MultiProjectSupport;
		CurrentProjectSupport = MEFPerformanceCache.CurrentProjectSupport;
		PropertyChangedEventManager.AddListener(DeviceViewModel, this, "ConnectedDevice");
		DeviceViewModel.DeviceModel.ShowBluetoothPairDialog = ShowBluetoothPairDialog;
	}

	public DeviceControl()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += DeviceControl_Loaded;
		VisualStateManager.GoToState((Control)(object)this, "Large", true);
		((ToggleButton)SizeButtonCheckBox).IsChecked = true;
	}

	private void DeviceControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= DeviceControl_Loaded;
		VisualStateManager.GoToState((Control)(object)this, "Large", true);
		((ToggleButton)SizeButtonCheckBox).IsChecked = true;
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return;
		}
		if (OperatingSystem.IsBrowser() && NoDeviceTextBlock?.Parent is Grid availGrid)
		{
			if (!System.Linq.Enumerable.Any(System.Linq.Enumerable.OfType<Button>(availGrid.Children), b => (b.Content as string) == "Connect brick (USB)"))
			{
				var usbBtn = new Button
				{
					Content = "Connect brick (USB)",
					FontSize = 11,
					Padding = new Thickness(6, 2, 6, 2),
					HorizontalAlignment = HorizontalAlignment.Left,
					VerticalAlignment = VerticalAlignment.Bottom,
					Margin = new Thickness(4, 0, 0, 4)
				};
				Grid.SetRow(usbBtn, 1);
				Grid.SetColumnSpan(usbBtn, 4);
				usbBtn.Click += (bs, be) =>
				{
					try
					{
						OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3RequestWebHidBrick && window.ev3RequestWebHidBrick()");
						var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
						timer.Tick += (ts, te) =>
						{
							try
							{
								bool done = OpenSilver.Interop.ExecuteJavaScriptGetResult<bool>("!!(window.__ev3HidState && window.__ev3HidState.done)");
								if (!done) return;
								timer.Stop();
								string msg = OpenSilver.Interop.ExecuteJavaScriptGetResult<string>("(window.__ev3HidState && window.__ev3HidState.msg) || 'WebHID unavailable.'");
								MessageDialog.ShowMessage(msg);
							}
							catch (Exception ex2)
							{
								timer.Stop();
								MessageDialog.ShowMessage("WebHID unavailable in this browser: " + ex2.Message);
							}
						};
						timer.Start();
					}
					catch (Exception ex)
					{
						MessageDialog.ShowMessage("WebHID unavailable in this browser: " + ex.Message);
					}
				};
				availGrid.Children.Add(usbBtn);
			}
		}
		MEFPerformanceCache exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.GetExportedValue<MEFPerformanceCache>();
		InitializeFromMEFPerformanceCache(exportedValue);
		((FrameworkElement)this).DataContext = DeviceViewModel;
		((TextBox)NameTextBox).Text = DeviceViewModel.Name;
		PortAControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "1.A", MEFPerformanceCache);
		PortBControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "1.B", MEFPerformanceCache);
		PortCControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "1.C", MEFPerformanceCache);
		PortDControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "1.D", MEFPerformanceCache);
		Port1Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "1.1", MEFPerformanceCache);
		Port2Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "1.2", MEFPerformanceCache);
		Port3Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "1.3", MEFPerformanceCache);
		Port4Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "1.4", MEFPerformanceCache);
		Layer0PortAControl.ViewModel = PortAControl.ViewModel;
		Layer0PortBControl.ViewModel = PortBControl.ViewModel;
		Layer0PortCControl.ViewModel = PortCControl.ViewModel;
		Layer0PortDControl.ViewModel = PortDControl.ViewModel;
		Layer0Port1Control.ViewModel = Port1Control.ViewModel;
		Layer0Port2Control.ViewModel = Port2Control.ViewModel;
		Layer0Port3Control.ViewModel = Port3Control.ViewModel;
		Layer0Port4Control.ViewModel = Port4Control.ViewModel;
		Layer1PortAControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "2.A", MEFPerformanceCache);
		Layer1PortBControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "2.B", MEFPerformanceCache);
		Layer1PortCControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "2.C", MEFPerformanceCache);
		Layer1PortDControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "2.D", MEFPerformanceCache);
		Layer1Port1Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "2.1", MEFPerformanceCache);
		Layer1Port2Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "2.2", MEFPerformanceCache);
		Layer1Port3Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "2.3", MEFPerformanceCache);
		Layer1Port4Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "2.4", MEFPerformanceCache);
		Layer2PortAControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "3.A", MEFPerformanceCache);
		Layer2PortBControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "3.B", MEFPerformanceCache);
		Layer2PortCControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "3.C", MEFPerformanceCache);
		Layer2PortDControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "3.D", MEFPerformanceCache);
		Layer2Port1Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "3.1", MEFPerformanceCache);
		Layer2Port2Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "3.2", MEFPerformanceCache);
		Layer2Port3Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "3.3", MEFPerformanceCache);
		Layer2Port4Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "3.4", MEFPerformanceCache);
		Layer3PortAControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "4.A", MEFPerformanceCache);
		Layer3PortBControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "4.B", MEFPerformanceCache);
		Layer3PortCControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "4.C", MEFPerformanceCache);
		Layer3PortDControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "4.D", MEFPerformanceCache);
		Layer3Port1Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "4.1", MEFPerformanceCache);
		Layer3Port2Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "4.2", MEFPerformanceCache);
		Layer3Port3Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "4.3", MEFPerformanceCache);
		Layer3Port4Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "4.4", MEFPerformanceCache);
		ViewModel.IsPConfVisible = false;
		if (ViewModel.AvailableDevices.Count > 0)
		{
			ViewModel.AvailableDevices.ForEach((DeviceDescription t) =>
			{
				t.SwitchToPortView = false;
			});
		}
		PropertyChangedEventManager.AddListener(DeviceViewModel, this, string.Empty);
	}

	private void ShowBluetoothPairDialog(string DeviceID)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		BluetoothPasskeyDialog content = new BluetoothPasskeyDialog(DeviceViewModel, DeviceID);
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void MemoryBrowserButton_Click(object sender, RoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		MemoryBrowserChildWindow content = new MemoryBrowserChildWindow();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void ConfigureWirelessButton_Click(object sender, RoutedEventArgs e)
	{
		if (ViewModel.RuntimeType == "NXT")
		{
			MessageDialog.ShowError(MessagesWarningsErrors.ToolNotSupportedOnNXT);
			return;
		}
		if (ViewModel.ConnectionTransport != "USB" && ViewModel.ConnectionTransport != "BTH")
		{
			MessageDialog.ShowError(FakeEmpire.WirelessToolUSBOnlyError);
			return;
		}
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		WirelessSetup content = new WirelessSetup();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.DeviceModel.IsBluetoothScanRunning = true;
		ViewModel.RefreshBluetooth(() =>
		{
		});
	}

	private void DisconnectButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (Button)sender;
		DeviceDescription deviceDescription = (DeviceDescription)((Selector)AvailableDevicesListBox).SelectedItem;
		if (deviceDescription != null && deviceDescription.Connected)
		{
			ViewModel.DisconnectDevice();
		}
	}

	private void SizeButtonCheckBox_Click(object sender, RoutedEventArgs e)
	{
		object originalSource = e.OriginalSource;
		CheckBox val = (CheckBox)((originalSource is CheckBox) ? originalSource : null);
		ExpandCollapseHardwarePage(((ToggleButton)val).IsChecked.Value);
	}

	public void ToggleHardwarePageExpand()
	{
		ExpandCollapseHardwarePage(!ViewModel.IsHWPageLarge);
	}

	private void ExpandCollapseHardwarePage(bool expand)
	{
		if (expand)
		{
			VisualStateManager.GoToState((Control)(object)this, "Large", true);
			ViewModel.IsHWPageLarge = true;
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Small", true);
			ViewModel.IsHWPageLarge = false;
		}
	}

	private void AvailableDeviceListBoxItemGrid_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		Grid val = (Grid)((sender is Grid) ? sender : null);
		SolidColorBrush background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		SolidColorBrush background2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)237, (byte)237, (byte)237));
		if (_useAlternate)
		{
			((Panel)val).Background = (Brush)(object)background;
		}
		else
		{
			((Panel)val).Background = (Brush)(object)background2;
		}
		_useAlternate = !_useAlternate;
	}

	private void NameTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		TryUpdateBrickName();
	}

	private void NameTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (((TextBox)NameTextBox).Text == "EV3 Firmware Update")
		{
			NameTextBox.HideValidationMessage();
			return;
		}
		string text = ((TextBox)NameTextBox).Text;
		if (Regex.IsMatch(text, "[^0-9a-zA-Z_-]"))
		{
			NameTextBox.ValidationMessage = string.Format(MessagesWarningsErrors.StringValidationBrickName, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789_-");
			NameTextBox.ShowValidationMessage();
		}
		else
		{
			NameTextBox.HideValidationMessage();
		}
	}

	private void NameTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			TryUpdateBrickName();
			((TextBox)NameTextBox).Select(((TextBox)NameTextBox).Text.Length, 0);
		}
	}

	private void TryUpdateBrickName()
	{
		string name = ViewModel.Name;
		string text = ((TextBox)NameTextBox).Text;
		if (text.Length > 12)
		{
			text = text.Substring(0, 12);
		}
		if (string.IsNullOrEmpty(text) || Regex.IsMatch(text, "[^0-9a-zA-Z_-]"))
		{
			((TextBox)NameTextBox).Text = ViewModel.Name;
		}
		else if (name != text)
		{
			ViewModel.Name = ((TextBox)NameTextBox).Text;
		}
	}

	private void DownloadButton_Click(object sender, RoutedEventArgs e)
	{
		DownloadProgram();
		ToggleDeployOverlays(DeployOverlayType.Download);
	}

	public void DownloadProgram()
	{
		StopProgram();
		ViewModel.DownloadProgram();
	}

	private void ToggleDeployOverlays(DeployOverlayType deployOverlayType)
	{
		((UIElement)_downloadAndRunOverlayNotPressed).Visibility = (Visibility)1;
		((UIElement)_downloadAndRunOverlayPressed).Visibility = (Visibility)1;
		((UIElement)_downloadOverlayNotPressed).Visibility = (Visibility)1;
		((UIElement)_downloadOverlayPressed).Visibility = (Visibility)1;
		((UIElement)_runOverlayNotPressed).Visibility = (Visibility)1;
		((UIElement)_runOverlayPressed).Visibility = (Visibility)1;
		switch (deployOverlayType)
		{
		case DeployOverlayType.DownloadAndRun:
			((UIElement)_downloadAndRunOverlayPressed).Visibility = (Visibility)0;
			((UIElement)_downloadOverlayNotPressed).Visibility = (Visibility)0;
			((UIElement)_runOverlayNotPressed).Visibility = (Visibility)0;
			break;
		case DeployOverlayType.Download:
			((UIElement)_downloadAndRunOverlayNotPressed).Visibility = (Visibility)0;
			((UIElement)_downloadOverlayPressed).Visibility = (Visibility)0;
			((UIElement)_runOverlayNotPressed).Visibility = (Visibility)0;
			break;
		case DeployOverlayType.Run:
			((UIElement)_downloadAndRunOverlayNotPressed).Visibility = (Visibility)0;
			((UIElement)_downloadOverlayNotPressed).Visibility = (Visibility)0;
			((UIElement)_runOverlayPressed).Visibility = (Visibility)0;
			break;
		}
	}

	private void RunSelectedButton_Click(object sender, RoutedEventArgs e)
	{
		RunSelected();
		ToggleDeployOverlays(DeployOverlayType.Run);
	}

	private void RunSelected()
	{
		StopProgram();
		ViewModel.RunSelected();
	}

	private void StopButton_Click(object sender, RoutedEventArgs e)
	{
		StopProgram();
	}

	public void StopProgram()
	{
		ViewModel.StopProgram();
	}

	private void DownloadAndRunButton_Click(object sender, RoutedEventArgs e)
	{
		DownloadAndRun();
		ToggleDeployOverlays(DeployOverlayType.DownloadAndRun);
	}

	public void DownloadAndRun()
	{
		StopProgram();
		VisualTreeWalker.FindAncestorOfType<X3StudioWindow>((DependencyObject)(object)this);
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			ViewModel.DeviceModel.RunPending = true;
			ViewModel.DownloadAndRunProgram();
		}
	}

	private void UploadButton_Click(object sender, RoutedEventArgs e)
	{
		if (ViewModel.RuntimeType == "NXT")
		{
			MessageDialog.ShowError(MessagesWarningsErrors.ToolNotSupportedOnNXT);
			return;
		}
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		DataLogUploaderChildWindow content = new DataLogUploaderChildWindow();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void ListBoxItemMouseDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		e.Handled = true;
		Grid val = (Grid)sender;
		if (val != null && ((FrameworkElement)val).DataContext is DeviceDescription deviceDescription && deviceDescription != ViewModel.ConnectedDevice)
		{
			ViewModel.ConnectDevice(deviceDescription, string.Empty, null);
		}
	}

	private void UpdateListboxHelper()
	{
		((Selector)AvailableDevicesListBox).SelectedItem = (DeviceModel.IsFakeDevice(ViewModel.ConnectedDevice) ? null : ViewModel.ConnectedDevice);
		foreach (Grid item in _items)
		{
			if (((FrameworkElement)item).DataContext == ViewModel.ConnectedDevice)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)item).Children)[0].Visibility = (Visibility)1;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)item).Children)[1].Visibility = (Visibility)0;
			}
			else
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)item).Children)[0].Visibility = (Visibility)0;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)item).Children)[1].Visibility = (Visibility)1;
			}
		}
		((Control)DisconnectButton).IsEnabled = ((Selector)AvailableDevicesListBox).SelectedItem != null;
		((Control)InvisibleFocusTextBox).Focus();
	}

	private void HWPageTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ViewModel != null)
		{
			TabControl tabControl = sender as TabControl;
			switch (tabControl.SelectedIndex)
			{
			case 1:
				ViewModel.IsPConfVisible = true;
				break;
			default:
				ViewModel.IsPConfVisible = false;
				break;
			}
		}
	}

	private void AvailableDevicesListBoxDataTemplateGrid_Loaded(object sender, RoutedEventArgs e)
	{
		_items.Add((Grid)((sender is Grid) ? sender : null));
		UpdateListboxHelper();
	}

	private void AvailableDevicesListBoxDataTemplateGrid_Unloaded(object sender, RoutedEventArgs e)
	{
		_items.Remove((Grid)((sender is Grid) ? sender : null));
	}

	private void USBRadioButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		ToggleButton val = (ToggleButton)sender;
		if (((Control)val).IsEnabled)
		{
			ViewModel.ConnectDevice((DeviceDescription)((FrameworkElement)val).DataContext, "USB", null);
		}
		Binding val2 = new Binding("USBConnected");
		val2.Source = ((FrameworkElement)val).DataContext;
		((FrameworkElement)val).SetBinding(ToggleButton.IsCheckedProperty, val2);
	}

	private void BTRadioButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		ToggleButton val = (ToggleButton)sender;
		if (((Control)val).IsEnabled)
		{
			ViewModel.ConnectDevice((DeviceDescription)((FrameworkElement)val).DataContext, "BTH", null);
		}
		Binding val2 = new Binding("BTConnected");
		val2.Source = ((FrameworkElement)val).DataContext;
		((FrameworkElement)val).SetBinding(ToggleButton.IsCheckedProperty, val2);
	}

	private void WIFIRadioButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		ToggleButton val = (ToggleButton)sender;
		if (((Control)val).IsEnabled)
		{
			ViewModel.ConnectDevice((DeviceDescription)((FrameworkElement)val).DataContext, "TCP", null);
		}
		Binding val2 = new Binding("WIFIConnected");
		val2.Source = ((FrameworkElement)val).DataContext;
		((FrameworkElement)val).SetBinding(ToggleButton.IsCheckedProperty, val2);
	}

	private DataLoggingPortal GetDataLogExperimentView()
	{
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return null;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (activeDocument is DataLogExperimentDocument)
		{
			foreach (DocumentEditControl editor in activeDocument.Editors)
			{
				if (editor is DataLogExperimentDocumentEditControl)
				{
					return ((DataLogExperimentDocumentEditControl)editor).DataLoggingPortal;
				}
			}
		}
		return null;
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
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender == DeviceViewModel)
			{
				switch (((PropertyChangedEventArgs)e).PropertyName)
				{
				case "ConnectedDevice":
					UpdateListboxHelper();
					if (!DeviceModel.IsFakeDevice(ViewModel.ConnectedDevice) && ViewModel.ConnectedDevice.SwitchToPortView)
					{
						HWPageTabControl.SelectedItem = PortViewTabItem;
						ViewModel.ConnectedDevice.SwitchToPortView = false;
					}
					break;
				case "HardwarePageEnabled":
				case "IsBluetoothScanRunning":
					if (!DeviceViewModel.HardwarePageEnabled)
					{
						_progressDialog.Text = MessagesWarningsErrors.BluetoothConnectingMessage;
						((UIElement)_progressDialog).Visibility = (Visibility)0;
					}
					else if (DeviceViewModel.IsBluetoothScanRunning)
					{
						_progressDialog.Text = MessagesWarningsErrors.BluetoothSearchingMessage;
						((UIElement)_progressDialog).Visibility = (Visibility)0;
					}
					else
					{
						((UIElement)_progressDialog).Visibility = (Visibility)1;
					}
					break;
				case "Name":
					((TextBox)NameTextBox).Text = DeviceViewModel.Name ?? string.Empty;
					break;
				}
			}
			return true;
		}
		return false;
	}

}
