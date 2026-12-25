using System;
using System.Collections.Generic;
using System.IO;

namespace NationalInstruments.X3.Plugins.SoundEditor.NAudio;

internal class WaveFileChunkReader
{
	private WaveFormat waveFormat;

	private long dataChunkPosition;

	private long dataChunkLength;

	private List<RiffChunk> riffChunks;

	private bool strictMode;

	private bool isRf64;

	private bool storeAllChunks;

	private long riffSize;

	public WaveFormat WaveFormat => waveFormat;

	public long DataChunkPosition => dataChunkPosition;

	public long DataChunkLength => dataChunkLength;

	public List<RiffChunk> RiffChunks => riffChunks;

	public WaveFileChunkReader()
	{
		storeAllChunks = true;
		strictMode = false;
	}

	private int mmioStringToFOURCC(string s)
	{
		char[] array = new char[4] { ' ', ' ', ' ', ' ' };
		byte[] array2 = new byte[4];
		for (int i = 0; i < s.Length && i < 4; i++)
		{
			array[i] = s[i];
		}
		for (int j = 0; j < 4; j++)
		{
			array2[j] = (byte)array[j];
		}
		return BitConverter.ToInt32(array2, 0);
	}

	public void ReadWaveHeader(Stream stream)
	{
		dataChunkPosition = -1L;
		waveFormat = null;
		riffChunks = new List<RiffChunk>();
		dataChunkLength = 0L;
		BinaryReader binaryReader = new BinaryReader(stream);
		ReadRiffHeader(binaryReader);
		riffSize = binaryReader.ReadUInt32();
		if (binaryReader.ReadInt32() != mmioStringToFOURCC("WAVE"))
		{
			ErrorOut("Not a WAVE file - no WAVE header");
		}
		if (isRf64)
		{
			ReadDs64Chunk(binaryReader);
		}
		int num = mmioStringToFOURCC("data");
		int num2 = mmioStringToFOURCC("fmt ");
		long num3 = Math.Min(riffSize + 8, stream.Length);
		while (stream.Position <= num3 - 8)
		{
			int num4 = binaryReader.ReadInt32();
			int num5 = binaryReader.ReadInt32();
			if (num4 == num)
			{
				dataChunkPosition = stream.Position;
				if (!isRf64)
				{
					dataChunkLength = num5;
				}
				stream.Position += num5;
				continue;
			}
			if (num4 == num2)
			{
				waveFormat = WaveFormat.FromFormatChunk(binaryReader, num5);
				string name = Enum.GetName(typeof(WaveFormatEncoding), waveFormat.Encoding);
				if (!name.ToUpperInvariant().Contains("PCM"))
				{
					ErrorOut("Not a PCM format");
				}
				continue;
			}
			if (num5 < 0 || num5 > stream.Length - stream.Position)
			{
				if (!strictMode)
				{
				}
				break;
			}
			if (storeAllChunks)
			{
				riffChunks.Add(GetRiffChunk(stream, num4, num5));
			}
			stream.Position += num5;
		}
		if (waveFormat == null)
		{
			ErrorOut("Invalid WAV file - No fmt chunk found");
		}
		if (dataChunkPosition == -1)
		{
			ErrorOut("Invalid WAV file - No data chunk found");
		}
	}

	private void ReadDs64Chunk(BinaryReader reader)
	{
		int num = mmioStringToFOURCC("ds64");
		int num2 = reader.ReadInt32();
		if (num2 != num)
		{
			ErrorOut("Invalid RF64 WAV file - No ds64 chunk found");
		}
		int num3 = reader.ReadInt32();
		riffSize = reader.ReadInt64();
		dataChunkLength = reader.ReadInt64();
		reader.ReadInt64();
		reader.ReadBytes(num3 - 24);
	}

	private void ErrorOut(string error)
	{
		throw new Exception("SoundEditorCouldNotReadWAV");
	}

	private static RiffChunk GetRiffChunk(Stream stream, int chunkIdentifier, int chunkLength)
	{
		return new RiffChunk(chunkIdentifier, chunkLength, stream.Position);
	}

	private void ReadRiffHeader(BinaryReader br)
	{
		int num = br.ReadInt32();
		if (num == mmioStringToFOURCC("RF64"))
		{
			isRf64 = true;
		}
		else if (num != mmioStringToFOURCC("RIFF"))
		{
			throw new FormatException("Not a WAVE file - no RIFF header");
		}
	}
}
