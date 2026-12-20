using System;
using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IComplexWaveformService2<TData>
{
	int Capacity { get; }

	event EventHandler<WaveformChangedEventArgs<TData>> Changed;

	void LoadData(TData[] data);

	void LoadData(TData[] data, int sampleIndex, int sampleCount);

	ArraySegment<TData> RequestBuffer(int requestedSize);

	ArraySegment<TData> GetBuffer();

	void OnDataChanged(int sampleIndex, int sampleCount);
}
