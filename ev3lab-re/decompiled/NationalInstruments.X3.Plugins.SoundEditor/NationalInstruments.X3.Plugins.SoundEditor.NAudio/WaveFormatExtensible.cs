using System;
using System.IO;
using System.Runtime.InteropServices;

namespace NationalInstruments.X3.Plugins.SoundEditor.NAudio;

[StructLayout(LayoutKind.Sequential, Pack = 2)]
public class WaveFormatExtensible : WaveFormat
{
	private short wValidBitsPerSample;

	private int dwChannelMask;

	private Guid subFormat;

	public Guid SubFormat => subFormat;

	private WaveFormatExtensible()
	{
	}

	public WaveFormatExtensible(int rate, int bits, int channels)
		: base(rate, bits, channels)
	{
		waveFormatTag = WaveFormatEncoding.Extensible;
		extraSize = 22;
		wValidBitsPerSample = (short)bits;
		for (int i = 0; i < channels; i++)
		{
			dwChannelMask |= 1 << i;
		}
		if (bits == 32)
		{
			subFormat = AudioMediaSubtypes.MEDIASUBTYPE_IEEE_FLOAT;
		}
		else
		{
			subFormat = AudioMediaSubtypes.MEDIASUBTYPE_PCM;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(wValidBitsPerSample);
		writer.Write(dwChannelMask);
		byte[] array = subFormat.ToByteArray();
		writer.Write(array, 0, array.Length);
	}

	public override string ToString()
	{
		return string.Format("{0} wBitsPerSample:{1} dwChannelMask:{2} subFormat:{3} extraSize:{4}", new object[5]
		{
			base.ToString(),
			wValidBitsPerSample,
			dwChannelMask,
			subFormat,
			extraSize
		});
	}
}
