namespace NationalInstruments.PlatformFramework.Diagnostics;

public class TreeElementViewModelStats
{
	public string Label { get; set; }

	public int Value { get; set; }

	public TreeElementViewModelStats(string label, int value)
	{
		Label = label;
		Value = value;
	}
}
