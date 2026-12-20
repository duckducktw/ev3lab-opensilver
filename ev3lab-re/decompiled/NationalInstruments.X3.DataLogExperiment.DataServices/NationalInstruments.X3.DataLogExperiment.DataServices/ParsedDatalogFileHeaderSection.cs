using System;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class ParsedDatalogFileHeaderSection
{
	public double SampleIntervalMS { get; set; }

	public double DurationMS { get; set; }

	public string[] Sensors { get; set; }

	public DateTime TimeStamp { get; set; }

	public ParsedDatalogFileHeaderSection(double sampleIntervalMS, double durationMS, string[] sensors, DateTime timeStamp)
	{
		SampleIntervalMS = sampleIntervalMS;
		DurationMS = durationMS;
		Sensors = sensors;
		TimeStamp = timeStamp;
	}
}
