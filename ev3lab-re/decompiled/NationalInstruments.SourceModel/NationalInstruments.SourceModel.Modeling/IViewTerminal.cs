using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IViewTerminal : IViewElement
{
	TerminalSide Side { get; }

	double RelativeHotspotX { get; set; }

	double RelativeHotspotY { get; set; }

	Point RelativeHotspot { get; set; }

	Point ActualHotspot { get; }
}
