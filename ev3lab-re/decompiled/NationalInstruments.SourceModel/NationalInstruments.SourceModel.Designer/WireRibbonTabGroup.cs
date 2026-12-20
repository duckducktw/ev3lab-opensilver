using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

[ExportContextualRibbonTabGroup("DefaultWireEditingContext")]
public class WireRibbonTabGroup : IContextualRibbonTabGroup
{
	public double ContextWeight => 0.5;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("DefaultWireEditingContext", "Wire Tools", Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		RibbonTab ribbonTab = new RibbonTab();
		ribbonTab.Header = "Configuration";
		ribbonTab.AddGroup(new WireContextualRibbonGroup());
		list.Add(ribbonTab);
		return list;
	}
}
