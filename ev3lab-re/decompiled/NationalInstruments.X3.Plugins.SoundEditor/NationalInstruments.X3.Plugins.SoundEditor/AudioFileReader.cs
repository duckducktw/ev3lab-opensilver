using System.IO;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public interface AudioFileReader
{
	CustomAudioFormat CopyStream(Stream source, Stream sink);
}
