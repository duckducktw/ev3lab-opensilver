using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
public class ArraySelectionContext : ControlRibbonContext
{
	public const string ArrayPrefix = "Control";

	public override string ControlPrefix => "Control";
}
