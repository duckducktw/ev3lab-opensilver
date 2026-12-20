namespace NationalInstruments.X3.Model.Block;

public class NEWHardwareModeInfo
{
	public string Name { get; set; }

	public string AlternativeName { get; set; }

	public int ID { get; set; }

	public string Unit { get; set; }

	public double RangeMin { get; set; }

	public double RangeMax { get; set; }

	public bool IsAccumulator { get; set; }

	public int DataloggingModeID { get; set; }

	public int DataloggingDatasetIndex { get; set; }

	private NEWHardwareModeInfo()
	{
	}

	public NEWHardwareModeInfo(string name, string alternativeName, int id, string unit, double rangeMin, double rangeMax, bool isAccumulator, int dataloggingModeID, int dataloggingDatasetIndex)
	{
		Name = name;
		AlternativeName = alternativeName;
		ID = id;
		Unit = unit;
		RangeMin = rangeMin;
		RangeMax = rangeMax;
		IsAccumulator = isAccumulator;
		DataloggingModeID = dataloggingModeID;
		DataloggingDatasetIndex = dataloggingDatasetIndex;
	}
}
