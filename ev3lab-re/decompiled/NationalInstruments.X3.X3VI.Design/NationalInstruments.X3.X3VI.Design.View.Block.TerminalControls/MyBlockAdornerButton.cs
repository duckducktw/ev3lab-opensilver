using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class MyBlockAdornerButton : UserControl
{


	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public CreateMyBlockFromSelection CreateMyBlockFromSelection { get; set; }

	public MyBlockAdornerButton()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += MyBlockAdornerButton_FirstLoaded;
	}

	private void MyBlockAdornerButton_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= MyBlockAdornerButton_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private void EditButton_Click(object sender, RoutedEventArgs e)
	{
		CreateMyBlockFromSelection.ReopenMyBlockEditor();
	}

}
