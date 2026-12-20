using System.Collections.Generic;

namespace NationalInstruments.Data.Internal;

internal abstract class AggregatorNodeBase
{
	private readonly int _childCount;

	private readonly int _startIndex;

	private readonly int _endIndex;

	public int ChildCount => _childCount;

	public int StartIndex => _startIndex;

	public int EndIndex => _endIndex;

	protected AggregatorNodeBase(int startIndex, int endIndex, int childCount)
	{
		_endIndex = endIndex;
		_childCount = childCount;
		_startIndex = startIndex;
	}

	public abstract AggregatorNodeBase AddTrait(Trait trait);

	public abstract AggregatorNodeBase Query<TData>(Buffer<TData> buffer, TraitQueryOptions queryOptions, out IEnumerable<Trait> traits);
}
