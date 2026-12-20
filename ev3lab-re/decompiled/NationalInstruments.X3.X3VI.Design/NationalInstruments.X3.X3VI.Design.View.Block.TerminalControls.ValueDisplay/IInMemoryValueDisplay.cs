using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public interface IInMemoryValueDisplay
{
	void SetInMemoryValueBinding(Binding b);
}
