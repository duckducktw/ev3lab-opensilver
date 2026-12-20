using System;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class BlockDefinitionEventArgs : EventArgs
{
	public BlockDefinition BlockDefinition { get; private set; }

	public BlockDefinitionEventArgs(BlockDefinition blockDef)
	{
		BlockDefinition = blockDef;
	}
}
