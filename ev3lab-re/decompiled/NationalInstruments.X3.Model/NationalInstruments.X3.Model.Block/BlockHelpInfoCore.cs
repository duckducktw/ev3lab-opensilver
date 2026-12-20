using System;

namespace NationalInstruments.X3.Model.Block;

public abstract class BlockHelpInfoCore
{
	public string LinkingPolyGroupName { get; set; }

	public Guid PolyGroupInMemoryGuid { get; set; }

	public string ModeName { get; set; }
}
