namespace NationalInstruments.X3.Plugins.SoundEditor;

public interface Resampler
{
	void Resample(SampleSource source, SampleSink sink, double factor);
}
