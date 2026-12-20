using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public interface IMultiValueDisplay
{
	void SetMultiValueBinding(Binding b);
}
