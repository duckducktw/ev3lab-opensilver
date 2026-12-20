using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface IProvideTerminalVisuals
{
	bool ShouldShowTerminalNames { get; }

	bool ShouldShowTerminalOptions { get; }

	FrameworkElement CreateTerminalVisual(Terminal terminal);
}
