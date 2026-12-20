using System;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class PolyGroupCategoryEventArgs : EventArgs
{
	public ModeSelectorCategory Category { get; private set; }

	public PolyGroupCategoryEventArgs(ModeSelectorCategory category)
	{
		Category = category;
	}
}
