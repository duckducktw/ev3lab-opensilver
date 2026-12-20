using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
public class ListBoxSelectionContext : ControlRibbonContext
{
	public const string ListBoxPrefix = "Control";

	public override string ControlPrefix => "Control";
}
