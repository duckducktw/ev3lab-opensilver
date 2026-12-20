using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Divelements.Licensing;

namespace Divelements.SandRibbon.Primitives;

public class TabStrip : Panel
{
	private const double xfae2c9ac67622029 = 6.0;

	public static readonly DependencyProperty DividerBrushProperty;

	private PagingScrollViewer x304db5978f2aebdf;

	private List<TabStripTab> xc06f388a56e1a8e4;

	private List<Rectangle> x06a42e5ebad4944c;

	private TextBlock xf585dd9abe5feca3;

	private x094a1501bb843061[] x7206b0b6cfb8aad1 = new x094a1501bb843061[0];

	internal x094a1501bb843061[] x3d6273588d15c808
	{
		get
		{
			return x7206b0b6cfb8aad1;
		}
		set
		{
			x7206b0b6cfb8aad1 = value;
			xbdfe5eda6c1a4194(EventArgs.Empty);
		}
	}

	public Brush DividerBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(DividerBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DividerBrushProperty, (object)value);
		}
	}

	internal event EventHandler xcb17f3db2f6bdf3b;

	static TabStrip()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		DividerBrushProperty = DependencyProperty.Register("DividerBrush", typeof(Brush), typeof(TabStrip), new PropertyMetadata((object)null, (PropertyChangedCallback)xab0059b28b0b4372));
	}

	public TabStrip()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		xc06f388a56e1a8e4 = new List<TabStripTab>();
		x06a42e5ebad4944c = new List<Rectangle>();
		xf585dd9abe5feca3 = new TextBlock();
		Canvas.SetZIndex((UIElement)(object)xf585dd9abe5feca3, 999);
		xf585dd9abe5feca3.Text = "unregistered";
		xf585dd9abe5feca3.Foreground = (Brush)new SolidColorBrush(Color.FromArgb((byte)30, (byte)0, (byte)0, (byte)0));
		xf585dd9abe5feca3.FontSize = 14.0;
		((FrameworkElement)xf585dd9abe5feca3).HorizontalAlignment = (HorizontalAlignment)2;
		((FrameworkElement)xf585dd9abe5feca3).VerticalAlignment = (VerticalAlignment)1;
		((UIElement)xf585dd9abe5feca3).IsHitTestVisible = false;
		if (!x82d9ac98ca71b857.x08d5ab2a795e82ff)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)xf585dd9abe5feca3);
		}
		if (HtmlPage.IsEnabled && HtmlPage.Document.DocumentUri.Host.ToLower().IndexOf("divelements") != -1)
		{
			xf585dd9abe5feca3.Text = "demo";
		}
	}

	internal virtual void xbdfe5eda6c1a4194(EventArgs xfbf34718e704c6bc)
	{
		if (xcb17f3db2f6bdf3b != null)
		{
			xcb17f3db2f6bdf3b(this, xfbf34718e704c6bc);
		}
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)xf585dd9abe5feca3).Arrange(new Rect(0.0, 0.0, finalSize.Width, finalSize.Height));
		do
		{
			List<x094a1501bb843061> list = new List<x094a1501bb843061>();
			EditingContext editingContext = null;
			double num = 0.0;
			double num2 = 0.0;
			for (int i = 0; i < xc06f388a56e1a8e4.Count; i++)
			{
				TabStripTab tabStripTab = xc06f388a56e1a8e4[i];
				if ((uint)num2 - (uint)num2 < 0 || (int)((UIElement)tabStripTab).Visibility == 1)
				{
					continue;
				}
				Size desiredSize = ((UIElement)tabStripTab).DesiredSize;
				double num3 = desiredSize.Width + tabStripTab.x7175d173330fa441 * 2.0;
				((UIElement)tabStripTab).Arrange(new Rect(num, 0.0, num3, finalSize.Height));
				if (i < xc06f388a56e1a8e4.Count - 1)
				{
					((UIElement)x06a42e5ebad4944c[i]).Arrange(new Rect(num + num3 + 2.0, 0.0, 1.0, finalSize.Height));
				}
				else
				{
					((UIElement)x06a42e5ebad4944c[i]).Arrange(new Rect(0.0, 0.0, 0.0, 0.0));
				}
				num += num3 + 5.0;
				if (tabStripTab.RibbonTab != null && tabStripTab.RibbonTab.EditingContext != null && tabStripTab.RibbonTab.EditingContext != editingContext)
				{
					if (editingContext != null)
					{
						list.Add(new x094a1501bb843061(editingContext, (FrameworkElement)(object)this, num2, num - (num3 + 5.0) - 3.0));
					}
					editingContext = tabStripTab.RibbonTab.EditingContext;
					num2 = num - (num3 + 5.0) - 3.0;
				}
			}
			if (editingContext != null)
			{
				list.Add(new x094a1501bb843061(editingContext, (FrameworkElement)(object)this, num2, num - 2.0));
			}
			x3d6273588d15c808 = list.ToArray();
		}
		while (false);
		return finalSize;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		double opacity = default;
		double num13 = default;
		double num3 = default;
		int num15 = default;
		int num14 = default;
		double num10 = default;
		double num6 = default;
		TabStripTab[] array = null;
		double val2 = default;
		int num9 = default;
		int num11 = default;
		opacity = default;
		num13 = default;
		num3 = default;
		num15 = default;
		num14 = default;
		num10 = default;
		num6 = default;
		array = null;
		val2 = default;
		num9 = default;
		num11 = default;
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Invalid comparison between Unknown and I4
		double num = 8.0;
		int num2 = default;
		if ((uint)num2 > uint.MaxValue)
		{
			goto IL_0090;
		}
		num3 = 15.0;
		opacity = 0.0;
		((UIElement)xf585dd9abe5feca3).Measure(availableSize);
		if (x304db5978f2aebdf == null)
		{
			x304db5978f2aebdf = PagingScrollViewer.xef4216d8ea5fbde6((UIElement)(object)this);
			if (x304db5978f2aebdf != null)
			{
				goto IL_0583;
			}
		}
		goto IL_059a;
		IL_059a:
		num6 = default;
		double num7 = default;
		if (x304db5978f2aebdf != null)
		{
			Size x995d59b66869e = x304db5978f2aebdf.x995d59b66869e551;
			double width = x995d59b66869e.Width;
			Thickness margin = ((FrameworkElement)this).Margin;
			double num4 = width - margin.Left;
			Thickness margin2 = ((FrameworkElement)this).Margin;
			double num5 = Math.Max(num4 - margin2.Right, 0.0);
			Size x995d59b66869e2 = x304db5978f2aebdf.x995d59b66869e551;
			availableSize = new Size(num5, x995d59b66869e2.Height);
			if ((uint)num6 + (uint)num7 > uint.MaxValue)
			{
				goto IL_0090;
			}
		}
		goto IL_03ad;
		IL_0305:
		array = default;
		double x03bc338544fe = array[0].x03bc338544fe4824;
		double num8 = x03bc338544fe;
		num9 = array.Length;
		for (num2 = 0; num2 < array.Length; num2++)
		{
			if (array[num2].x03bc338544fe4824 < x03bc338544fe)
			{
				num8 = x03bc338544fe - array[num2].x03bc338544fe4824;
				num9 = num2;
				break;
			}
		}
		num10 = default;
		double val = num10 - availableSize.Width;
		val2 = default;
		num11 = default;
		if (((uint)x03bc338544fe & 0) == 0)
		{
			val2 = num8 * (double)num9;
			num6 = 0.0;
			val2 = Math.Min(val2, val);
			num11 = 0;
			if ((uint)val2 + (uint)num8 >= 0)
			{
				goto IL_0090;
			}
			goto IL_0273;
		}
		goto IL_04b3;
		IL_0090:
		while (num11 < num9)
		{
			double num12 = val2 / (double)num9;
			if ((uint)num11 >= 0u)
			{
				if (array[num11].x03bc338544fe4824 - num12 < 25.0)
				{
					num12 = array[num11].x03bc338544fe4824 - 25.0;
				}
				array[num11].x03bc338544fe4824 = array[num11].x03bc338544fe4824 - num12;
				num6 += num12;
				num11++;
				continue;
			}
			goto IL_00bd;
		}
		num10 -= num6;
		if (num10 <= availableSize.Width + 1.0 || num9 == array.Length)
		{
			goto IL_00bd;
		}
		goto IL_0305;
		IL_03ad:
		Size val3 = new Size(double.PositiveInfinity, availableSize.Height);
		num10 = 0.0;
		num13 = 0.0;
		num14 = 0;
		num15 = 0;
		foreach (TabStripTab item in xc06f388a56e1a8e4)
		{
			if ((int)((UIElement)item).Visibility != 1)
			{
				item.x7175d173330fa441 = (item.RibbonTab.IsContextual ? num3 : num);
				((UIElement)item).Measure(val3);
				Size desiredSize = ((UIElement)item).DesiredSize;
				item.x03bc338544fe4824 = ((desiredSize.Width == 0.0) ? double.PositiveInfinity : desiredSize.Width);
				num10 += desiredSize.Width + item.x7175d173330fa441 * 2.0;
				if (item.RibbonTab.IsContextual)
				{
					num15++;
				}
				else
				{
					num14++;
				}
			}
		}
		goto IL_04b3;
		IL_04b3:
		num10 += (double)(Math.Max(num14 + num15 - 1, 0) * 5);
		if (num10 > availableSize.Width)
		{
			num7 = num10 - availableSize.Width;
			double num16 = (double)num14 * num * 2.0;
			if (num16 < num7)
			{
				num = 0.0;
				num10 -= num16;
				opacity = 1.0;
			}
			else
			{
				num -= num7 / (double)num14 / 2.0;
				num10 = availableSize.Width;
				opacity = 1.0 - num / 6.0;
				opacity = Math.Max(opacity, 0.0);
			}
		}
		if (num10 > availableSize.Width)
		{
			double num17 = num10 - availableSize.Width;
			if (int.MinValue == 0)
			{
				goto IL_0583;
			}
			double num18 = (double)num15 * num3 * 2.0;
			if (!(num18 < num17))
			{
				num3 -= num17 / (double)num15 / 2.0;
				num10 = availableSize.Width;
			}
			else
			{
				num3 = 0.0;
				num10 -= num18;
				if ((uint)num14 < 0u)
				{
					goto IL_03ad;
				}
				if ((uint)num10 - (uint)num < 0)
				{
					goto IL_0090;
				}
			}
		}
		goto IL_0273;
		IL_00bd:
		foreach (TabStripTab item2 in xc06f388a56e1a8e4)
		{
			if ((int)((UIElement)item2).Visibility != 1)
			{
				item2.x7175d173330fa441 = (item2.RibbonTab.IsContextual ? num3 : num);
				((UIElement)item2).Measure(new Size(item2.x03bc338544fe4824 + item2.x7175d173330fa441 * 2.0, availableSize.Height));
				double val4 = num13;
				Size desiredSize2 = ((UIElement)item2).DesiredSize;
				num13 = Math.Max(val4, desiredSize2.Height);
			}
		}
		foreach (Rectangle item3 in x06a42e5ebad4944c)
		{
			((UIElement)item3).Measure(new Size(1.0, availableSize.Height));
			((UIElement)item3).Opacity = opacity;
		}
		return new Size(num10, num13);
		IL_0583:
		x304db5978f2aebdf.x2ee5ca4c54aa03f2 += x1736516fe4a56711;
		goto IL_059a;
		IL_0273:
		if (!(num10 > availableSize.Width))
		{
			goto IL_00bd;
		}
		array = new TabStripTab[num14 + num15];
		double[] array2 = new double[array.Length];
		int num19 = 0;
		foreach (TabStripTab item4 in xc06f388a56e1a8e4)
		{
			if ((int)((UIElement)item4).Visibility != 1)
			{
				array[num19] = item4;
				array2[num19++] = item4.x03bc338544fe4824;
			}
		}
		Array.Sort(array2, array);
		Array.Reverse((Array)array2);
		Array.Reverse((Array)array);
		goto IL_0305;
	}

	private void x1736516fe4a56711(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		((UIElement)this).InvalidateMeasure();
	}

	internal void xbe2a289f493df2e9()
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Clear();
		if (!x82d9ac98ca71b857.x08d5ab2a795e82ff)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)xf585dd9abe5feca3);
		}
		xc06f388a56e1a8e4.Clear();
		x06a42e5ebad4944c.Clear();
		((UIElement)this).InvalidateMeasure();
	}

	internal void xafb37a7c0f960994(int xc0c4c459c6ccbd00, TabStripTab xccb63ca5f63dc470)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		xc06f388a56e1a8e4.Insert(xc0c4c459c6ccbd00, xccb63ca5f63dc470);
		Rectangle val = new Rectangle();
		((Shape)val).Fill = DividerBrush;
		((UIElement)val).Opacity = 0.0;
		((FrameworkElement)val).Margin = new Thickness(0.0, 0.0, 0.0, 1.0);
		x06a42e5ebad4944c.Insert(xc0c4c459c6ccbd00, val);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)xccb63ca5f63dc470);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val);
		((UIElement)this).InvalidateMeasure();
	}

	internal void x650af1182ca8a54c(TabStripTab xccb63ca5f63dc470)
	{
		int index = xc06f388a56e1a8e4.IndexOf(xccb63ca5f63dc470);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)xccb63ca5f63dc470);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)x06a42e5ebad4944c[index]);
		xc06f388a56e1a8e4.Remove(xccb63ca5f63dc470);
		x06a42e5ebad4944c.RemoveAt(index);
		((UIElement)this).InvalidateMeasure();
	}

	private static void xab0059b28b0b4372(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		TabStrip tabStrip = (TabStrip)(object)x4bbc2c453c470189;
		foreach (Rectangle item in tabStrip.x06a42e5ebad4944c)
		{
			((Shape)item).Fill = tabStrip.DividerBrush;
		}
	}
}
