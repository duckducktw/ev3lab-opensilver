using System;
using System.Windows.Media;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class CustomAudioFormat
{
	public int BitsPerSample { get; private set; }

	public int Channels { get; private set; }

	public int SamplesPerSecond { get; private set; }

	public int BytesPerSample => BitsPerSample / 8;

	public int BlockSize => BytesPerSample * Channels;

	public int BytesPerSecond => BlockSize * SamplesPerSecond;

	public CustomAudioFormat(int bitsPerSample, int channels, int samplesPerSecond)
	{
		if (channels != 2 && channels != 1)
		{
			throw new ArgumentException("SoundEditorChannelError");
		}
		if (bitsPerSample != 32 && bitsPerSample != 16 && bitsPerSample != 8)
		{
			throw new ArgumentException("SoundEditorBitsPerSampleError");
		}
		BitsPerSample = bitsPerSample;
		Channels = channels;
		SamplesPerSecond = samplesPerSecond;
	}

	// OpenSilver/WASM port: Silverlight AudioFormat is unavailable on browser
	public CustomAudioFormat(object format)
		: this(8, 1, 44100)
	{
	}

	public long AlignToBlock(long v)
	{
		return v / BlockSize * BlockSize;
	}

	public string getWaveFormatEx()
	{
		string text = 1.convert16();
		text += Channels.convert16();
		text += SamplesPerSecond.convert32();
		text += BytesPerSample.convert32();
		text += BlockSize.convert16();
		text += BitsPerSample.convert16();
		return text + 0.convert16();
	}
}
