using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon.Primitives;

public class ToolBarTrayPanel : Panel
{
	private const double xb558b20cebea256e = 2.0;

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		Size result = new Size(0.0, 1.0);
		double num5 = default;
		int num6 = default;
		int num7 = default;
		foreach (int item in xe9235abbf63fd50b())
		{
			Size val = new Size(0.0, 0.0);
			List<ToolBar> list = x4afc643157f8d63a(item);
			double num = 0.0;
			double[] array = new double[list.Count];
			int i = 0;
			if (int.MaxValue == 0)
			{
				goto IL_0033;
			}
			for (; i < list.Count; i++)
			{
				((UIElement)list[i]).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double num2 = num;
				Size desiredSize = ((UIElement)list[i]).DesiredSize;
				num = num2 + desiredSize.Width;
				int num3 = i;
				Size desiredSize2 = ((UIElement)list[i]).DesiredSize;
				array[num3] = desiredSize2.Width;
			}
			double num4 = Math.Max(availableSize.Width - (double)list.Count * 2.0 - 2.0, 0.0);
			num5 = num - num4;
			if (num5 > 0.0)
			{
				if ((uint)(num6 - num7) >= 0u)
				{
					num6 = 0;
					goto IL_00c2;
				}
				break;
			}
			goto IL_00cf;
			IL_00c2:
			if (num6 < list.Count)
			{
				goto IL_0033;
			}
			goto IL_00cf;
			IL_00cf:
			for (int j = 0; j < list.Count; j++)
			{
				double num8 = array[j];
				Size desiredSize3 = ((UIElement)list[j]).DesiredSize;
				if (num8 != desiredSize3.Width)
				{
					((UIElement)list[j]).Measure(new Size(array[j], double.PositiveInfinity));
				}
				double width = val.Width;
				Size desiredSize4 = ((UIElement)list[j]).DesiredSize;
				val.Width = width + desiredSize4.Width;
				double height = val.Height;
				Size desiredSize5 = ((UIElement)list[j]).DesiredSize;
				val.Height = Math.Max(height, desiredSize5.Height);
			}
			result.Width = Math.Max(result.Width, val.Width);
			result.Height += val.Height + 1.0;
			continue;
			IL_0033:
			for (num7 = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)list[num6]).Items).Count - 1; num7 >= 0; num7--)
			{
				object obj = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)list[num6]).Items)[num7];
				UIElement val2 = (UIElement)((obj is UIElement) ? obj : null);
				if (val2 == null)
				{
					continue;
				}
				ref double reference = ref array[num6];
				double num9 = reference;
				Size desiredSize6 = val2.DesiredSize;
				reference = num9 - desiredSize6.Width;
				double num10 = num5;
				Size desiredSize7 = val2.DesiredSize;
				num5 = num10 - desiredSize7.Width;
				if (!(num5 <= 0.0))
				{
					continue;
				}
				goto IL_00cf;
			}
			num6++;
			goto IL_00c2;
		}
		return result;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.0;
		using IEnumerator<int> enumerator = xe9235abbf63fd50b().GetEnumerator();
		while (enumerator.MoveNext())
		{
			double num2;
			while (true)
			{
				IL_01d4:
				int current = enumerator.Current;
				List<ToolBar> list = x4afc643157f8d63a(current);
				num2 = 0.0;
				foreach (ToolBar item in list)
				{
					double val = num2;
					Size desiredSize = ((UIElement)item).DesiredSize;
					num2 = Math.Max(val, desiredSize.Height);
				}
				list.Sort((ToolBar x9272c680add9c09b, ToolBar x967f077c5332a7f9) =>
				{
					int num12 = ToolBarTray.GetOffset(x9272c680add9c09b).CompareTo(ToolBarTray.GetOffset(x967f077c5332a7f9));
					return (num12 != 0) ? num12 : ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).IndexOf((UIElement)(object)x9272c680add9c09b).CompareTo(((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).IndexOf((UIElement)(object)x967f077c5332a7f9));
				});
				double[] array = new double[list.Count];
				double num3 = 0.0;
				for (int num4 = 0; num4 < array.Length; num4++)
				{
					num3 += 2.0;
					if (ToolBarTray.GetOffset(list[num4]) >= num3)
					{
						array[num4] = ToolBarTray.GetOffset(list[num4]) - num3;
						num3 = ToolBarTray.GetOffset(list[num4]);
					}
					double num5 = num3;
					Size desiredSize2 = ((UIElement)list[num4]).DesiredSize;
					num3 = num5 + desiredSize2.Width;
				}
				double num6 = num3 - (finalSize.Width - 2.0);
				if (num6 > 0.0)
				{
					for (int num7 = list.Count - 1; num7 >= 0; num7--)
					{
						if (array[num7] > num6)
						{
							array[num7] -= num6;
							num6 = 0.0;
						}
						else
						{
							num6 -= array[num7];
							array[num7] = 0.0;
						}
						if (num6 <= 0.0)
						{
							break;
						}
					}
				}
				num3 = 0.0;
				int num8 = 0;
				while (num8 < list.Count)
				{
					num3 += 2.0;
					num3 += array[num8];
					ToolBar toolBar = list[num8];
					double num9 = num3;
					double num10 = num;
					Size desiredSize3 = ((UIElement)list[num8]).DesiredSize;
					((UIElement)toolBar).Arrange(new Rect(num9, num10, desiredSize3.Width, num2));
					double num11 = num3;
					Size desiredSize4 = ((UIElement)list[num8]).DesiredSize;
					num3 = num11 + desiredSize4.Width;
					if (((uint)num2 & 0) == 0)
					{
						num8++;
						continue;
					}
					goto IL_01d4;
				}
				break;
			}
			num += num2 + 1.0;
		}
		return finalSize;
	}

	internal int x45a443e47a0dd312(Point x13d4cb8d1bd20347, out Rect xda73fcb97c77d998)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in xe9235abbf63fd50b())
		{
			xda73fcb97c77d998 = x65c81e1f51225e11(item);
			if (xda73fcb97c77d998.Contains(x13d4cb8d1bd20347))
			{
				return item;
			}
		}
		xda73fcb97c77d998 = Rect.Empty;
		return int.MaxValue;
	}

	internal Rect x65c81e1f51225e11(int x311e7a92306d7199)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Size renderSize = ((UIElement)this).RenderSize;
		Rect result = new Rect(0.0, 0.0, renderSize.Width, 0.0);
		using (List<ToolBar>.Enumerator enumerator = x4afc643157f8d63a(x311e7a92306d7199).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ToolBar current = enumerator.Current;
				Point val = ((UIElement)current).TransformToVisual((UIElement)(object)this).Transform(new Point(0.0, 0.0));
				result.Y = val.Y;
				Size renderSize2 = ((UIElement)current).RenderSize;
				result.Height = renderSize2.Height;
			}
		}
		return result;
	}

	internal List<ToolBar> x4afc643157f8d63a(int x311e7a92306d7199)
	{
		List<ToolBar> list = new List<ToolBar>();
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item is ToolBar toolBar && ToolBarTray.GetLine(toolBar) == x311e7a92306d7199)
			{
				list.Add(toolBar);
			}
		}
		return list;
	}

	internal IEnumerable<int> xe9235abbf63fd50b()
	{
		List<int> list = new List<int>();
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item is ToolBar element)
			{
				int line = ToolBarTray.GetLine(element);
				if (!list.Contains(line))
				{
					list.Add(line);
				}
			}
		}
		list.Sort();
		return list;
	}

	[CompilerGenerated]
	private int x5ebbd04126009cb1(ToolBar x9272c680add9c09b, ToolBar x967f077c5332a7f9)
	{
		int num = ToolBarTray.GetOffset(x9272c680add9c09b).CompareTo(ToolBarTray.GetOffset(x967f077c5332a7f9));
		if (num != 0)
		{
			return num;
		}
		return ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).IndexOf((UIElement)(object)x9272c680add9c09b).CompareTo(((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).IndexOf((UIElement)(object)x967f077c5332a7f9));
	}
}
