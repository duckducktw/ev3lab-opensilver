using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public abstract class ReplacePortsListPolicy
{
	public List<string> Ports { get; set; }

	public abstract void Apply(List<string> portsList);
}
