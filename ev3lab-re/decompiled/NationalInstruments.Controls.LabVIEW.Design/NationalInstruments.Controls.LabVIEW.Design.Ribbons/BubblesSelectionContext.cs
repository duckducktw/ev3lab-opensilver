using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[ExportContextualRibbonTabGroup("ControlSelectionContext")]
public class BubblesSelectionContext : ControlRibbonContext
{
	public const string BubblesPrefix = "Control";

	public override string ControlPrefix => "Control";
}
