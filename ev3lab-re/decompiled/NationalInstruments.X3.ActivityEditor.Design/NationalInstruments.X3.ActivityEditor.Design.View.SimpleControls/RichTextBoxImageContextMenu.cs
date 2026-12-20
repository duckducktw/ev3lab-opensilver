using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class RichTextBoxImageContextMenu : ContextMenu
{


	public InlineUIContainer InlineUIContainer { get; set; }

	public event EventHandler<ResizeImageEventArgs> ResizeImage;

	public RichTextBoxImageContextMenu()
	{
		InitializeComponent();
	}

	private void Resize_Click(object sender, RoutedEventArgs e)
	{
		ResizeImageEventArgs e2 = new ResizeImageEventArgs();
		e2.InlineUIContainer = InlineUIContainer;
		ResizeImage(this, e2);
		Close();
	}

	protected override FrameworkElement GetContent()
	{
		return (FrameworkElement)(object)this;
	}

}
