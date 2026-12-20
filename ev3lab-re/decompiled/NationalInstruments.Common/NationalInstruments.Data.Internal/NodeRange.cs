namespace NationalInstruments.Data.Internal;

internal class NodeRange
{
	public int Start { get; private set; }

	public int End { get; private set; }

	public NodeRange(int start, int end)
	{
		Start = start;
		End = end;
	}
}
