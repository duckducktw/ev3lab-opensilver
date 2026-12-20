using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class SelectedChangedArgs : EventArgs
{
	public IEnumerable<IDesignerItem> SelectedItems { get; private set; }

	public SelectedChangedArgs(IEnumerable<IDesignerItem> items)
	{
		SelectedItems = items;
	}
}
