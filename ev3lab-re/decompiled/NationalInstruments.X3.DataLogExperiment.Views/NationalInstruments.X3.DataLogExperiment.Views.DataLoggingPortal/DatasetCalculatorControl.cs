using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class DatasetCalculatorControl : UserControl
{
	private bool _operatorEntered;























	public DatasetCalculatorControl()
	{
		InitializeComponent();
	}

	private void NumberButton_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		if (_operatorEntered)
		{
			OutputTextBox.Text += (string)((ContentControl)val).Content;
		}
	}

	private void OperatorButton_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		if (!_operatorEntered)
		{
			OutputTextBox.Text = (string)((ContentControl)val).Content;
			_operatorEntered = true;
		}
	}

	private void ClearButton_Click(object sender, RoutedEventArgs e)
	{
		OutputTextBox.Text = string.Empty;
		_operatorEntered = false;
	}

}
