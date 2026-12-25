namespace NationalInstruments.X3.Plugins.SoundEditor.NAudio;

public interface IWaveProvider
{
	WaveFormat WaveFormat { get; }

	int Read(byte[] buffer, int offset, int count);
}
