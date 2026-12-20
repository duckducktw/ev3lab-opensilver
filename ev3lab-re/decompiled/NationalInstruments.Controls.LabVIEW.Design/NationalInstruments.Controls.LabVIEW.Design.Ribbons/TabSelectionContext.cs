using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
public class TabSelectionContext : ControlRibbonContext
{
	public const string TabPrefix = "Control";

	public override string ControlPrefix => "Control";
}
