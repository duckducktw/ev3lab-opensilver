using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class ParsedDatalogFile
{
	public List<ParsedDatalogFileExperimentSection> Experiments { get; private set; }

	public List<ParsedDatalogFileDataset> AllDatasets
	{
		get
		{
			List<ParsedDatalogFileDataset> list = new List<ParsedDatalogFileDataset>();
			foreach (ParsedDatalogFileExperimentSection experiment in Experiments)
			{
				foreach (ParsedDatalogFileDataset dataset in experiment.DataSection.Datasets)
				{
					list.Add(dataset);
				}
			}
			return list;
		}
	}

	public int NumberOfDatasets => CalculateNumberOfDatasets();

	public int MaxDatasetSize => CalculateMaxDatasetSize();

	public ParsedDatalogFile()
	{
		Experiments = new List<ParsedDatalogFileExperimentSection>();
	}

	public void AddExperiment(ParsedDatalogFileExperimentSection experiment)
	{
		Experiments.Add(experiment);
	}

	private int CalculateNumberOfDatasets()
	{
		int num = 0;
		foreach (ParsedDatalogFileExperimentSection experiment in Experiments)
		{
			num += experiment.DataSection.Datasets.Count;
		}
		return num;
	}

	private int CalculateMaxDatasetSize()
	{
		int num = 0;
		foreach (ParsedDatalogFileExperimentSection experiment in Experiments)
		{
			if (experiment.DataSection.Datasets.Count > 0 && experiment.DataSection.Datasets[0].Size > num)
			{
				num = experiment.DataSection.Datasets[0].Size;
			}
		}
		return num;
	}
}
