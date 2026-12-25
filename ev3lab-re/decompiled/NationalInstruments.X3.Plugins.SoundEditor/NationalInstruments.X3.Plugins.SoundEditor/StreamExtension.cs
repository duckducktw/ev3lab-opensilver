using System;
using System.IO;
using NationalInstruments.X3.Plugins.SoundEditor.NAudio;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public static class StreamExtension
{
	public static void TransferBytes(this Stream fs, Stream sink, long remaining)
	{
		byte[] array = new byte[256];
		while (remaining > 0)
		{
			int num = (int)Math.Min(array.Length, remaining);
			int num2 = fs.Read(array, 0, num);
			if (num != num2)
			{
				remaining = 0L;
			}
			sink.Write(array, 0, num2);
			remaining -= num2;
		}
	}

	public static void TransferBytes(this NationalInstruments.X3.Plugins.SoundEditor.NAudio.WaveFileReader fs, Stream sink, long remaining)
	{
		byte[] array = new byte[256 * fs.WaveFormat.BlockAlign];
		while (remaining > 0)
		{
			int num = (int)Math.Min(array.Length, remaining);
			int num2 = fs.Read(array, 0, num);
			if (num != num2)
			{
				remaining = 0L;
			}
			sink.Write(array, 0, num2);
			remaining -= num2;
		}
	}

	public static void WriteBytes(this Stream fs, Stream sink, long remaining)
	{
		byte[] array = new byte[256];
		while (remaining > 0)
		{
			int num = (int)Math.Min(array.Length, remaining);
			int num2 = sink.Read(array, 0, num);
			if (num != num2)
			{
				remaining = 0L;
			}
			fs.Write(array, 0, num2);
			remaining -= num2;
		}
	}
}
