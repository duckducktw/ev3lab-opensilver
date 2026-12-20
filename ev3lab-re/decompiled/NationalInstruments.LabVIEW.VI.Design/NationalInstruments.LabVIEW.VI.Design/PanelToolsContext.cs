using System.Collections.Generic;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportContextualRibbonTabGroup("FrontPanelEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
public class PanelToolsContext : IContextualRibbonTabGroup
{
	public double ContextWeight => 0.5;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup(VIXamlDocumentEditControl.FrontPanelEditingContext, "Panel Tools", Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)233, (byte)115));
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		RibbonTab ribbonTab = new RibbonTab();
		ribbonTab.SetName("Configuration");
		list.Add(ribbonTab);
		ribbonTab = new RibbonTab();
		ribbonTab.SetName("Design");
		list.Add(ribbonTab);
		return list;
	}
}
