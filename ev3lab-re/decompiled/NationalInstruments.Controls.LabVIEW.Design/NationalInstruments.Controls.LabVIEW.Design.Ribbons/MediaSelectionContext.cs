using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
public class MediaSelectionContext : ControlRibbonContext
{
	public const string MediaPrefix = "Control";

	public override string ControlPrefix => "Control";
}
