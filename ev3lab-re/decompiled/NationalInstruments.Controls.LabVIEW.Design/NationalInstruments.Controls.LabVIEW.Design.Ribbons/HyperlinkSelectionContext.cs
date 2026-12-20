using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
public class HyperlinkSelectionContext : ControlRibbonContext
{
	public const string HyperlinkPrefix = "Control";

	public override string ControlPrefix => "Control";
}
