using System;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class DumbResampler : Resampler
{
	public void Resample(SampleSource source, SampleSink sink, double factor)
	{
		double num = 0.0;
		if (factor > 1.0)
		{
			throw new ArgumentException("factor must be <= 1");
		}
		while (true)
		{
			int num2 = source();
			if (num2 == -1)
			{
				break;
			}
			double num3 = num + factor;
			if ((int)num3 != (int)num)
			{
				sink((byte)num2);
			}
			num = num3;
		}
	}
}
