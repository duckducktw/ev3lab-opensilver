using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
public class PasswordBoxSelectionContext : ControlRibbonContext
{
	public const string PasswordBoxPrefix = "Control";

	public override string ControlPrefix => "Control";
}
