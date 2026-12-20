using System.Collections.Generic;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Shell;

public interface IContextualRibbonTabGroup
{
	double ContextWeight { get; }

	RibbonContextualTabGroup CreateEditingContext();

	IEnumerable<RibbonTab> CreateTabs();
}
