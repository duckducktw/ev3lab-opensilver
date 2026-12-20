using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.Wireless;

public partial class WirelessSetup : UserControl, IToolChildWindowContent, IPartImportsSatisfiedNotification
{
	private enum ViewType
	{
		MainView,
		StatusView,
		EnterPasswordView,
		AddEditView,
		RemoveView
	}

	private class AccessPointComparer : IEqualityComparer<AccessPoint>
	{
		public bool Equals(AccessPoint x, AccessPoint y)
		{
			if (object.ReferenceEquals(x, y))
			{
				return true;
			}
			if (object.ReferenceEquals(x, null) || object.ReferenceEquals(y, null))
			{
				return false;
			}
			if (x.SSID == y.SSID)
			{
				return x.Encrypted == y.Encrypted;
			}
			return false;
		}

		public int GetHashCode(AccessPoint accessPoint)
		{
			if (object.ReferenceEquals(accessPoint, null))
			{
				return 0;
			}
			int num = ((accessPoint.SSID != null) ? accessPoint.SSID.GetHashCode() : 0);
			int hashCode = accessPoint.Encrypted.GetHashCode();
			return num ^ hashCode;
		}
	}

	public const string SavedWifiPointsPreferenceName = "SavedWifiPoints";

	private ToolChildWindow _parentChildWindow;

	private ObservableCollection<WirelessPointViewModel> _wifiAccessPoints;

	private List<WirelessPointViewModel> _savedWifiPoints;

	private bool _refreshing;



























	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public IClient Client { get; set; }

	public List<WirelessPointViewModel> SavedWifiPointsPreferences
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(PreferencesManager), "SavedWifiPoints", new List<WirelessPointViewModel>());
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(PreferencesManager), "SavedWifiPoints", value);
		}
	}

	public ModalityState ModalityState => ModalityState.Modal;

	public WirelessSetup()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		InitializeComponent();
		_savedWifiPoints = SavedWifiPointsPreferences;
		_wifiAccessPoints = new ObservableCollection<WirelessPointViewModel>();
		DataGrid.ItemsSource = _wifiAccessPoints;
		DataGrid.SelectionChanged += DataGrid_SelectionChanged;
		((FrameworkElement)this).Loaded += WirelessSetup_Loaded;
		((Selector)_encryptionComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)_encryptionComboBox).Items).Where((object a) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (WirelessEncryption)Enum.Parse(typeof(WirelessEncryption), (string)((FrameworkElement)(ComboBoxItem)a).Tag, ignoreCase: false) == WirelessEncryption.WPA2;
		}).Single();
		((FrameworkElement)this).LayoutUpdated += WirelessSetup_LayoutUpdated;
	}

	private void WirelessSetup_LayoutUpdated(object sender, EventArgs e)
	{
		if (((FrameworkElement)ButtonGrid).ActualWidth > 342.0)
		{
			((FrameworkElement)DataGrid).Width = ((FrameworkElement)ButtonGrid).ActualWidth;
		}
	}

	private void SaveWifiPreferences()
	{
		SavedWifiPointsPreferences = _savedWifiPoints;
	}

	private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		RefreshButtons();
	}

	private void RefreshButtons()
	{
		if (DataGrid.SelectedItems.Count > 0)
		{
			WirelessPointViewModel wirelessPointViewModel = (WirelessPointViewModel)DataGrid.SelectedItem;
			((Control)EditButton).IsEnabled = true;
			((Control)RemoveButton).IsEnabled = true;
			((Control)ConnectButton).IsEnabled = wirelessPointViewModel.WirelessState != WirelessState.Connected;
		}
		else
		{
			((Control)ConnectButton).IsEnabled = false;
			((Control)EditButton).IsEnabled = false;
			((Control)RemoveButton).IsEnabled = false;
		}
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = GeneralDialogs.WirelessDialogTitle;
	}

	private void WirelessSetup_Loaded(object sender, RoutedEventArgs e)
	{
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			RefreshWifiList();
		}
	}

	public void OnImportsSatisfied()
	{
	}

	private void Refresh_Click(object sender, RoutedEventArgs e)
	{
		RefreshWifiList();
	}

	private void RefreshWifiList()
	{
		if (_refreshing)
		{
			return;
		}
		_refreshing = true;
		ShowProgressBar(MessagesWarningsErrors.WirelessRefreshingAccessPointList);
		_wifiAccessPoints.Clear();
		foreach (WirelessPointViewModel savedWifiPoint in _savedWifiPoints)
		{
			_wifiAccessPoints.Add(new WirelessPointViewModel(WirelessState.Unavailable, savedWifiPoint.SSID, savedWifiPoint.Encrypted, savedWifiPoint.Password));
		}
		if (!DeviceModel.IsDeviceSelected)
		{
			ShowStatusGrid(MessagesWarningsErrors.WirelessNoBrickDetected);
			_refreshing = false;
			return;
		}
		DeviceModel.WifiTurnWifiAdapterOn((bool error, bool wifiAdapterConnected, bool wifiOn) =>
		{
			if (error)
			{
				ShowStatusGrid(MessagesWarningsErrors.WirelessCantReachBrick);
				_refreshing = false;
			}
			else if (!wifiAdapterConnected)
			{
				ShowStatusGrid(MessagesWarningsErrors.WirelessNoWifiAdapterDetected);
				_refreshing = false;
			}
			else if (!wifiOn)
			{
				ShowStatusGrid(MessagesWarningsErrors.WirelessErrorTurningWifiOn);
				_refreshing = false;
			}
			else
			{
				DeviceModel.WifiSearchForAccessPoints((List<AccessPoint> accessPointList) =>
				{
					if (accessPointList != null)
					{
						ChangeView(ViewType.MainView);
						_refreshing = false;
						RefreshVisualList(accessPointList);
					}
					else
					{
						ShowStatusGrid(MessagesWarningsErrors.WirelessSearchFailed);
						_refreshing = false;
					}
				});
			}
		});
	}

	private void ChangeView(ViewType viewType)
	{
		CollapseAll();
		switch (viewType)
		{
		case ViewType.MainView:
			((UIElement)_mainGrid).Visibility = (Visibility)0;
			RefreshButtons();
			break;
		case ViewType.StatusView:
			((UIElement)_statusGrid).Visibility = (Visibility)0;
			break;
		case ViewType.EnterPasswordView:
			((UIElement)_enterPasswordGrid).Visibility = (Visibility)0;
			break;
		case ViewType.AddEditView:
			((UIElement)_addEditGrid).Visibility = (Visibility)0;
			break;
		case ViewType.RemoveView:
			((UIElement)_removeGrid).Visibility = (Visibility)0;
			break;
		}
	}

	private void ShowProgressBar(string status)
	{
		_progressBarStatus.Text = status;
		((UIElement)_progressBarGrid).Visibility = (Visibility)0;
	}

	private void RefreshVisualList(List<AccessPoint> accessPointList)
	{
		_wifiAccessPoints.Clear();
		foreach (AccessPoint item in accessPointList.Distinct(new AccessPointComparer()))
		{
			_wifiAccessPoints.Add(new WirelessPointViewModel(WirelessState.Available, item.SSID, item.Encrypted, null));
		}
		foreach (WirelessPointViewModel wifiPoints in _savedWifiPoints)
		{
			ObservableCollection<WirelessPointViewModel> wifiAccessPoints = _wifiAccessPoints;
			Func<WirelessPointViewModel, bool> predicate = (WirelessPointViewModel a) => a.SSID == wifiPoints.SSID && a.Encrypted == wifiPoints.Encrypted;
			WirelessPointViewModel wirelessPointViewModel = wifiAccessPoints.Where(predicate).FirstOrDefault();
			if (wirelessPointViewModel == null)
			{
				_wifiAccessPoints.Add(new WirelessPointViewModel(WirelessState.Unavailable, wifiPoints.SSID, wifiPoints.Encrypted, wifiPoints.Password));
			}
			else
			{
				wirelessPointViewModel.Password = wifiPoints.Password;
			}
		}
	}

	private void ShowStatusGrid(string status)
	{
		_statusTextBlock.Text = status;
		ChangeView(ViewType.StatusView);
	}

	private void Connect_Click(object sender, RoutedEventArgs e)
	{
		if (DataGrid.SelectedItem != null)
		{
			WirelessPointViewModel wirelessPointViewModel = (WirelessPointViewModel)DataGrid.SelectedItem;
			if (wirelessPointViewModel.Encrypted && wirelessPointViewModel.Password == null)
			{
				((FrameworkElement)_enterPasswordGrid).DataContext = wirelessPointViewModel;
				ChangeView(ViewType.EnterPasswordView);
			}
			else
			{
				ConnectToAccessPoint(wirelessPointViewModel.SSID, wirelessPointViewModel.Password);
			}
		}
	}

	private void ConnectToAccessPoint(string name, string password)
	{
		if (!DeviceModel.IsDeviceSelected)
		{
			ShowStatusGrid(MessagesWarningsErrors.WirelessNoBrickDetected);
			return;
		}
		ShowProgressBar(string.Format(MessagesWarningsErrors.WirelessConnectingToMesage, name));
		DeviceModel.WifiConnectToAccessPoint(name, password, (bool success) =>
		{
			if (success)
			{
				foreach (WirelessPointViewModel wifiAccessPoint in _wifiAccessPoints)
				{
					if (wifiAccessPoint.WirelessState == WirelessState.Connected)
					{
						wifiAccessPoint.WirelessState = WirelessState.Available;
					}
				}
				WirelessPointViewModel point = _wifiAccessPoints.Where((WirelessPointViewModel a) => a.SSID == name).FirstOrDefault();
				if (point == null)
				{
					point = new WirelessPointViewModel(WirelessState.Connected, name, password == null, password);
					_wifiAccessPoints.Add(point);
				}
				else
				{
					point.WirelessState = WirelessState.Connected;
				}
				WirelessPointViewModel wirelessPointViewModel = _savedWifiPoints.Where((WirelessPointViewModel a) => a.SSID == point.SSID && a.Encrypted == point.Encrypted).FirstOrDefault();
				if (wirelessPointViewModel == null)
				{
					wirelessPointViewModel = new WirelessPointViewModel(WirelessState.Unavailable, point.SSID, point.Encrypted, point.Password);
					_savedWifiPoints.Add(wirelessPointViewModel);
				}
				else
				{
					wirelessPointViewModel.Password = point.Password;
				}
				SaveWifiPreferences();
				ChangeView(ViewType.MainView);
			}
			else
			{
				ShowStatusGrid(string.Format(MessagesWarningsErrors.WirelessErrorConnectingToNetwork, name));
			}
		});
	}

	private void _passwordEntryTextBox_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			EnterPasswordConnect();
		}
	}

	private void EnterPasswordConnect_Click(object sender, RoutedEventArgs e)
	{
		EnterPasswordConnect();
	}

	private void EnterPasswordConnect()
	{
		WirelessPointViewModel wirelessPointViewModel = (WirelessPointViewModel)((FrameworkElement)_enterPasswordGrid).DataContext;
		ChangeView(ViewType.MainView);
		ConnectToAccessPoint(wirelessPointViewModel.SSID, wirelessPointViewModel.Password);
		((FrameworkElement)_enterPasswordGrid).DataContext = null;
	}

	private void EnterPasswordCancel_Click(object sender, RoutedEventArgs e)
	{
		((FrameworkElement)_enterPasswordGrid).DataContext = null;
		ChangeView(ViewType.MainView);
	}

	private void CollapseAll()
	{
		((UIElement)_mainGrid).Visibility = (Visibility)1;
		((UIElement)_addEditGrid).Visibility = (Visibility)1;
		((UIElement)_SSIDTextBox).Visibility = (Visibility)1;
		((UIElement)_SSIDTextBlock).Visibility = (Visibility)1;
		((UIElement)_removeGrid).Visibility = (Visibility)1;
		((UIElement)_errorBadPasswordGrid).Visibility = (Visibility)1;
		((UIElement)_statusGrid).Visibility = (Visibility)1;
		((UIElement)_enterPasswordGrid).Visibility = (Visibility)1;
		((UIElement)_progressBarGrid).Visibility = (Visibility)1;
	}

	private void AddNetwork_Click(object sender, RoutedEventArgs e)
	{
		((Control)_addEditOkButton).IsEnabled = false;
		((Selector)_encryptionComboBox).SelectedIndex = 0;
		ChangeView(ViewType.AddEditView);
		((UIElement)_SSIDTextBox).Visibility = (Visibility)0;
		((TextBox)_SSIDTextBox).Text = string.Empty;
		_passwordTextBox.Text = string.Empty;
		((Control)_SSIDTextBox).Focus();
	}

	private void EditNetwork_Click(object sender, RoutedEventArgs e)
	{
		if (DataGrid.SelectedItem != null)
		{
			((TextBox)_SSIDTextBox).Text = string.Empty;
			_passwordTextBox.Text = string.Empty;
			WirelessPointViewModel wirelessPointViewModel = (WirelessPointViewModel)DataGrid.SelectedItem;
			((Selector)_encryptionComboBox).SelectedIndex = ((!wirelessPointViewModel.Encrypted) ? 1 : 0);
			((Control)_addEditOkButton).IsEnabled = !string.IsNullOrEmpty(wirelessPointViewModel.SSID);
			((FrameworkElement)_addEditGrid).DataContext = wirelessPointViewModel;
			ChangeView(ViewType.AddEditView);
			((UIElement)_SSIDTextBox).Visibility = (Visibility)0;
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((Control)_SSIDTextBox).Focus();
				((TextBox)_SSIDTextBox).SelectionStart = ((TextBox)_SSIDTextBox).Text.Length;
			}));
		}
	}

	private void RemoveNetwork_Click(object sender, RoutedEventArgs e)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (DataGrid.SelectedItem != null)
		{
			WirelessPointViewModel wirelessPointViewModel = (WirelessPointViewModel)DataGrid.SelectedItem;
			((FrameworkElement)_removeGrid).DataContext = wirelessPointViewModel;
			ChangeView(ViewType.RemoveView);
			if (wirelessPointViewModel.Encrypted)
			{
				_removePasswordRow.Height = new GridLength(1.0, (GridUnitType)0);
				_removePasswordMarginRow.Height = new GridLength(9.0, (GridUnitType)1);
			}
			else
			{
				_removePasswordRow.Height = new GridLength(0.0, (GridUnitType)1);
				_removePasswordMarginRow.Height = new GridLength(0.0, (GridUnitType)1);
			}
		}
	}

	private void _SSIDTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(((TextBox)sender).Text))
		{
			((Control)_addEditOkButton).IsEnabled = false;
		}
		else
		{
			((Control)_addEditOkButton).IsEnabled = true;
		}
	}

	private void _SSIDTextBox_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter && ((Control)_addEditOkButton).IsEnabled)
		{
			AddEditOk();
		}
	}

	private void _passwordTextBox_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter && ((Control)_addEditOkButton).IsEnabled)
		{
			AddEditOk();
		}
	}

	private void AddEditOk_Click(object sender, RoutedEventArgs e)
	{
		AddEditOk();
	}

	private void AddEditOk()
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		WirelessPointViewModel currentlyEditing = ((FrameworkElement)_addEditGrid).DataContext as WirelessPointViewModel;
		if (!string.IsNullOrEmpty(((TextBox)_SSIDTextBox).Text))
		{
			if (currentlyEditing == null)
			{
				string SSID = ((TextBox)_SSIDTextBox).Text;
				bool encrypted = (string)((FrameworkElement)(ComboBoxItem)((Selector)_encryptionComboBox).SelectedItem).Tag == "WPA2";
				string password;
				if (encrypted)
				{
					password = (string.IsNullOrEmpty(_passwordTextBox.Text) ? null : _passwordTextBox.Text);
				}
				else
				{
					password = null;
				}
				WirelessPointViewModel wirelessPointViewModel = _wifiAccessPoints.Where((WirelessPointViewModel a) => a.SSID == SSID && a.Encrypted == encrypted).FirstOrDefault();
				if (wirelessPointViewModel != null)
				{
					wirelessPointViewModel.Password = password;
					_savedWifiPoints.Add(new WirelessPointViewModel(WirelessState.Unavailable, SSID, encrypted, password));
				}
				else
				{
					_savedWifiPoints.Add(new WirelessPointViewModel(WirelessState.Unavailable, SSID, encrypted, password));
					_wifiAccessPoints.Add(new WirelessPointViewModel(WirelessState.Unavailable, SSID, encrypted, password));
				}
			}
			else
			{
				string text = ((TextBox)_SSIDTextBox).Text;
				bool flag = (string)((FrameworkElement)(ComboBoxItem)((Selector)_encryptionComboBox).SelectedItem).Tag == "WPA2";
				string password2;
				if (flag)
				{
					password2 = (string.IsNullOrEmpty(_passwordTextBox.Text) ? null : _passwordTextBox.Text);
				}
				else
				{
					password2 = null;
				}
				WirelessPointViewModel wirelessPointViewModel2 = _savedWifiPoints.Where((WirelessPointViewModel a) => a.SSID == currentlyEditing.SSID && a.Encrypted == currentlyEditing.Encrypted).FirstOrDefault();
				if (wirelessPointViewModel2 != null)
				{
					wirelessPointViewModel2.SSID = text;
					wirelessPointViewModel2.Password = password2;
					wirelessPointViewModel2.Encrypted = flag;
				}
				else
				{
					_savedWifiPoints.Add(new WirelessPointViewModel(WirelessState.Unavailable, text, flag, password2));
				}
				currentlyEditing.SSID = text;
				currentlyEditing.Password = password2;
				currentlyEditing.Encrypted = flag;
			}
		}
		SaveWifiPreferences();
		ChangeView(ViewType.MainView);
		((FrameworkElement)_addEditGrid).DataContext = null;
	}

	private void AddEditCancel_Click(object sender, RoutedEventArgs e)
	{
		ChangeView(ViewType.MainView);
		((FrameworkElement)_addEditGrid).DataContext = null;
	}

	private void _encryptionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (e.AddedItems.Count == 1)
		{
			string value = (string)((FrameworkElement)(ComboBoxItem)e.AddedItems[0]).Tag;
			WirelessEncryption encryption = (WirelessEncryption)Enum.Parse(typeof(WirelessEncryption), value, ignoreCase: false);
			UpdateWIFIKeyVisibility(encryption);
		}
	}

	private void UpdateWIFIKeyVisibility(WirelessEncryption encryption)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (encryption == WirelessEncryption.None)
		{
			wifiKeyRow.Height = new GridLength(0.0);
			wifiKeySpacerRow.Height = new GridLength(0.0);
		}
		else
		{
			wifiKeyRow.Height = new GridLength(1.0, (GridUnitType)0);
			wifiKeySpacerRow.Height = new GridLength(9.0);
		}
	}

	private void RemoveYes_Click(object sender, RoutedEventArgs e)
	{
		WirelessPointViewModel currentlyEditing = ((FrameworkElement)_removeGrid).DataContext as WirelessPointViewModel;
		WirelessPointViewModel wirelessPointViewModel = _savedWifiPoints.Where((WirelessPointViewModel a) => a.SSID == currentlyEditing.SSID && a.Encrypted == currentlyEditing.Encrypted).FirstOrDefault();
		if (wirelessPointViewModel != null)
		{
			_savedWifiPoints.Remove(wirelessPointViewModel);
			WirelessPointViewModel wirelessPointViewModel2 = _wifiAccessPoints.Where((WirelessPointViewModel a) => a.SSID == currentlyEditing.SSID && a.Encrypted == currentlyEditing.Encrypted).FirstOrDefault();
			if (wirelessPointViewModel2 != null)
			{
				_wifiAccessPoints.Remove(wirelessPointViewModel2);
			}
		}
		SaveWifiPreferences();
		ChangeView(ViewType.MainView);
		((FrameworkElement)_removeGrid).DataContext = null;
	}

	private void RemoveNo_Click(object sender, RoutedEventArgs e)
	{
		ChangeView(ViewType.MainView);
		((FrameworkElement)_removeGrid).DataContext = null;
	}

	private void BadPasswordOk_Click(object sender, RoutedEventArgs e)
	{
		SaveWifiPreferences();
		ChangeView(ViewType.MainView);
		((FrameworkElement)_removeGrid).DataContext = null;
	}

	private void BadPasswordCancel_Click(object sender, RoutedEventArgs e)
	{
		ChangeView(ViewType.MainView);
		((FrameworkElement)_removeGrid).DataContext = null;
	}

	private void StatusOk_Click(object sender, RoutedEventArgs e)
	{
		ChangeView(ViewType.MainView);
	}

	private void Close_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

}
