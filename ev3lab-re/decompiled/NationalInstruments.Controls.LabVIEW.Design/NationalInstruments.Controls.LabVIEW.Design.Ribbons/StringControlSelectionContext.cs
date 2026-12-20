using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
public class StringControlSelectionContext : ControlRibbonContext
{
	public const string StringPrefix = "Control";

	public override string ControlPrefix => "Control";
}
