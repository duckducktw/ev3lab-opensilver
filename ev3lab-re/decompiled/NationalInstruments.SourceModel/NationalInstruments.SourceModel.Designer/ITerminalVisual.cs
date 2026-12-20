using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface ITerminalVisual
{
	bool ShouldShowTerminalNames { get; }

	void Initialize(TerminalVisualPositioning positioning);

	void HighlightTerminal(bool highlight);

	bool ScaleTo(double scale);

	Rect UpdateArrangeRect(Rect defaultArrangeRect, Point transformedHotspot, TerminalVisualPositioning determinedPositioning, Terminal terminal, bool isHighlighted);
}
