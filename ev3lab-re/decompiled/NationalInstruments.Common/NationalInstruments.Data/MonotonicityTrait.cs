using System.Collections.Generic;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public sealed class MonotonicityTrait : Trait
{
	private readonly Monotonicity _privateBackingFieldForProperty_Monotonicity;

	private static readonly MonotonicityTrait[] _streamTraits = new MonotonicityTrait[3];

	public Monotonicity Monotonicity => _privateBackingFieldForProperty_Monotonicity;

	public static MonotonicityTrait StreamIncreasing => GetStreamTrait(Monotonicity.Increasing);

	public static MonotonicityTrait StreamDecreasing => GetStreamTrait(Monotonicity.Decreasing);

	public static MonotonicityTrait StreamNonMonotonic => GetStreamTrait(Monotonicity.NonMonotonic);

	public bool IsMonotonic => Monotonicity != Monotonicity.NonMonotonic;

	private MonotonicityTrait(TraitScope scope, Monotonicity monotonicity)
		: base(scope)
	{
		monotonicity.GuardParam("monotonicity").EnumIsDefined();
		_privateBackingFieldForProperty_Monotonicity = monotonicity;
	}

	public static Monotonicity GetMonotonicity(TraitSet traits)
	{
		traits.GuardParam("traits").NotNull();
		TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
		traitQueryOptions.TraitType = typeof(MonotonicityTrait);
		traitQueryOptions.Scope = TraitScope.BufferScope;
		traitQueryOptions.ScopeComparison = ScopeComparison.ContainedBy;
		TraitQueryOptions query = traitQueryOptions;
		using (IEnumerator<Trait> enumerator = traits.GetTraits(query).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				MonotonicityTrait monotonicityTrait = (MonotonicityTrait)enumerator.Current;
				return monotonicityTrait.Monotonicity;
			}
		}
		return Monotonicity.NonMonotonic;
	}

	public static MonotonicityTrait GetTrait(TraitScope scope, Monotonicity monotonicity)
	{
		scope.GuardParam("scope").NotEmpty();
		monotonicity.GuardParam("monotonicity").EnumIsDefined();
		return scope.IsStreamScope ? GetStreamTrait(monotonicity) : new MonotonicityTrait(scope, monotonicity);
	}

	public override string ToString()
	{
		return "{0} {1}{2}".FormatWithCurrentCulture(Scope, IsMonotonic ? "Monotonic" : "", Monotonicity);
	}

	protected override Trait SliceCore(TraitScope newScope, int offset)
	{
		if (!newScope.IsEmptyScope)
		{
			return GetTrait(newScope, Monotonicity);
		}
		return null;
	}

	protected override bool LocalEquals(Trait other)
	{
		MonotonicityTrait monotonicityTrait = other.AssertType<MonotonicityTrait>(new string[0]);
		return Monotonicity == monotonicityTrait.Monotonicity;
	}

	protected override int GetLocalHashCode()
	{
		return Monotonicity.GetHashCode();
	}

	private static MonotonicityTrait GetStreamTrait(Monotonicity monotoncity)
	{
		if (_streamTraits[(int)monotoncity] == null)
		{
			_streamTraits[(int)monotoncity] = new MonotonicityTrait(TraitScope.StreamScope, monotoncity);
		}
		return _streamTraits[(int)monotoncity];
	}
}
