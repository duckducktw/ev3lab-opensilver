using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class ParsedDatalogFileDataSection
{
	public List<ParsedDatalogFileDataset> Datasets { get; set; }

	public ParsedDatalogFileDataSection(List<ParsedDatalogFileDataset> datasets)
	{
		Datasets = datasets;
	}
}
