using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.SourceModel.Storage;

public sealed partial class MyDocumentsSaveFileDialog : MyDocumentsFileDialog
{



	public MyDocumentsSaveFileDialog()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		InitializeComponent();
		Initialize(_fileControl);
		((UIElement)this).KeyDown += HandleKeyDown;
	}

	private void HandleKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			DoOK();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void HandleOK(object sender, RoutedEventArgs e)
	{
		DoOK();
	}

	private new void DoOK()
	{
		if (_fileControl.ValidateName(saveDialog: true))
		{
			Canceled = false;
			FullFileName = _fileControl.FullFileName;
			base.DoOK();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void HandleCancel(object sender, RoutedEventArgs e)
	{
		Canceled = true;
		Close();
	}

}
