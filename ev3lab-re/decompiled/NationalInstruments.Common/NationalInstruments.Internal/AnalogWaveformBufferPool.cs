using NationalInstruments.Data;

namespace NationalInstruments.Internal;

internal sealed class AnalogWaveformBufferPool : BufferPool
{
	internal AnalogWaveformBufferPool()
	{
	}

	public Buffer<TData> CreateBuffer<TData>(AnalogData<TData> dataStore)
	{
		return CreateBuffer(dataStore, Unit.None);
	}

	public WritableBuffer<TData> CreateWritableBuffer<TData>(AnalogData<TData> dataStore)
	{
		return new WritableBuffer<TData>(dataStore, Unit.None);
	}
}
