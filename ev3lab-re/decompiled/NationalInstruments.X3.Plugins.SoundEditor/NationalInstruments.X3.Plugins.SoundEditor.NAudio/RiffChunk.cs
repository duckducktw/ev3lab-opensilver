using System;
using System.Text;

namespace NationalInstruments.X3.Plugins.SoundEditor.NAudio;

public class RiffChunk
{
	private int identifier;

	private int length;

	private long streamPosition;

	public int Identifier => identifier;

	public string IdentifierAsString
	{
		get
		{
			byte[] bytes = BitConverter.GetBytes(identifier);
			return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
		}
	}

	public int Length => length;

	public long StreamPosition => streamPosition;

	public RiffChunk(int identifier, int length, long streamPosition)
	{
		this.identifier = identifier;
		this.length = length;
		this.streamPosition = streamPosition;
	}
}
