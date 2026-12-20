using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class HyperlinkContextMenu : ContextMenu
{


	public Hyperlink Hyperlink { get; set; }

	public event EventHandler<EditHyperlinkEventArgs> EditHyperlink;

	public HyperlinkContextMenu()
	{
		InitializeComponent();
	}

	private void Edit_Click(object sender, RoutedEventArgs e)
	{
		EditHyperlinkEventArgs e2 = new EditHyperlinkEventArgs();
		e2.Hyperlink = Hyperlink;
		EditHyperlink(this, e2);
		Close();
	}

	protected override FrameworkElement GetContent()
	{
		return (FrameworkElement)(object)this;
	}

}
