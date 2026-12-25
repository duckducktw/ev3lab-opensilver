using System;
using System.Collections.Generic;
using System.IO;

namespace NationalInstruments.X3.Plugins.SoundEditor.NAudio;

public class WaveFileReader : WaveStream
{
	private WaveFormat waveFormat;

	private Stream waveStream;

	private bool ownInput;

	private long dataPosition;

	private long dataChunkLength;

	private List<RiffChunk> chunks = new List<RiffChunk>();

	public List<RiffChunk> ExtraChunks => chunks;

	public override WaveFormat WaveFormat => waveFormat;

	public override long Length => dataChunkLength;

	public long SampleCount
	{
		get
		{
			if (waveFormat.Encoding == WaveFormatEncoding.Pcm || waveFormat.Encoding == WaveFormatEncoding.Extensible || waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
			{
				return dataChunkLength / BlockAlign;
			}
			throw ErrorOut(new InvalidOperationException("Sample count is calculated only for the standard encodings"));
		}
	}

	public override long Position
	{
		get
		{
			return waveStream.Position - dataPosition;
		}
		set
		{
			lock (this)
			{
				value = Math.Min(value, Length);
				value -= value % waveFormat.BlockAlign;
				waveStream.Position = value + dataPosition;
			}
		}
	}

	public WaveFileReader(string waveFile)
		: this(File.OpenRead(waveFile))
	{
		ownInput = true;
	}

	public WaveFileReader(Stream inputStream)
	{
		waveStream = inputStream;
		WaveFileChunkReader waveFileChunkReader = new WaveFileChunkReader();
		waveFileChunkReader.ReadWaveHeader(inputStream);
		waveFormat = waveFileChunkReader.WaveFormat;
		dataPosition = waveFileChunkReader.DataChunkPosition;
		dataChunkLength = waveFileChunkReader.DataChunkLength;
		chunks = waveFileChunkReader.RiffChunks;
		Position = 0L;
	}

	public byte[] GetChunkData(RiffChunk chunk)
	{
		long position = waveStream.Position;
		waveStream.Position = chunk.StreamPosition;
		byte[] array = new byte[chunk.Length];
		waveStream.Read(array, 0, array.Length);
		waveStream.Position = position;
		return array;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && waveStream != null)
		{
			if (ownInput)
			{
				waveStream.Close();
			}
			waveStream = null;
		}
		base.Dispose(disposing);
	}

	public override int Read(byte[] array, int offset, int count)
	{
		if (count % waveFormat.BlockAlign != 0)
		{
			ErrorOut(new ArgumentException($"Must read complete blocks: requested {count}, block align is {WaveFormat.BlockAlign}"));
		}
		if (Position + count > dataChunkLength)
		{
			count = (int)(dataChunkLength - Position);
		}
		return waveStream.Read(array, offset, count);
	}

	public bool TryReadFloat(out float sampleValue)
	{
		sampleValue = 0f;
		if (waveFormat.BitsPerSample == 16)
		{
			byte[] array = new byte[2];
			int num = Read(array, 0, 2);
			if (num < 2)
			{
				return false;
			}
			sampleValue = (float)BitConverter.ToInt16(array, 0) / 32768f;
			return true;
		}
		if (waveFormat.BitsPerSample == 24)
		{
			byte[] array2 = new byte[4];
			int num2 = Read(array2, 0, 3);
			if (num2 < 3)
			{
				return false;
			}
			if (array2[2] > 127)
			{
				array2[3] = byte.MaxValue;
			}
			else
			{
				array2[3] = 0;
			}
			sampleValue = (float)BitConverter.ToInt32(array2, 0) / 8388608f;
			return true;
		}
		if (waveFormat.BitsPerSample == 32 && waveFormat.Encoding == WaveFormatEncoding.Extensible)
		{
			byte[] array3 = new byte[4];
			int num3 = Read(array3, 0, 4);
			if (num3 < 4)
			{
				return false;
			}
			sampleValue = (float)BitConverter.ToInt32(array3, 0) / 2.1474836E+09f;
			return true;
		}
		if (waveFormat.BitsPerSample == 32 && waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
		{
			byte[] array4 = new byte[4];
			int num4 = Read(array4, 0, 4);
			if (num4 < 4)
			{
				return false;
			}
			sampleValue = BitConverter.ToSingle(array4, 0);
			return true;
		}
		throw ErrorOut(new Exception("Only 16, 24 or 32 bit PCM or IEEE float audio data supported"));
	}

	private Exception ErrorOut(Exception error)
	{
		throw new Exception("SoundEditorCouldNotReadWAV");
	}
}
