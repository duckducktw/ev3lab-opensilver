using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
public class GridSelectionContext : ControlRibbonContext
{
	public const string GridPrefix = "Control";

	public override string ControlPrefix => "Control";
}
