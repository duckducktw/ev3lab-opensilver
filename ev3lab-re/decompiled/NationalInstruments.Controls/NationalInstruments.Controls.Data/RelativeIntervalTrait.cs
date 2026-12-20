using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public sealed class RelativeIntervalTrait : Trait
{
	private readonly double _relativeInterval;

	public double RelativeInterval => _relativeInterval;

	public RelativeIntervalTrait(TraitScope scope, double relativeInterval)
		: base(scope)
	{
		scope.GuardParam("scope").Satisfies(scope.IsBufferScope || scope.EndIndex.HasValue, "Scope must be a non-empty range or buffer scope.", new object[0]);
		relativeInterval.GuardParam("relativeInterval").NotSpecialValue();
		_relativeInterval = relativeInterval;
	}

	protected override Trait SliceCore(TraitScope newScope, int offset)
	{
		if (!newScope.IsEmptyScope)
		{
			return new RelativeIntervalTrait(newScope, _relativeInterval);
		}
		return null;
	}

	protected override int GetLocalHashCode()
	{
		double relativeInterval = _relativeInterval;
		return relativeInterval.GetHashCode();
	}

	protected override bool LocalEquals(Trait other)
	{
		RelativeIntervalTrait relativeIntervalTrait = other.AssertType<RelativeIntervalTrait>(new string[0]);
		return _relativeInterval == relativeIntervalTrait._relativeInterval;
	}

	public override string ToString()
	{
		return "{0} RelativeInterval {1}".FormatWithCurrentCulture(Scope, _relativeInterval);
	}
}
