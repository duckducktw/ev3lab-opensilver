using NationalInstruments.Controls.LabVIEW.Design.Ribbons;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design;

[ExportContextualRibbonTabGroup("ControlSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
public class NumericSelectionContext : ControlRibbonContext
{
	internal const string Prefix = "Control";

	public override string ControlPrefix => "Control";
}
