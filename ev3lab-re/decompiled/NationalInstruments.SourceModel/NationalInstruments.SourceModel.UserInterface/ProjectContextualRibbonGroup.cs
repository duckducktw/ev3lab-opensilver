using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Resources;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.UserInterface;

[ExportContextualRibbonTabGroup("PROJECT_CONTEXT")]
public class ProjectContextualRibbonGroup : IContextualRibbonTabGroup
{
	public double ContextWeight => 1.0;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("PROJECT_CONTEXT", NationalInstruments.SourceModel.Resources.ProjectContextualRibbonGroup.DisplayName, Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		RibbonTab ribbonTab = new RibbonTab();
		ribbonTab.SetName(NationalInstruments.SourceModel.Resources.ProjectContextualRibbonGroup.SelectedItem);
		return new RibbonTab[1] { ribbonTab };
	}
}
