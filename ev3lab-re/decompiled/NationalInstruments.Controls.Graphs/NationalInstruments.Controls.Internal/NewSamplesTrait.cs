using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class NewSamplesTrait : Trait
{
	private readonly int _count;

	public int Count => _count;

	public NewSamplesTrait(int count)
		: base(TraitScope.BufferScope)
	{
		count.GuardParam("count").GreaterThanZero();
		_count = count;
	}

	protected override bool LocalEquals(Trait other)
	{
		NewSamplesTrait newSamplesTrait = other.AssertType<NewSamplesTrait>(new string[0]);
		return newSamplesTrait.Count == Count;
	}

	protected override int GetLocalHashCode()
	{
		return Count.GetHashCode();
	}

	protected override Trait SliceCore(TraitScope scope, int offset)
	{
		if (!scope.IsBufferScope)
		{
			return null;
		}
		return this;
	}

	public override string ToString()
	{
		return "{0} New Samples: {1}".FormatWithCurrentCulture(Scope, Count);
	}
}
