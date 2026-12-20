namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class ExHighlightInfo
{
	public int StartTickIndex { get; set; }

	public int EndTickIndex { get; set; }

	public int LastStartValue { get; set; }

	public int LastEndValue { get; set; }

	public bool IsRunning { get; set; }

	public bool HasRunSinceLastQuery
	{
		get
		{
			if (!IsRunning)
			{
				return RunsSinceLastQuery > 0;
			}
			return true;
		}
	}

	public int RunsSinceLastQuery { get; set; }

	public string SymbolPath { get; set; }

	public string VIName { get; set; }
}
