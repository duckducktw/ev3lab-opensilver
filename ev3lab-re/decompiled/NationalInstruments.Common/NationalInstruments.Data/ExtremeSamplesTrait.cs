using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

[TraitFactory(typeof(ExtremeSamplesTraitFactory))]
public sealed class ExtremeSamplesTrait : IndicesTrait
{
	private readonly int[] _minimumIndices;

	private readonly int[] _maximumIndices;

	private readonly int _hash;

	public IEnumerable<int> MinimumIndices => IndicesTrait.GetIndices(Scope, _minimumIndices);

	public IEnumerable<int> MaximumIndices => IndicesTrait.GetIndices(Scope, _maximumIndices);

	public ExtremeSamplesTrait(TraitScope scope, int minimumIndex, int maximumIndex)
		: this(scope, new int[1] { minimumIndex }, new int[1] { maximumIndex })
	{
		minimumIndex.GuardParam("minimumIndex").IndexInRange(scope);
		maximumIndex.GuardParam("maximumIndex").IndexInRange(scope);
	}

	public ExtremeSamplesTrait(TraitScope scope, IEnumerable<int> minimumIndices, IEnumerable<int> maximumIndices)
		: this(scope, IndicesTrait.ValidateIndices(scope, "minimumIndices", minimumIndices), IndicesTrait.ValidateIndices(scope, "maximumIndices", maximumIndices))
	{
	}

	private ExtremeSamplesTrait(TraitScope scope, int[] minimumIndices, int[] maximumIndices)
		: base(scope)
	{
		_minimumIndices = minimumIndices;
		_maximumIndices = maximumIndices;
		IndicesTrait.UpdateHashCode(_minimumIndices, ref _hash);
		IndicesTrait.UpdateHashCode(_maximumIndices, ref _hash);
	}

	protected override bool LocalEquals(Trait other)
	{
		ExtremeSamplesTrait extremeSamplesTrait = other.AssertType<ExtremeSamplesTrait>(new string[0]);
		int hash = _hash;
		if (hash.Equals(extremeSamplesTrait._hash) && Enumerable.SequenceEqual(_minimumIndices, extremeSamplesTrait._minimumIndices))
		{
			return Enumerable.SequenceEqual(_maximumIndices, extremeSamplesTrait._maximumIndices);
		}
		return false;
	}

	protected override int GetLocalHashCode()
	{
		return _hash;
	}

	protected override Trait SliceCore(TraitScope newScope, int offset)
	{
		int[] indices = _minimumIndices;
		int[] indices2 = _maximumIndices;
		if (!IndicesTrait.RetargetIndices(ref indices, newScope, offset) || !IndicesTrait.RetargetIndices(ref indices2, newScope, offset))
		{
			return null;
		}
		return new ExtremeSamplesTrait(newScope, indices, indices2);
	}
}
