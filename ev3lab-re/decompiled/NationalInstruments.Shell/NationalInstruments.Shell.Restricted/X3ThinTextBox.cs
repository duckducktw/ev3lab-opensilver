using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.Shell.Restricted;

public class X3ThinTextBox : TextBoxValidationTooltip
{
	public X3ThinTextBox()
	{
		base.DefaultStyleKey = typeof(X3ThinTextBox);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (((TextBox)(object)this).CanProcessKeyEvent(e))
		{
			base.OnKeyDown(e);
		}
	}
}
