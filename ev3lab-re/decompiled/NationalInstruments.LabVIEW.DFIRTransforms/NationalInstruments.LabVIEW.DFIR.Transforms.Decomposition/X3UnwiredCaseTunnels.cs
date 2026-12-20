using System;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public class X3UnwiredCaseTunnels : IDFIRTransform
{
	public void Execute(VirtualInstrument dfirVI)
	{
		if (dfirVI.Name.EndsWith(".ev3p", StringComparison.Ordinal))
		{
			CheckForUnwiredCaseTunnels(dfirVI);
		}
	}

	private void CheckForUnwiredCaseTunnels(Structure structure)
	{
		foreach (Diagram diagram in structure.Diagrams)
		{
			foreach (Node node in diagram.Nodes)
			{
				if (node is Structure structure2)
				{
					CheckForUnwiredCaseTunnels(structure2);
				}
			}
		}
		if (!(structure is CaseStructure))
		{
			return;
		}
		foreach (Tunnel tunnel in structure.Tunnels)
		{
			if (tunnel.Direction != Direction.Output)
			{
				continue;
			}
			foreach (Diagram diagram2 in structure.Diagrams)
			{
				Terminal terminalOn = tunnel.GetTerminalOn(diagram2, 0);
				if (!terminalOn.IsConnected)
				{
					Constant.Create(diagram2, terminalOn.DataType.CreateDefaultValue()).OutputTerminal.WireTo(terminalOn);
				}
			}
		}
	}
}
