using System.Collections.ObjectModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[WhenActiveContextualRibbonTabGroupAlias("AppearanceGroupAlias")]
[ExportContextualRibbonTabGroup("IntensityGraphSelectionContext")]
[WhenActiveContextualRibbonTabGroupAlias("FrontPanelEditingContext")]
public class IntensityGraphSelectionContext : ControlRibbonContext
{
	public const string IntensityGraphPrefix = "IntensityGraph";

	private ReadOnlyCollection<string> _tabNames = new ReadOnlyCollection<string>(new string[2] { "Axes", "Color Scale" });

	public override string ControlPrefix => "IntensityGraph";

	public override ReadOnlyCollection<string> TabNames => _tabNames;
}
