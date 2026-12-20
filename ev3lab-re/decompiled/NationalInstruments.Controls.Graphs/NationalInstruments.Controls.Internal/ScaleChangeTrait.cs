using NationalInstruments.Data;

namespace NationalInstruments.Controls.Internal;

internal class ScaleChangeTrait : Trait
{
	public static readonly ScaleChangeTrait Zero = new ScaleChangeTrait(0.0, 0.0);

	private double _minimumDelta;

	private double _maximumDelta;

	public double MinimumDelta => _minimumDelta;

	public double MaximumDelta => _maximumDelta;

	public ScaleChangeTrait(double minimumDelta, double maximumDelta)
		: base(TraitScope.BufferScope)
	{
		_minimumDelta = minimumDelta;
		_maximumDelta = maximumDelta;
	}

	protected override bool LocalEquals(Trait other)
	{
		ScaleChangeTrait scaleChangeTrait = other.AssertType<ScaleChangeTrait>(new string[0]);
		if (MinimumDelta == scaleChangeTrait.MinimumDelta)
		{
			return MaximumDelta == scaleChangeTrait.MaximumDelta;
		}
		return false;
	}

	protected override int GetLocalHashCode()
	{
		int hashCode = MinimumDelta.GetHashCode();
		return ((hashCode << 5) + hashCode) ^ MaximumDelta.GetHashCode();
	}

	protected override Trait SliceCore(TraitScope scope, int offset)
	{
		return null;
	}
}
