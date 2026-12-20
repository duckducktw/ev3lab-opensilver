using System;
using NationalInstruments.Data.Primitives;

namespace NationalInstruments.Data.Internal;

internal sealed class DisposedRawDataStore<TData> : RawDataStore<TData>
{
	private string _objectName;

	private string _message;

	public override int Size
	{
		get
		{
			throw GetException();
		}
	}

	public override BufferPool BufferPool
	{
		get
		{
			throw GetException();
		}
	}

	public override TData this[int index]
	{
		get
		{
			throw GetException();
		}
		set
		{
			throw GetException();
		}
	}

	public DisposedRawDataStore(string objectName, string message)
	{
		_objectName = objectName;
		_message = message;
	}

	public override void AddReference()
	{
		throw GetException();
	}

	public override void RemoveReference()
	{
		throw GetException();
	}

	public override void Touch()
	{
		throw GetException();
	}

	public override int IndexOf(TData item)
	{
		throw GetException();
	}

	public override RawDataStore<TData> Copy()
	{
		throw GetException();
	}

	protected override RawDataStore<TData> SliceCore(int startIndex, int length)
	{
		throw GetException();
	}

	public override RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
	{
		throw GetException();
	}

	public Exception GetException()
	{
		return new ObjectDisposedException(_objectName, _message);
	}
}
