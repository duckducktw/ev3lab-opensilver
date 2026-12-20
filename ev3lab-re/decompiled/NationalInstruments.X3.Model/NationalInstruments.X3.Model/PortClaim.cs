using System;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.Model;

public class PortClaim
{
	public string Port { get; set; }

	public double Value { get; set; }

	public PortClaimerPortStatus PortStatus { get; set; }

	public bool IsPortClaimed => PortStatus != PortClaimerPortStatus.NotConfigured;

	public PortDirection PortDirection
	{
		get
		{
			if (string.Compare(PortClaimerModel.GetPorts(Port), "A", StringComparison.Ordinal) >= 0)
			{
				return PortDirection.Output;
			}
			return PortDirection.Input;
		}
	}

	public BlockDefinition Block { get; set; }

	public PortClaim(string port, PortClaimerPortStatus portStatus, BlockDefinition block)
	{
		Port = port;
		PortStatus = portStatus;
		Value = 0.0;
		Block = block;
	}

	public void Clear()
	{
		Value = 0.0;
		PortStatus = PortClaimerPortStatus.NotConfigured;
		Block = null;
	}

	public bool IsPortClaimValid(string port, PolyGroup hardwarePolyGroup)
	{
		if (!IsPortClaimed)
		{
			return true;
		}
		if (hardwarePolyGroup.Hardware != null && hardwarePolyGroup.Hardware.EV3AutoID == "-1")
		{
			return true;
		}
		if (hardwarePolyGroup.IsMatchingPolyGroup(Block.PolyGroup))
		{
			return true;
		}
		return false;
	}
}
