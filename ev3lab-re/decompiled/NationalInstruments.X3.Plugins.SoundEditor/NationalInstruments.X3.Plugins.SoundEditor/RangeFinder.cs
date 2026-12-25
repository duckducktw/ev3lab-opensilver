using System;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class RangeFinder
{
	private class MinMaxAggregationTemplate : AggregationTemplate<MinMax>
	{
		private IntStream stream;

		public MinMaxAggregationTemplate(IntStream source)
		{
			stream = source;
		}

		public MinMax Compose(MinMax agg1, MinMax agg2)
		{
			return agg1.Compose(agg2);
		}

		public MinMax Aggregate(int startIndex, int endIndex)
		{
			stream.seekTo(startIndex);
			MinMax result = new MinMax(stream.ReadNext().Value);
			for (int i = startIndex + 1; i <= endIndex; i++)
			{
				result = result.Compose(stream.ReadNext().Value);
			}
			return result;
		}
	}

	private AssociativeAggregator<MinMax> _aggregator;

	private IntStream _stream;

	public RangeFinder(IntStream backing)
	{
		_stream = backing;
		_aggregator = new AssociativeAggregator<MinMax>(new MinMaxAggregationTemplate(backing));
	}

	public MinMax GetMinMax(int start, int end)
	{
		if (end >= _stream.Length)
		{
			throw new ArgumentException("Stream is not long enough.");
		}
		return _aggregator.ComputeAggregation(start, end);
	}
}
