using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
public class ArcSelectionContext : ControlRibbonContext
{
	public const string ArcPrefix = "Control";

	public override string ControlPrefix => "Control";
}
