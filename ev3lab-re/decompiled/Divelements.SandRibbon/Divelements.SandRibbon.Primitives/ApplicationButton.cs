using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandRibbon.Primitives;

public class ApplicationButton : Button, ICustomPopupPlacement
{
	public ApplicationButton()
	{
		base.DefaultStyleKey = typeof(ApplicationButton);
		AutoSize = false;
	}

	private Rect x2d20692adc0ae47e(RibbonPopup x601bcce349c28590, UIElement x36225eca63fdb484, Size xe0fd761af10d10b8)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform val = ((UIElement)this).TransformToVisual(x36225eca63fdb484);
		Size renderSize = ((UIElement)this).RenderSize;
		Point val2 = val.Transform(new Point(-4.0, renderSize.Height - 18.0));
		return new Rect(val2, xe0fd761af10d10b8);
	}

	Rect ICustomPopupPlacement.CalculatePlacementRect(RibbonPopup x601bcce349c28590, UIElement x36225eca63fdb484, Size xe0fd761af10d10b8)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x2d20692adc0ae47e
		return this.x2d20692adc0ae47e(x601bcce349c28590, x36225eca63fdb484, xe0fd761af10d10b8);
	}
}
