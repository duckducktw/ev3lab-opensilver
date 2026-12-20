using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportContextualRibbonTabGroup("BD_CREATE")]
public class VIDiagramAttachedRibbon : IContextualRibbonTabGroup
{
	public double ContextWeight => 0.5;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("BD_CREATE", "Node Tools", Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		RibbonTab ribbonTab = new RibbonTab();
		ribbonTab.Header = "Configuration";
		RibbonTab ribbonTab2 = ribbonTab;
		ribbonTab2.AddGroup(new CreateFromTerminalRibbonGroup());
		list.Add(ribbonTab2);
		return list;
	}
}
