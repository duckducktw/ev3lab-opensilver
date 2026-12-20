using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IDigitalWaveformService
{
	event DigitalWaveformChangedEventHandler Changed;

	void LoadData(DigitalState[,] data);

	DigitalState[,] GetData();
}
