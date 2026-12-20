using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public class BufferCollection<TData> : IEnumerable<Buffer<TData>>, IEnumerable
{
	private readonly Buffer<TData>[] _data;

	public int Count => _data.Length;

	public Buffer<TData> this[int index] => _data[index];

	public BufferCollection(params Buffer<TData>[] data)
		: this(data, false)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Collection encapsulates nested generic type.")]
	public BufferCollection(IEnumerable<Buffer<TData>> data)
		: this(data.GuardParam("data").NotNull().Value.ToArray(), true)
	{
	}

	protected BufferCollection()
	{
		_data = Default<Buffer<TData>>.EmptyArray;
	}

	public override string ToString()
	{
		if (_data.Length != 0)
		{
			return "{0}: Count={1}".FormatWithCurrentCulture(GetType().GetDisplayName(), Count);
		}
		return "Empty";
	}

	public IEnumerator<Buffer<TData>> GetEnumerator()
	{
		IEnumerable<Buffer<TData>> data = _data;
		return data.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private BufferCollection(Buffer<TData>[] data, bool safe)
	{
		data.GuardParam("data").NotNull().NoNullElements();
		if (safe)
		{
			_data = data;
			return;
		}
		_data = new Buffer<TData>[data.Length];
		data.CopyTo(_data, 0);
	}
}
