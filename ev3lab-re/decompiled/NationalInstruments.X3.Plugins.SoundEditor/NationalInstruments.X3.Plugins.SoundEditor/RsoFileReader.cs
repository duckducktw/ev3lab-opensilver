using System.IO;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class RsoFileReader : AudioFileReader
{
	public static readonly RsoFileReader only = new RsoFileReader();

	private RsoFileReader()
	{
	}

	public CustomAudioFormat CopyStream(Stream fs, Stream sink)
	{
		fs.ReadByte();
		fs.ReadByte();
		int num = (fs.ReadByte() << 8) + fs.ReadByte();
		int samplesPerSecond = (fs.ReadByte() << 8) + fs.ReadByte();
		fs.ReadByte();
		fs.ReadByte();
		fs.TransferBytes(sink, num);
		return new CustomAudioFormat(8, 1, samplesPerSecond);
	}
}
