using System;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Composition;

namespace NationalInstruments.Shell;

public partial class OutOfBrowserPage : UserControl, IPartImportsSatisfiedNotification
{







	[Import]
	public ICompositionHost Host { get; set; }

	public OutOfBrowserPage()
	{
		InitializeComponent();
	}

	public void OnImportsSatisfied()
	{
		CompositionBatch batch = new CompositionBatch();
		batch.AddPart(_studioWindow);
		Host.CompositionContainer.Compose(batch);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnResizeLeft(object sender, MouseButtonEventArgs e)
	{
		Application.Current.MainWindow.DragResize((WindowResizeEdge)1);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnResizeRight(object sender, MouseButtonEventArgs e)
	{
		Application.Current.MainWindow.DragResize((WindowResizeEdge)2);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnResizeBottom(object sender, MouseButtonEventArgs e)
	{
		Application.Current.MainWindow.DragResize((WindowResizeEdge)6);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		Application.Current.MainWindow.Close();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnMaximize(object sender, RoutedEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)Application.Current.MainWindow.WindowState == 2)
		{
			Application.Current.MainWindow.WindowState = (System.Windows.WindowState)0;
		}
		else
		{
			Application.Current.MainWindow.WindowState = (System.Windows.WindowState)2;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnMinimize(object sender, RoutedEventArgs e)
	{
		Application.Current.MainWindow.WindowState = (System.Windows.WindowState)1;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnResizeCorner(object sender, MouseButtonEventArgs e)
	{
		Application.Current.MainWindow.DragResize((WindowResizeEdge)8);
	}

}
