using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public interface IConfigurationTypeInfo
{
	string Identifier { get; }

	string Filter { get; }

	double CustomLeftOffset { get; }

	double CustomTopOffset { get; }

	PopupPositionAroundOrigin PopupPositionAroundOrigin { get; }
}
