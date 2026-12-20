using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[WhenActiveContextualRibbonTabGroupAlias("BD_CREATE")]
[ExportContextualRibbonTabGroup("DataAccessorEditingContext")]
public class DataAccessorRibbonTabGroup : IContextualRibbonTabGroup
{
	public double ContextWeight => 0.5;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup("DataAccessorEditingContext", "Terminal Tools", Colors.Orange);
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		list.Add(new DataAccessorRibbon());
		return list;
	}
}
