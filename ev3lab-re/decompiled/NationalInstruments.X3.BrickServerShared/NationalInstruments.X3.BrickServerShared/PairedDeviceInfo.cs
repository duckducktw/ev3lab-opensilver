namespace NationalInstruments.X3.BrickServerShared;

public class PairedDeviceInfo
{
	public string Name { get; set; }

	public bool Paired { get; set; }

	public bool Connected { get; set; }

	public byte DeviceType { get; set; }
}
