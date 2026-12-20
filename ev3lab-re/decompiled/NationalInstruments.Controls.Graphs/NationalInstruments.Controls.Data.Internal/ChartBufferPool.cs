using NationalInstruments.Data;

namespace NationalInstruments.Controls.Data.Internal;

internal class ChartBufferPool : BufferPool
{
	public static readonly ChartBufferPool Instance = new ChartBufferPool();

	private ChartBufferPool()
	{
	}

	public static Buffer<TData> CreateChartBuffer<TData>(ChartDataStore<TData> dataStore, Unit unit)
	{
		return Instance.CreateBuffer(dataStore, unit);
	}
}
