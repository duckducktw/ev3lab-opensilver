using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public partial class BluetoothPasskeyDialog : UserControl, IToolChildWindowContent
{
	private ToolChildWindow _parentChildWindow;

	private DeviceViewModel _deviceViewModel;

	private string _deviceID;






	public ModalityState ModalityState => ModalityState.Modal;

	public BluetoothPasskeyDialog(DeviceViewModel ViewModel, string DeviceID)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		InitializeComponent();
		_deviceViewModel = ViewModel;
		_deviceID = DeviceID;
		_passkeyTextBox.TextChanged += _passkeyTextBox_TextChanged;
	}

	private void _passkeyTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		((Control)ConnectButton).IsEnabled = !string.IsNullOrEmpty(_passkeyTextBox.Text);
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = GeneralDialogs.BluetoothPasskeyTitle;
	}

	private void EnterPasskeyConnect_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
		_deviceViewModel.ConnectDevice(_deviceViewModel.AvailableDevices.FirstOrDefault((DeviceDescription d) => d.SerialNumber == _deviceID), "BTH", _passkeyTextBox.Text);
	}

	private void EnterPasskeyCancel_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

}
