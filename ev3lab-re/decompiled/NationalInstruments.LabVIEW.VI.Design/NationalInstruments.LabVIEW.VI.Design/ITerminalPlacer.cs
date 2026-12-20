using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public interface ITerminalPlacer
{
	ParameterCallDirection PlacedTerminalCallDirection { get; set; }

	UIElement OnDragOver(TerminalDisplayToolItem visual, Point parentPosition, Point position);

	void PlaceTerminal(TerminalDisplayToolItem visual, Point position);

	void RemoveTerminal(TerminalDisplayToolItem visual);
}
