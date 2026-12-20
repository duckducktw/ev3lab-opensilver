namespace NationalInstruments.X3.BrickServerShared;

public class DataLogPortConfigInfo
{
	public string DataSetId { get; set; }

	public string Port { get; set; }

	public byte SensorID { get; set; }

	public byte ModeID { get; set; }

	public bool ReadSI { get; set; }
}
