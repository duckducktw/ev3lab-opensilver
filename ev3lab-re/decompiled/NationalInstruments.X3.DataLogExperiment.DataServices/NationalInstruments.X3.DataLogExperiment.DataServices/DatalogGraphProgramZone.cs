namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogGraphProgramZone
{
	public bool IsEnabled { get; set; }

	public string VIName { get; set; }

	public DatalogGraphProgramZoneIndex Index { get; set; }

	public DatalogGraphProgramZone(DatalogGraphProgramZoneIndex index)
	{
		VIName = string.Empty;
		Index = index;
	}
}
