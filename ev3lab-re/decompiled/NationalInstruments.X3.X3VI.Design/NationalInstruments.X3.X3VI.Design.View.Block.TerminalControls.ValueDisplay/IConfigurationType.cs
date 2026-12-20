using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public interface IConfigurationType<T>
{
	IPopupControl<T> Create();
}
