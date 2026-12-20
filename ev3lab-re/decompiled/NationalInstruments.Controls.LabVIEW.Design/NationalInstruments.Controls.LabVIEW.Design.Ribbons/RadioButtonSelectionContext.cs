using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
public class RadioButtonSelectionContext : ControlRibbonContext
{
	public const string ButtonPrefix = "Control";

	public override string ControlPrefix => "Control";
}
