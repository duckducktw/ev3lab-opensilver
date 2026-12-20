using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
public class RingSelectionContext : ControlRibbonContext
{
	public const string RingPrefix = "Control";

	public override string ControlPrefix => "Control";
}
