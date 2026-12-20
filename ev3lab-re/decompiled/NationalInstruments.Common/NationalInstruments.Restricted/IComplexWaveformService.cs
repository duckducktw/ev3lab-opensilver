using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IComplexWaveformService<TData>
{
	void LoadData(TData data);

	void LoadData(TData data, int sampleIndex, int sampleCount);
}
