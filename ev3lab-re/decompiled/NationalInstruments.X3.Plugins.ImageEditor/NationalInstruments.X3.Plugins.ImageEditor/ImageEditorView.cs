using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public partial class ImageEditorView : UserControl, IPluginChildWindowContent
{
	private readonly ImageEditorViewModel imageEditorViewModel;

	private bool forceClose;

	public event EventHandler CloseWindow;

	public event EventHandler<ShowCloseButtonEventArgs> ShowCloseButton
	{
		add
		{
		}
		remove
		{
		}
	}

	public ImageEditorView()
	{
		imageEditorViewModel = new ImageEditorViewModel();
		((FrameworkElement)this).DataContext = imageEditorViewModel;
		imageEditorViewModel.OnShown(new object[0]);
		InitializeComponent();
	}

	protected virtual void OnCloseWindow()
	{
		if (CloseWindow != null)
		{
			CloseWindow(this, new EventArgs());
		}
	}

	private void CloseButton_OnClick(object sender, RoutedEventArgs e)
	{
		OnCloseWindow();
	}

	public void OnClosing(CancelEventArgs e)
	{
		if (!forceClose)
		{
			imageEditorViewModel.OnClosing(ClosingCompleted);
			e.Cancel = true;
		}
	}

	private void ClosingCompleted(bool shouldClose)
	{
		if (shouldClose)
		{
			forceClose = true;
			OnCloseWindow();
		}
	}

}
