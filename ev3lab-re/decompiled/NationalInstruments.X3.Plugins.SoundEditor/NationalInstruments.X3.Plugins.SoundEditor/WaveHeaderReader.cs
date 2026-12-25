using System;
using System.IO;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class WaveHeaderReader
{
	public Stream DataStream { get; set; }

	public long Size { get; private set; }

	public CustomAudioFormat Format { get; private set; }

	public void ParseHeader()
	{
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		DoRead(array2);
		string text = array2.AsString().ToLowerInvariant();
		if ("riff" != text)
		{
			ErrorOut();
		}
		DoRead(array2);
		uint num = BitConverter.ToUInt32(array2, 0);
		DoRead(array2);
		text = array2.AsString().ToLowerInvariant();
		if ("wave" != text)
		{
			ErrorOut();
		}
		DoRead(array2);
		text = array2.AsString().ToLowerInvariant();
		if ("fmt " != text)
		{
			ErrorOut();
		}
		DoRead(array2);
		int num2 = BitConverter.ToInt32(array2, 0);
		if (num2 != 16 && num2 != 18 && num2 != 40)
		{
			ErrorOut();
		}
		DoRead(array);
		short num3 = BitConverter.ToInt16(array, 0);
		if (num3 != 1 && num3 != -2)
		{
			ErrorOut();
		}
		DoRead(array);
		int channels = BitConverter.ToInt16(array, 0);
		DoRead(array2);
		int samplesPerSecond = BitConverter.ToInt32(array2, 0);
		DoRead(array2);
		DoRead(array);
		DoRead(array);
		int bitsPerSample = BitConverter.ToInt16(array, 0);
		DoRead(array2);
		text = array2.AsString().ToLowerInvariant();
		if ("data" != text)
		{
			try
			{
				AdvanceToDataTag();
			}
			catch
			{
				ErrorOut();
			}
		}
		DoRead(array2);
		uint num4 = BitConverter.ToUInt32(array2, 0);
		Format = new CustomAudioFormat(bitsPerSample, channels, samplesPerSecond);
		Size = num4;
	}

	private void AdvanceToDataTag()
	{
		while (true)
		{
			char c = DoReadByte();
			if (c != 'd')
			{
				continue;
			}
			char c2 = DoReadByte();
			if (c2 != 'a')
			{
				continue;
			}
			char c3 = DoReadByte();
			if (c3 == 't')
			{
				char c4 = DoReadByte();
				if (c4 == 'a')
				{
					break;
				}
			}
		}
	}

	private void DoRead(byte[] b)
	{
		int num = DataStream.Read(b, 0, b.Length);
		if (num != b.Length)
		{
			ErrorOut();
		}
	}

	private char DoReadByte()
	{
		int num = DataStream.ReadByte();
		if (num == -1)
		{
			ErrorOut();
		}
		return (char)num;
	}

	private void ErrorOut()
	{
		throw new Exception("SoundEditorCouldNotReadWAV");
	}
}
