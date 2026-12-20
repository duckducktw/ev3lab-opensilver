using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Threading;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater;

namespace NationalInstruments.X3.X3VI.Design;

[PartMetadata("ForRootCatalog", null)]
[Export]
public class UpdateTimer
{
	private const int RestartBrickTimerInterval = 500;

	private int _restartTimerCounter;

	private DispatcherTimer _restartBrickTimer;

	private FirmwareUpdater _parent;

	private DeviceModel MyDeviceModel { get; set; }

	public DispatcherTimer RestartBrickTimer
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			if (_restartBrickTimer == null)
			{
				_restartBrickTimer = new DispatcherTimer();
			}
			return _restartBrickTimer;
		}
		private set
		{
			_restartBrickTimer = value;
		}
	}

	public bool WaitingForBrickRestart { get; set; }

	public string TempSerialNumber { get; set; }

	public bool RestartTimerCounterMessageShown { get; set; }

	public UpdateTimer(FirmwareUpdater parent)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		_parent = parent;
		DispatcherTimer val = new DispatcherTimer();
		val.Interval = new TimeSpan(0, 0, 0, 0, 500);
		_restartBrickTimer = val;
		_restartBrickTimer.Tick += RestartBrickTimer_Tick;
	}

	public void Start(bool showMessage)
	{
		RestartBrickTimer.Start();
		_restartTimerCounter = 0;
		RestartTimerCounterMessageShown = showMessage;
	}

	public void StopRestartTimer()
	{
		if (_restartBrickTimer != null)
		{
			_parent.Downloading.IsIndeterminate = false;
			WaitingForBrickRestart = false;
			TempSerialNumber = null;
			_restartBrickTimer.Stop();
			_parent.Refresh();
		}
	}

	private void RestartBrickTimer_Tick(object sender, EventArgs e)
	{
		_restartTimerCounter += 500;
		if (_parent.Closing)
		{
			StopRestartTimer();
		}
		else if (MyDeviceModel.IsDeviceSelected && MyDeviceModel.IsRecoveryMode)
		{
			_parent.StartUpdatingFirmware(null);
			_parent.Downloading.IsIndeterminate = false;
			WaitingForBrickRestart = false;
			TempSerialNumber = null;
			_restartBrickTimer.Stop();
			_parent.Refresh();
		}
		if (_restartTimerCounter > 30000)
		{
			ShowFirmwareUpdateFailedErrorMessage();
		}
	}

	public void ShowFirmwareUpdateFailedErrorMessage()
	{
		if (!RestartTimerCounterMessageShown)
		{
			MessageDialog.ShowError((UIElement)(object)new FirmwareRestartError());
			RestartTimerCounterMessageShown = true;
		}
	}

	public void RestartBrickIntoFirmwareUpdateMode(DeviceModel deviceModel)
	{
		if (deviceModel != null)
		{
			MyDeviceModel = deviceModel;
			WaitingForBrickRestart = true;
			TempSerialNumber = MyDeviceModel.ConnectedDevice.SerialNumber;
			_parent.Downloading.IsIndeterminate = true;
			MyDeviceModel.RestartBrickIntoFirmwareUpdateMode();
			Start(showMessage: false);
		}
	}
}
