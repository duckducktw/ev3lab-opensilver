using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater;

public partial class PatentControl : UserControl, IToolChildWindowContent
{
	private ToolChildWindow _parentChildWindow;



	public ModalityState ModalityState => ModalityState.Modal;

	public PatentControl()
	{
		InitializeComponent();
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = MessagesWarningsErrors.PatentTitle;
	}

	private void Close_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

}
