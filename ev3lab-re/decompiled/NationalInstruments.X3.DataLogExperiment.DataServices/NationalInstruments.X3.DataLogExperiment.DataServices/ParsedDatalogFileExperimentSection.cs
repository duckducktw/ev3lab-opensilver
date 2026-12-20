namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class ParsedDatalogFileExperimentSection
{
	public ParsedDatalogFileHeaderSection HeaderSection { get; set; }

	public ParsedDatalogFileDataSection DataSection { get; set; }

	public double CalculatedDuration
	{
		get
		{
			double num = 1.0;
			if (DataSection.Datasets != null && DataSection.Datasets.Count > 0)
			{
				num = (double)(DataSection.Datasets[0].Size - 1) * HeaderSection.SampleIntervalMS / 1000.0;
				if (num == 0.0)
				{
					num = 1.0;
				}
			}
			return num;
		}
	}

	public bool IsValid
	{
		get
		{
			if (HeaderSection != null)
			{
				return (DataSection.Datasets != null) & (DataSection.Datasets.Count > 0);
			}
			return false;
		}
	}

	public ParsedDatalogFileExperimentSection(ParsedDatalogFileHeaderSection header, ParsedDatalogFileDataSection data)
	{
		HeaderSection = header;
		DataSection = data;
	}
}
