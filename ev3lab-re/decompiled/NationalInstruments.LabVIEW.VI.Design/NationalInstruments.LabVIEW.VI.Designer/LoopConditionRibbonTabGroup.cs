using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Designer;

[ExportContextualRibbonTabGroup("LoopConditionEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("BD_CREATE")]
public class LoopConditionRibbonTabGroup : IContextualRibbonTabGroup
{
	public double ContextWeight => 0.5;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("LoopConditionEditingContext", "Stop Condition Tools", Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		list.Add(new LoopConditionRibbon());
		return list;
	}
}
