namespace NationalInstruments.X3.Model.Block;

public class HardwareModeInfo
{
	public string Name { get; set; }

	public int ID { get; set; }

	public string Unit { get; set; }

	private HardwareModeInfo()
	{
	}

	public HardwareModeInfo(string name, int id, string unit)
	{
		Name = name;
		ID = id;
		Unit = unit;
	}
}
