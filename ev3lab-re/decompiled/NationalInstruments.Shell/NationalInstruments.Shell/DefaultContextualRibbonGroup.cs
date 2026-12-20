using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

[ExportContextualRibbonTabGroup("SELECTED_ITEM_CONTEXT")]
public class DefaultContextualRibbonGroup : IContextualRibbonTabGroup
{
	public double ContextWeight => 1.0;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("SELECTED_ITEM_CONTEXT", "Properties", Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		RibbonTab ribbonTab = new RibbonTab();
		ribbonTab.SetName("Properties");
		return new RibbonTab[1] { ribbonTab };
	}
}
