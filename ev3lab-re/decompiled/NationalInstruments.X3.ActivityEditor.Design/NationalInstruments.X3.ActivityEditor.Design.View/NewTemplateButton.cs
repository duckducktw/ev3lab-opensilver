using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class NewTemplateButton : UserControl
{




	public NewTemplateButton()
	{
		InitializeComponent();
	}

	private void NewButton_Click(object sender, RoutedEventArgs e)
	{
		_templateSelectionDropDown.Show();
	}

}
