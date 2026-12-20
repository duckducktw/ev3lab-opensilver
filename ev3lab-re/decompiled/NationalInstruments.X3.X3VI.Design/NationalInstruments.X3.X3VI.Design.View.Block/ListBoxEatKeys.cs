using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class ListBoxEatKeys : ListBox
{
	protected override void OnKeyDown(KeyEventArgs e)
	{
		e.Handled = true;
	}
}
