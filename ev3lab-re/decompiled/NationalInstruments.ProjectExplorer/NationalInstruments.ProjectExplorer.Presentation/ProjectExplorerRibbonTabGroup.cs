using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.Presentation;

[ExportContextualRibbonTabGroup("PROJECTEXPLORER_CONTEXT")]
public class ProjectExplorerRibbonTabGroup : IContextualRibbonTabGroup
{
	public double ContextWeight => 1.0;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("PROJECTEXPLORER_CONTEXT", "Project Explorer", Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		RibbonTab ribbonTab = new RibbonTab();
		ribbonTab.SetName("Selected Item");
		return new RibbonTab[1] { ribbonTab };
	}
}
