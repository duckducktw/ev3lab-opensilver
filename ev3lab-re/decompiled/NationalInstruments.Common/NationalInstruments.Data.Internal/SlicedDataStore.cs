using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal sealed class SlicedDataStore<TData> : RawDataStore<TData>
{
	private readonly RawDataStore<TData> _dataStore;

	private readonly int _startIndex;

	private readonly int _length;

	public override int Size => _length;

	public override BufferPool BufferPool => _dataStore.BufferPool;

	public override TData this[int index]
	{
		get
		{
			index.GuardParam("index").IndexInRange(_length);
			return _dataStore[_startIndex + index];
		}
		set
		{
			index.GuardParam("index").IndexInRange(_length);
			Invalidate();
			_dataStore[_startIndex + index] = value;
		}
	}

	public SlicedDataStore(RawDataStore<TData> dataStore, int startIndex, int length)
		: base(new RawDataStore[1] { dataStore })
	{
		_dataStore = dataStore;
		_startIndex = startIndex;
		_length = length;
		AddReference();
	}

	public override void AddReference()
	{
		_dataStore.AddReference();
	}

	public override void RemoveReference()
	{
		_dataStore.RemoveReference();
	}

	public override RawDataStore<TData> Copy()
	{
		return new SlicedDataStore<TData>(_dataStore.Copy(), _startIndex, _length);
	}

	protected override RawDataStore<TData> SliceCore(int startIndex, int length)
	{
		return _dataStore.Slice(_startIndex + startIndex, length);
	}
}
