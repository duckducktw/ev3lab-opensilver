using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class ParsedDatalogFileDataset
{
	public int Size => XValues.Count;

	public List<double> XValues { get; private set; }

	public List<double> YValues { get; private set; }

	public ParsedDatalogFileDataset()
	{
		XValues = new List<double>();
		YValues = new List<double>();
	}

	public void AddPoint(double x, double y)
	{
		XValues.Add(x);
		YValues.Add(y);
	}
}
