namespace NationalInstruments.X3.Plugins.SoundEditor;

public interface IntStream
{
	int Length { get; }

	uint? ReadNext();

	void seekTo(int loc);
}
