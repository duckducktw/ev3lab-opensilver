using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.ShellControls;

public partial class ThinTextBox : TextBox
{

	public ThinTextBox()
	{
		InitializeComponent();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (((TextBox)(object)this).CanProcessKeyEvent(e))
		{
			base.OnKeyDown(e);
		}
	}

}
