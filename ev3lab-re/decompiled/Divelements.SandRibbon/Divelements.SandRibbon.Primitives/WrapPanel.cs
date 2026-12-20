using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandRibbon.Primitives;

public class WrapPanel : Panel
{
	private bool _xd2ed7c66ece5c77b;

	public static readonly DependencyProperty ItemHeightProperty = DependencyProperty.Register("ItemHeight", typeof(double), typeof(WrapPanel), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)xd800c5f320a67784));

	public static readonly DependencyProperty ItemWidthProperty = DependencyProperty.Register("ItemWidth", typeof(double), typeof(WrapPanel), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)xd800c5f320a67784));

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(WrapPanel), new PropertyMetadata((object)(Orientation)1, (PropertyChangedCallback)x97fcb4b1035a3869));

	public double ItemHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemHeightProperty, (object)value);
		}
	}

	public double ItemWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemWidthProperty, (object)value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
		}
	}

	private static void x97fcb4b1035a3869(DependencyObject x73f821c71fe1e676, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		WrapPanel wrapPanel = (WrapPanel)(object)x73f821c71fe1e676;
		Orientation val = (Orientation)xfbf34718e704c6bc.NewValue;
		if (wrapPanel._xd2ed7c66ece5c77b)
		{
			wrapPanel._xd2ed7c66ece5c77b = false;
			return;
		}
		if ((int)val != 1 && (int)val != 0)
		{
			wrapPanel._xd2ed7c66ece5c77b = true;
			((DependencyObject)wrapPanel).SetValue(OrientationProperty, (object)(Orientation)xfbf34718e704c6bc.OldValue);
			string empty = string.Empty;
			throw new ArgumentException(empty, "value");
		}
		((UIElement)wrapPanel).InvalidateMeasure();
	}

	private static void xd800c5f320a67784(DependencyObject x73f821c71fe1e676, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WrapPanel wrapPanel = (WrapPanel)(object)x73f821c71fe1e676;
		double num = (double)xfbf34718e704c6bc.NewValue;
		if (wrapPanel._xd2ed7c66ece5c77b)
		{
			wrapPanel._xd2ed7c66ece5c77b = false;
			return;
		}
		if (!num.xd2427e1f92046039() && (num <= 0.0 || double.IsPositiveInfinity(num)))
		{
			wrapPanel._xd2ed7c66ece5c77b = true;
			((DependencyObject)wrapPanel).SetValue(xfbf34718e704c6bc.Property, (object)(double)xfbf34718e704c6bc.OldValue);
			string empty = string.Empty;
			throw new ArgumentException(empty, "value");
		}
		((UIElement)wrapPanel).InvalidateMeasure();
	}

	private ItemsControl xd2e495966b40f903(ItemsPresenter x9e6fe770469651a8)
	{
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)x9e6fe770469651a8);
		UIElement val = (UIElement)(object)((parent is UIElement) ? parent : null);
		while (val != null)
		{
			ItemsControl val2 = (ItemsControl)(object)((val is ItemsControl) ? val : null);
			if (val2 != null)
			{
				return val2;
			}
			DependencyObject parent2 = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
		}
		return null;
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)this);
		ItemsPresenter val = (ItemsPresenter)(object)((parent is ItemsPresenter) ? parent : null);
		if (val != null && xd2e495966b40f903(val) is x4288293a2fd66d27 x4288293a2fd66d28)
		{
			x4288293a2fd66d28.xa80341a2608d500e(this);
		}
		Orientation orientation = Orientation;
		x8920576b27083918 x8920576b27083919 = new x8920576b27083918(orientation);
		x8920576b27083918 x8920576b27083920 = new x8920576b27083918(orientation);
		x8920576b27083918 x8920576b27083921 = new x8920576b27083918(orientation, constraint.Width, constraint.Height);
		double itemWidth = ItemWidth;
		double itemHeight = ItemHeight;
		bool flag = !itemWidth.xd2427e1f92046039();
		bool flag2 = !itemHeight.xd2427e1f92046039();
		Size val2 = new Size(flag ? itemWidth : constraint.Width, flag2 ? itemHeight : constraint.Height);
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Measure(val2);
			double width;
			if (!flag)
			{
				Size desiredSize = item.DesiredSize;
				width = desiredSize.Width;
			}
			else
			{
				width = itemWidth;
			}
			double height;
			if (!flag2)
			{
				Size desiredSize2 = item.DesiredSize;
				height = desiredSize2.Height;
			}
			else
			{
				height = itemHeight;
			}
			x8920576b27083918 x8920576b27083922 = new x8920576b27083918(orientation, width, height);
			if (x7d7b3b95228ef6b5.xb2a8ceba4be84fff(x8920576b27083919.x2db15ca75eb96b9d + x8920576b27083922.x2db15ca75eb96b9d, x8920576b27083921.x2db15ca75eb96b9d))
			{
				x8920576b27083920.x2db15ca75eb96b9d = Math.Max(x8920576b27083919.x2db15ca75eb96b9d, x8920576b27083920.x2db15ca75eb96b9d);
				x8920576b27083920.xe64f195a74f84154 += x8920576b27083919.xe64f195a74f84154;
				x8920576b27083919 = x8920576b27083922;
				if (x7d7b3b95228ef6b5.xb2a8ceba4be84fff(x8920576b27083922.x2db15ca75eb96b9d, x8920576b27083921.x2db15ca75eb96b9d))
				{
					x8920576b27083920.x2db15ca75eb96b9d = Math.Max(x8920576b27083922.x2db15ca75eb96b9d, x8920576b27083920.x2db15ca75eb96b9d);
					x8920576b27083920.xe64f195a74f84154 += x8920576b27083922.xe64f195a74f84154;
					x8920576b27083919 = new x8920576b27083918(orientation);
				}
			}
			else
			{
				x8920576b27083919.x2db15ca75eb96b9d += x8920576b27083922.x2db15ca75eb96b9d;
				x8920576b27083919.xe64f195a74f84154 = Math.Max(x8920576b27083919.xe64f195a74f84154, x8920576b27083922.xe64f195a74f84154);
			}
		}
		x8920576b27083920.x2db15ca75eb96b9d = Math.Max(x8920576b27083919.x2db15ca75eb96b9d, x8920576b27083920.x2db15ca75eb96b9d);
		x8920576b27083920.xe64f195a74f84154 += x8920576b27083919.xe64f195a74f84154;
		return new Size(x8920576b27083920.xdc1bf80853046136, x8920576b27083920.xb0f146032f47c24e);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		Orientation orientation = Orientation;
		while (true)
		{
			x8920576b27083918 x8920576b27083919 = new x8920576b27083918(orientation);
			int count;
			do
			{
				x8920576b27083918 x8920576b27083920 = new x8920576b27083918(orientation, finalSize.Width, finalSize.Height);
				double itemWidth = ItemWidth;
				double itemHeight = ItemHeight;
				bool flag = !itemWidth.xd2427e1f92046039();
				bool flag2 = !itemHeight.xd2427e1f92046039();
				double num = 0.0;
				double? xbe7295808fc2ea;
				if ((int)orientation != 1)
				{
					xbe7295808fc2ea = (flag2 ? new double?(itemHeight) : ((double?)null));
				}
				else
				{
					xbe7295808fc2ea = (flag ? new double?(itemWidth) : ((double?)null));
				}
				UIElementCollection children = ((Panel)this).Children;
				count = ((PresentationFrameworkCollection<UIElement>)(object)children).Count;
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					if (num3 >= count)
					{
						if (num2 < count)
						{
							x70a878994a08032a(num2, count, xbe7295808fc2ea, num, x8920576b27083919.xe64f195a74f84154);
						}
						return finalSize;
					}
					UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)children)[num3];
					double width;
					if (!flag)
					{
						Size desiredSize = val.DesiredSize;
						width = desiredSize.Width;
					}
					else
					{
						width = itemWidth;
					}
					double height;
					if (!flag2)
					{
						Size desiredSize2 = val.DesiredSize;
						height = desiredSize2.Height;
					}
					else
					{
						height = itemHeight;
					}
					x8920576b27083918 x8920576b27083921 = new x8920576b27083918(orientation, width, height);
					if (!x7d7b3b95228ef6b5.xb2a8ceba4be84fff(x8920576b27083919.x2db15ca75eb96b9d + x8920576b27083921.x2db15ca75eb96b9d, x8920576b27083920.x2db15ca75eb96b9d))
					{
						x8920576b27083919.x2db15ca75eb96b9d += x8920576b27083921.x2db15ca75eb96b9d;
						if (15 != 0)
						{
							x8920576b27083919.xe64f195a74f84154 = Math.Max(x8920576b27083919.xe64f195a74f84154, x8920576b27083921.xe64f195a74f84154);
							goto IL_004b;
						}
					}
					x70a878994a08032a(num2, num3, xbe7295808fc2ea, num, x8920576b27083919.xe64f195a74f84154);
					num += x8920576b27083919.xe64f195a74f84154;
					x8920576b27083919 = x8920576b27083921;
					if (x7d7b3b95228ef6b5.xb2a8ceba4be84fff(x8920576b27083921.x2db15ca75eb96b9d, x8920576b27083920.x2db15ca75eb96b9d))
					{
						x70a878994a08032a(num3, ++num3, xbe7295808fc2ea, num, x8920576b27083921.xe64f195a74f84154);
						num += x8920576b27083919.xe64f195a74f84154;
						x8920576b27083919 = new x8920576b27083918(orientation);
						if ((num3 & 0) != 0)
						{
							break;
						}
					}
					num2 = num3;
					goto IL_004b;
					IL_004b:
					num3++;
				}
			}
			while ((uint)(count + count) < 0u);
		}
	}

	private void x70a878994a08032a(int x3037ce63285f594d, int x384a654902708cb1, double? xbe7295808fc2ea62, double x9219333e5585848e, double x3c3d969a485d3e1b)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		Orientation orientation = Orientation;
		bool flag = (int)orientation == 1;
		UIElementCollection children = ((Panel)this).Children;
		for (int i = x3037ce63285f594d; i < x384a654902708cb1; i++)
		{
			UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)children)[i];
			Size desiredSize = val.DesiredSize;
			double width = desiredSize.Width;
			Size desiredSize2 = val.DesiredSize;
			x8920576b27083918 x8920576b27083919 = new x8920576b27083918(orientation, width, desiredSize2.Height);
			double num2 = (xbe7295808fc2ea62.HasValue ? xbe7295808fc2ea62.Value : x8920576b27083919.x2db15ca75eb96b9d);
			Rect val2 = (flag ? new Rect(num, x9219333e5585848e, num2, x3c3d969a485d3e1b) : new Rect(x9219333e5585848e, num, x3c3d969a485d3e1b, num2));
			val.Arrange(val2);
			num += num2;
		}
	}

	static WrapPanel()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
	}
}
