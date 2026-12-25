using System;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public struct MinMax
{
	private uint min;

	private uint max;

	public uint Min => min;

	public uint Max => max;

	public MinMax(uint both)
	{
		min = (max = both);
	}

	public MinMax(uint minimum, uint maximum)
	{
		min = minimum;
		max = maximum;
	}

	public MinMax Compose(MinMax other)
	{
		return new MinMax(Math.Min(min, other.min), Math.Max(max, other.max));
	}

	public MinMax Compose(uint num)
	{
		return new MinMax(Math.Min(min, num), Math.Max(max, num));
	}

	public override string ToString()
	{
		return "[" + min + "," + max + "]";
	}
}
