using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.Model;

public class OscilloscopePortConfigInfo
{
	public string DataSetId { get; set; }

	public string Port { get; set; }

	public BlockDefinition BlockDefinition { get; set; }

	public bool ReadSI { get; set; }
}
