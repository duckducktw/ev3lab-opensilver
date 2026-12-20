using System;
using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IAnalogWaveformService<TData>
{
	void LoadData(TData data);

	void LoadData(TData data, int sampleIndex, int sampleCount);
}
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IAnalogWaveformService
{
	void LoadData(Array data, Type sampleType);

	void LoadData(Array data, Type sampleType, int sampleIndex, int sampleCount);
}
