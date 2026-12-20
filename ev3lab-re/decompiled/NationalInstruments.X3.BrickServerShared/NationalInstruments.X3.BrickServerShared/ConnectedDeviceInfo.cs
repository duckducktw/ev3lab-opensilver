using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.BrickServerShared;

public class ConnectedDeviceInfo
{
	public int BatteryLevel { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public bool SDCardPresent { get; set; }

	public bool RecoveryMode { get; set; }

	public bool BluetoothScanRunning { get; set; }

	public ConnectedDeviceInfo()
	{
		BatteryLevel = 0;
	}
}
