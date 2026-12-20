namespace NationalInstruments.Data;

public sealed class IndexBufferTrait : Trait
{
	public static readonly IndexBufferTrait Instance = new IndexBufferTrait();

	private IndexBufferTrait()
		: base(TraitScope.BufferScope)
	{
	}

	protected override Trait SliceCore(TraitScope newScope, int offset)
	{
		return null;
	}

	protected override bool LocalEquals(Trait other)
	{
		return other is IndexBufferTrait;
	}

	protected override int GetLocalHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return "Index Buffer";
	}
}
