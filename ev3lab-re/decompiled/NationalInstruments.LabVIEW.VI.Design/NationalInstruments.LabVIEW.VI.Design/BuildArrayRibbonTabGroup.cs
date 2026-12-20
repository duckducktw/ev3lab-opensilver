using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[WhenActiveContextualRibbonTabGroupAlias("BD_CREATE")]
[ExportContextualRibbonTabGroup("BuildArrayEditingContext")]
public class BuildArrayRibbonTabGroup : IContextualRibbonTabGroup
{
	public double ContextWeight => 0.5;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("BuildArrayEditingContext", "Build Array Tools", Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		list.Add(new BuildArrayRibbonGroup());
		return list;
	}
}
