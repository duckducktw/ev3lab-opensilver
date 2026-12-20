using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandDock.InteractiveDocking;

public abstract class DockingHintBase : Control
{
	private DockSite x7f72cb59f44fe44c;

	private UIElement x8b99b1f400562020;

	private Point x7cf65173b2371788;

	protected Point DisplayOffset
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return x7cf65173b2371788;
		}
	}

	protected DockSite DockSite => x7f72cb59f44fe44c;

	public UIElement DisplayElement => x8b99b1f400562020;

	protected DockingHintBase(DockSite dockSite, UIElement displayElement)
	{
		((Control)this).IsTabStop = false;
		x7f72cb59f44fe44c = dockSite;
		x8b99b1f400562020 = displayElement;
	}

	internal void xd6b6ed77479ef68c()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform val = x8b99b1f400562020.TransformToVisual((UIElement)(object)x7f72cb59f44fe44c.xbf44d83cbb952b71);
		Point val2 = val.Transform(new Point(0.0, 0.0));
		double x = val2.X;
		Point val3 = val.Transform(new Point(0.0, 0.0));
		x7cf65173b2371788 = new Point(x, val3.Y);
		Thickness margin = GetMargin();
		Canvas.SetLeft((UIElement)(object)this, x7cf65173b2371788.X + margin.Left);
		Canvas.SetTop((UIElement)(object)this, x7cf65173b2371788.Y + margin.Top);
		Size renderSize = x8b99b1f400562020.RenderSize;
		((FrameworkElement)this).Width = renderSize.Width - (margin.Left + margin.Right);
		Size renderSize2 = x8b99b1f400562020.RenderSize;
		((FrameworkElement)this).Height = renderSize2.Height - (margin.Top + margin.Bottom);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)x7f72cb59f44fe44c.xbf44d83cbb952b71).Children).Add((UIElement)(object)this);
	}

	internal void x52b190e626f65140()
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)x7f72cb59f44fe44c.xbf44d83cbb952b71).Children).Remove((UIElement)(object)this);
	}

	protected virtual Thickness GetMargin()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
