using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

internal class x61cd3386f6564bda
{
	private ToolBar x169279a87b6b72b2;

	private ToolBarTray xc52e01d3c7c64b75;

	private ToolBarTrayPanel xec1f499ce754ba2c;

	private Point x13d4cb8d1bd20347;

	private double x1dfad267d2e4592c;

	public x61cd3386f6564bda(ToolBar toolbar, Point startPosition)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		x169279a87b6b72b2 = toolbar;
		xc52e01d3c7c64b75 = (ToolBarTray)(object)((FrameworkElement)toolbar).Parent;
		xec1f499ce754ba2c = (ToolBarTrayPanel)(object)VisualTreeHelper.GetParent((DependencyObject)(object)toolbar);
		x13d4cb8d1bd20347 = startPosition;
		Point val = Application.Current.RootVisual.TransformToVisual((UIElement)(object)toolbar).Transform(startPosition);
		x1dfad267d2e4592c = val.X;
	}

	public void x0d94893048ad64ba(double x08db3aeabb253cb1, double x1e218ceaee1bb583)
	{
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		ref Point reference = ref x13d4cb8d1bd20347;
		reference.X += x08db3aeabb253cb1;
		int num = default;
		List<ToolBar> list = default;
		do
		{
			if ((uint)num >= 0u)
			{
				ref Point reference2 = ref x13d4cb8d1bd20347;
				reference2.Y += x1e218ceaee1bb583;
				Point val = Application.Current.RootVisual.TransformToVisual((UIElement)(object)xc52e01d3c7c64b75).Transform(x13d4cb8d1bd20347);
				ToolBarTray.SetOffset(x169279a87b6b72b2, val.X - x1dfad267d2e4592c);
				Point val2 = Application.Current.RootVisual.TransformToVisual((UIElement)(object)xec1f499ce754ba2c).Transform(x13d4cb8d1bd20347);
				list = xec1f499ce754ba2c.x4afc643157f8d63a(ToolBarTray.GetLine(x169279a87b6b72b2));
				Rect xda73fcb97c77d = xec1f499ce754ba2c.x65c81e1f51225e11(ToolBarTray.GetLine(x169279a87b6b72b2));
				double y = val2.Y;
				Size renderSize = ((UIElement)xec1f499ce754ba2c).RenderSize;
				if (y > renderSize.Height)
				{
					double y2 = val2.Y;
					Size renderSize2 = ((UIElement)xec1f499ce754ba2c).RenderSize;
					if (y2 <= renderSize2.Height + 3.0)
					{
						int num2 = 0;
						foreach (ToolBar item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)xec1f499ce754ba2c).Children)
						{
							num2 = Math.Max(num2, ToolBarTray.GetLine(item));
						}
						ToolBarTray.SetLine(x169279a87b6b72b2, num2 + 1);
						break;
					}
				}
				num = xec1f499ce754ba2c.x45a443e47a0dd312(val2, out xda73fcb97c77d);
				if (num == int.MaxValue)
				{
					break;
				}
				if (!(val2.Y >= xda73fcb97c77d.Y) || !(val2.Y <= xda73fcb97c77d.Y + 2.0))
				{
					goto IL_00ec;
				}
				if (num != ToolBarTray.GetLine(x169279a87b6b72b2))
				{
					goto IL_0063;
				}
			}
			if (list.Count > 1)
			{
				goto IL_0063;
			}
			goto IL_00ec;
			IL_00ec:
			if (num == ToolBarTray.GetLine(x169279a87b6b72b2) || !x169279a87b6b72b2.xf1462e76cf3f2e46)
			{
				break;
			}
			foreach (ToolBar item2 in xec1f499ce754ba2c.x4afc643157f8d63a(num))
			{
				if (!item2.xf1462e76cf3f2e46)
				{
					return;
				}
			}
			ToolBarTray.SetLine(x169279a87b6b72b2, num);
			continue;
			IL_0063:
			ToolBarTray.SetLine(x169279a87b6b72b2, num);
			foreach (ToolBar item3 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)xec1f499ce754ba2c).Children)
			{
				if (ToolBarTray.GetLine(item3) > ToolBarTray.GetLine(x169279a87b6b72b2) || (ToolBarTray.GetLine(item3) == ToolBarTray.GetLine(x169279a87b6b72b2) && item3 != x169279a87b6b72b2))
				{
					ToolBarTray.SetLine(item3, ToolBarTray.GetLine(item3) + 1);
				}
			}
			break;
		}
		while (((uint)x08db3aeabb253cb1 | 4) == 0);
	}
}
