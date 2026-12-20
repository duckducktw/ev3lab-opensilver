namespace NationalInstruments.X3.BrickServerShared;

public class AvailableDeviceInfo
{
	public bool Connected { get; set; }

	public bool RecoveryMode { get; set; }

	public string AvailableTransports { get; set; }

	public string ConnectedTransport { get; set; }

	public string SerialNumber { get; set; }

	public string Name { get; set; }

	public string PhysicalBrickType { get; set; }

	public string ResourceId { get; set; }

	public string RuntimeType { get; set; }

	public string TransportState { get; set; }
}
