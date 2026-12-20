using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("GraphSubToolsContext")]
public class GraphSubToolsContext : IContextualRibbonTabGroup
{
	public double ContextWeight => 0.6;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("GraphSubToolsContext", "Graph Sub Tools", Colors.Yellow);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		RibbonTab ribbonTab = new RibbonTab();
		ribbonTab.Text = "Axes";
		list.Add(ribbonTab);
		ribbonTab = new RibbonTab();
		ribbonTab.Text = "Cursors";
		list.Add(ribbonTab);
		ribbonTab = new RibbonTab();
		ribbonTab.Text = "Plots";
		list.Add(ribbonTab);
		return list;
	}
}
