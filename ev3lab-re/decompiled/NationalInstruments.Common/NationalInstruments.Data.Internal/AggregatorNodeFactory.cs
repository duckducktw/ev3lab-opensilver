namespace NationalInstruments.Data.Internal;

internal class AggregatorNodeFactory
{
	public static AggregatorNodeBase CreateNode(int startIndex, int endIndex, int childCount)
	{
		int num = endIndex - startIndex + 1;
		if (num < 2 * childCount)
		{
			return new AggregatorLeafNode(startIndex, endIndex, childCount);
		}
		return new AggregatorNode(startIndex, endIndex, childCount);
	}
}
