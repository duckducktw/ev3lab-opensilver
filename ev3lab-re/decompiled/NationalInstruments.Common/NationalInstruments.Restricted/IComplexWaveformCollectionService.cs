using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IComplexWaveformCollectionService<TData>
{
	void LoadData(TData[] data, int channelCount, int recordCount, int sampleCount);

	void LoadData(TData[] data, int channelCount, int recordCount, int[] indexes, int[] lengths);

	TData[] GetData();
}
