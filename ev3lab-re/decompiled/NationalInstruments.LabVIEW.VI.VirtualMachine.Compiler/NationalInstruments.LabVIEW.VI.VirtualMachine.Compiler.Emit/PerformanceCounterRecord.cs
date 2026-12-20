namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class PerformanceCounterRecord
{
	public string SourceId { get; set; }

	public DataBuilder PerformanceCounter { get; set; }

	public PerformanceCounterRecord(DataBuilder db, string sourceId)
	{
		SourceId = sourceId;
		PerformanceCounter = db;
	}
}
