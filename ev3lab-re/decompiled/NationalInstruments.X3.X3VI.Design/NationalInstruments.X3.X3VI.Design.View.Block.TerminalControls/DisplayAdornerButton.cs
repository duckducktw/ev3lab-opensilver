using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class DisplayAdornerButton : UserControl
{
	private Canvas _displayAdornerCanvas;

	private DisplayAdorner _displayAdorner;



	[Import]
	public ICompositionHost Host { get; set; }

	public DisplayAdornerButton()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += DisplayAdornerButton_FirstLoaded;
	}

	private void DisplayAdornerButton_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= DisplayAdornerButton_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private void CanvasButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (_displayAdornerCanvas == null)
		{
			_displayAdornerCanvas = new Canvas();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Insert(0, (UIElement)(object)_displayAdornerCanvas);
			_displayAdorner = Host.CompositionContainer.CreateInstance<DisplayAdorner>();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_displayAdornerCanvas).Children).Add((UIElement)(object)_displayAdorner);
			_displayAdorner.Show();
		}
		else if ((int)((UIElement)_displayAdorner).Visibility == 1)
		{
			_displayAdorner.Show();
		}
		else
		{
			_displayAdorner.Hide();
		}
	}

}
