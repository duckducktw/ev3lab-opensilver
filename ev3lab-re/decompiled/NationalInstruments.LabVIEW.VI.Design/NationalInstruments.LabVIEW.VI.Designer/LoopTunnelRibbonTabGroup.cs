using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Designer;

[WhenActiveContextualRibbonTabGroupAlias("BD_CREATE")]
[ExportContextualRibbonTabGroup("LoopTunnelEditingContext")]
public class LoopTunnelRibbonTabGroup : IContextualRibbonTabGroup
{
	public double ContextWeight => 0.5;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("LoopTunnelEditingContext", "Loop Tunnel Tools", Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		list.Add(new LoopTunnelRibbon());
		return list;
	}
}
