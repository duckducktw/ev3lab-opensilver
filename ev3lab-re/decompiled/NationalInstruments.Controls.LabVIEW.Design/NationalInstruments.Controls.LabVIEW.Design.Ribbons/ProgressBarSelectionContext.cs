using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[ExportContextualRibbonTabGroup("ControlSelectionContext")]
public class ProgressBarSelectionContext : ControlRibbonContext
{
	public const string ProgressBarPrefix = "Control";

	public override string ControlPrefix => "Control";
}
