using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using Divelements.SandDock.Primitives;

namespace Divelements.SandDock;

public class DockedSplitContainer : SplitContainer
{
	public static readonly DependencyProperty DockProperty;

	public static readonly DependencyProperty ContentSizeProperty;

	[Category("Common")]
	public double ContentSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ContentSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentSizeProperty, (object)value);
		}
	}

	[Category("Common")]
	public DockSide Dock
	{
		get
		{
			return (DockSide)((DependencyObject)this).GetValue(DockProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DockProperty, (object)value);
		}
	}

	static DockedSplitContainer()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		DockProperty = DependencyProperty.Register("Dock", typeof(DockSide), typeof(DockedSplitContainer), new PropertyMetadata((object)DockSide.Right, (PropertyChangedCallback)xfe741d1b4188f952));
		ContentSizeProperty = DependencyProperty.Register("ContentSize", typeof(double), typeof(DockedSplitContainer), new PropertyMetadata((object)200.0, (PropertyChangedCallback)x841ef8f52241fc05));
	}

	private static void x841ef8f52241fc05(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		DockedSplitContainer dockedSplitContainer = (DockedSplitContainer)(object)x4bbc2c453c470189;
		if (((FrameworkElement)dockedSplitContainer).Parent is DockSite dockSite)
		{
			dockSite.x939b53621784eef4(dockedSplitContainer);
		}
		if (VisualTreeHelper.GetParent((DependencyObject)(object)dockedSplitContainer) is DockSitePanel dockSitePanel)
		{
			((UIElement)dockSitePanel).InvalidateMeasure();
		}
	}

	private static void xfe741d1b4188f952(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		DockedSplitContainer dockedSplitContainer = (DockedSplitContainer)(object)x4bbc2c453c470189;
		if (((FrameworkElement)dockedSplitContainer).Parent is DockSite dockSite && dockSite.xe8d20bb87729706c.Contains(dockedSplitContainer))
		{
			dockSite.x939b53621784eef4(dockedSplitContainer);
		}
		if (VisualTreeHelper.GetParent((DependencyObject)(object)dockedSplitContainer) is DockSitePanel dockSitePanel)
		{
			dockSitePanel.x37da1bf858a4c543(dockedSplitContainer);
			((UIElement)dockSitePanel).InvalidateMeasure();
		}
	}

	public override string ToString()
	{
		return string.Concat(new object[4]
		{
			((object)this).ToString(),
			" {Dock = ",
			Dock,
			"}"
		});
	}
}
