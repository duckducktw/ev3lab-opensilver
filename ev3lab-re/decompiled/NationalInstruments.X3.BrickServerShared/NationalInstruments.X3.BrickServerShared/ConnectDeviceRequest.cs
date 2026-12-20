using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.BrickServerShared;

public class ConnectDeviceRequest : BrickServerRequest
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public string DeviceID { get; set; }

	public string DesiredTransport { get; set; }

	public string BluetoothPasskey { get; set; }
}
