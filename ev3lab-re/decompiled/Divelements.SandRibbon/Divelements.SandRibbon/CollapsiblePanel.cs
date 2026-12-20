using System;
using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon;

public class CollapsiblePanel : Panel
{
	private static readonly DependencyProperty x5d1ef51305d6a7ac;

	static CollapsiblePanel()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		x5d1ef51305d6a7ac = DependencyProperty.RegisterAttached("IsChevroned", typeof(bool), typeof(CollapsiblePanel), new PropertyMetadata((object)false));
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		x94a13f0880239b9a(finalSize, xdf3dc2c5434158b1: true);
		return finalSize;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Measure(availableSize);
			xff13101576a52d5c(item, xbcea506a33cf9111: false);
		}
		return x94a13f0880239b9a(availableSize, xdf3dc2c5434158b1: false);
	}

	private Size x94a13f0880239b9a(Size x958cac158df1bb1b, bool xdf3dc2c5434158b1)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		bool flag = true;
		UIElement[] array = new UIElement[((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count];
		int x535bc3c7a5a0c = 0;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			double num5 = num2;
			Size desiredSize = item.DesiredSize;
			if (num5 + desiredSize.Height > x958cac158df1bb1b.Height)
			{
				if (!flag)
				{
					Size desiredSize2 = item.DesiredSize;
					if (!(desiredSize2.Height > x958cac158df1bb1b.Height))
					{
						num4 = Math.Max(num4, num2);
						if (xdf3dc2c5434158b1)
						{
							x7ffc56c6fbdc94c7(array, x535bc3c7a5a0c, num, num3, x958cac158df1bb1b.Height);
						}
						x535bc3c7a5a0c = 0;
						num += num3;
						num2 = 0.0;
						num3 = 0.0;
						flag = true;
						goto IL_00d9;
					}
				}
				xff13101576a52d5c(item, xbcea506a33cf9111: true);
				continue;
			}
			goto IL_00d9;
			IL_00d9:
			array[x535bc3c7a5a0c++] = item;
			double val = num3;
			Size desiredSize3 = item.DesiredSize;
			num3 = Math.Max(val, desiredSize3.Width);
			double num6 = num2;
			Size desiredSize4 = item.DesiredSize;
			num2 = num6 + desiredSize4.Height;
			flag = false;
		}
		if (num2 > 0.0)
		{
			num4 = Math.Max(num4, num2);
			if (xdf3dc2c5434158b1)
			{
				x7ffc56c6fbdc94c7(array, x535bc3c7a5a0c, num, num3, x958cac158df1bb1b.Height);
			}
		}
		return new Size(num + num3, num4);
	}

	private void x7ffc56c6fbdc94c7(UIElement[] x6e96c3657c96bbbe, int x535bc3c7a5a0c685, double x08db3aeabb253cb1, double x9b0739496f8b5475, double xf174fd389542c5d3)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (x535bc3c7a5a0c685 == 1)
		{
			x6e96c3657c96bbbe[0].Arrange(new Rect(x08db3aeabb253cb1, 0.0, x9b0739496f8b5475, xf174fd389542c5d3));
			return;
		}
		for (int i = 0; i < x535bc3c7a5a0c685; i++)
		{
			UIElement obj = x6e96c3657c96bbbe[i];
			double num2 = num;
			Size desiredSize = x6e96c3657c96bbbe[i].DesiredSize;
			obj.Arrange(new Rect(x08db3aeabb253cb1, num2, x9b0739496f8b5475, desiredSize.Height));
			double num3 = num;
			Size desiredSize2 = x6e96c3657c96bbbe[i].DesiredSize;
			num = num3 + desiredSize2.Height;
		}
	}

	private static void xff13101576a52d5c(UIElement x4bbc2c453c470189, bool xbcea506a33cf9111)
	{
		if (xbcea506a33cf9111)
		{
			((DependencyObject)x4bbc2c453c470189).SetValue(x5d1ef51305d6a7ac, (object)true);
		}
		else
		{
			((DependencyObject)x4bbc2c453c470189).ClearValue(x5d1ef51305d6a7ac);
		}
	}

	private static bool x0e83e52a6e70e7c3(UIElement x4bbc2c453c470189)
	{
		return (bool)((DependencyObject)x4bbc2c453c470189).GetValue(x5d1ef51305d6a7ac);
	}
}
