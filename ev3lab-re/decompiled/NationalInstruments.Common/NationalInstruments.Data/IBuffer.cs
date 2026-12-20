using System;

namespace NationalInstruments.Data;

public interface IBuffer : IIndicateDisposed, IDisposable
{
	Type DataType
	{
		[AccessibleAfterDispose]
		get;
	}

	int Size
	{
		[AccessibleAfterDispose]
		get;
	}

	Unit Unit
	{
		[AccessibleAfterDispose]
		get;
	}

	TraitSet Traits
	{
		[AccessibleAfterDispose]
		get;
	}

	IBuffer GetReadable();

	IBuffer GetReadable(Func<Trait, Trait> traitFilter);

	IBuffer Slice(int startIndex, int length);

	IBuffer Slice(int startIndex, int length, Func<Trait, Trait> traitFilter);
}
