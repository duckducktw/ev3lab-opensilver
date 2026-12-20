using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class StringControlConfigureRibbonGroup : RibbonGroup
{



	public StringControlConfigureRibbonGroup()
	{
		InitializeComponent();
	}

	private void OnTextBlockMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		_popup.IsOpen = true;
		_popupTextBox.SelectionStart = 0;
		_popupTextBox.SelectionLength = _popupTextBox.Text.Length;
		((Control)_popupTextBox).Focus();
	}

	private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
	{
		_popup.IsOpen = false;
	}

	private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3 && !_popupTextBox.AcceptsReturn)
		{
			_popup.IsOpen = false;
		}
		else if ((int)e.Key == 8)
		{
			_popup.IsOpen = false;
		}
	}

}
