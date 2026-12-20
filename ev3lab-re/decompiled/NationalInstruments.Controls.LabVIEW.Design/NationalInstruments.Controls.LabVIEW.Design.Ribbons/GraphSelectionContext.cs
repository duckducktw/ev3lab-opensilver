using System.Collections.ObjectModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportContextualRibbonTabGroup("GraphSelectionContext")]
public class GraphSelectionContext : ControlRibbonContext
{
	public const string GraphPrefix = "Graph";

	private ReadOnlyCollection<string> _tabNames = new ReadOnlyCollection<string>(new string[3] { "Axes", "Cursors", "Plots" });

	public override string ControlPrefix => "Graph";

	public override ReadOnlyCollection<string> TabNames => _tabNames;
}
