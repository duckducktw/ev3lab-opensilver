using System;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal sealed class EmptyDataStore<TData> : RawDataStore<TData>
{
	public static readonly RawDataStore<TData> Instance = new EmptyDataStore<TData>();

	public override TData this[int index]
	{
		get
		{
			throw ExceptionBuilderBase.IndexOutOfRange();
		}
		set
		{
			throw ExceptionBuilderBase.IndexOutOfRange();
		}
	}

	public override int Size => 0;

	public override BufferPool BufferPool => null;

	private EmptyDataStore()
	{
	}

	public override void AddReference()
	{
	}

	public override void RemoveReference()
	{
	}

	public override RawDataStore<TData> Copy()
	{
		return this;
	}

	public override int IndexOf(TData item)
	{
		return -1;
	}

	public override RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
	{
		return EmptyDataStore<TResult>.Instance;
	}

	public override RawDataStore<TResult> Transform<TResult>(Func<TData, int, TResult> transformer)
	{
		return EmptyDataStore<TResult>.Instance;
	}

	public override string ToString()
	{
		return "Empty";
	}
}
