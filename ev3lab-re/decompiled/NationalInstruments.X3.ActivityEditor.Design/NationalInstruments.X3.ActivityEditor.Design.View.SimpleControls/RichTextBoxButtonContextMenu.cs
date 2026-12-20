using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class RichTextBoxButtonContextMenu : ContextMenu
{


	public InlineUIContainer ButtonInlineUIContainer { get; set; }

	public event EventHandler<EditButtonEventArgs> EditButton;

	public event EventHandler<ResizeButtonEventArgs> ResizeButton;

	public RichTextBoxButtonContextMenu()
	{
		InitializeComponent();
	}

	private void Edit_Click(object sender, RoutedEventArgs e)
	{
		EditButtonEventArgs e2 = new EditButtonEventArgs();
		e2.ButtonInlineUIContainer = ButtonInlineUIContainer;
		EditButton(this, e2);
		Close();
	}

	private void Resize_Click(object sender, RoutedEventArgs e)
	{
		ResizeButtonEventArgs e2 = new ResizeButtonEventArgs();
		e2.ButtonInlineUIContainer = ButtonInlineUIContainer;
		ResizeButton(this, e2);
		Close();
	}

	protected override FrameworkElement GetContent()
	{
		return (FrameworkElement)(object)this;
	}

}
