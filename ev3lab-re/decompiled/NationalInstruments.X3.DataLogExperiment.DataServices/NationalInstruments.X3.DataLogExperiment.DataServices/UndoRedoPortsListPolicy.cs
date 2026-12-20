using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class UndoRedoPortsListPolicy : ReplacePortsListPolicy
{
	public UndoRedoPortsListPolicy(List<string> ports)
	{
		Ports = ports;
	}

	public override void Apply(List<string> portsList)
	{
		if (Ports == null)
		{
			return;
		}
		portsList.Clear();
		foreach (string port in Ports)
		{
			portsList.Add(port);
		}
	}
}
