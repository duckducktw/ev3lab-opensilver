using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[ExportContextualRibbonTabGroup("ControlSelectionContext")]
public class ShapeSelectionContext : ControlRibbonContext
{
	public const string ShapePrefix = "Control";

	public override string ControlPrefix => "Control";
}
