using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public interface IValueDisplay
{
	void SetValueBinding(Binding b);
}
