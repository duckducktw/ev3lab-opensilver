using System.IO;
using NationalInstruments.X3.Plugins.SoundEditor.NAudio;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class WaveFileReader : AudioFileReader
{
	public static readonly WaveFileReader only = new WaveFileReader();

	private WaveFileReader()
	{
	}

	public CustomAudioFormat CopyStream(Stream fs, Stream sink)
	{
		NationalInstruments.X3.Plugins.SoundEditor.NAudio.WaveFileReader waveFileReader = new NationalInstruments.X3.Plugins.SoundEditor.NAudio.WaveFileReader(fs);
		waveFileReader.TransferBytes(sink, waveFileReader.Length);
		return new CustomAudioFormat(waveFileReader.WaveFormat.BitsPerSample, waveFileReader.WaveFormat.Channels, waveFileReader.WaveFormat.SampleRate);
	}
}
