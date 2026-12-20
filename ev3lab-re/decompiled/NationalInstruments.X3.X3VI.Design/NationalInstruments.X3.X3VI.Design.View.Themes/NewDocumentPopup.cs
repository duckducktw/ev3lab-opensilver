using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public partial class NewDocumentPopup : UserControl
{
	private PopupOverlay _popup;

	private IDocumentManager _documentManager;

	private ICompositionHost _host;



	public NewDocumentPopup()
	{
		InitializeComponent();
	}

	internal void Initialize(PopupOverlay popup, IDocumentManager documentManager, ICompositionHost host)
	{
		_popup = popup;
		_documentManager = documentManager;
		_host = host;
	}

	private void NewProgram_Click(object sender, RoutedEventArgs e)
	{
		NewDocumentHelper.CreateAndEdit(_documentManager, "X3VIDocument", null, _host);
		_popup.ClosePopup();
	}

	private void NewExperiment_Click(object sender, RoutedEventArgs e)
	{
		NewDocumentHelper.CreateAndEdit(_documentManager, "NationalInstruments.X3.DataLogExperiment.DataServices.DataLogExperiment", null, _host);
		_popup.ClosePopup();
	}

}
