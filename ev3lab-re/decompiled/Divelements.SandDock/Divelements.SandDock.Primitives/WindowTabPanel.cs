using System;
using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock.Primitives;

public class WindowTabPanel : Panel
{
	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty AllowShrinkProperty;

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

	public bool AllowShrink
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AllowShrinkProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AllowShrinkProperty, (object)value);
		}
	}

	static WindowTabPanel()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(WindowTabPanel), new PropertyMetadata((object)(Orientation)1));
		AllowShrinkProperty = DependencyProperty.Register("AllowShrink", typeof(bool), typeof(WindowTabPanel), new PropertyMetadata((object)true, (PropertyChangedCallback)xd4657a9d191d7e4f));
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Invalid comparison between Unknown and I4
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Invalid comparison between Unknown and I4
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Orientation == 1 && double.IsInfinity(availableSize.Width))
		{
			double num = 0.0;
			double num2 = 0.0;
			foreach (WindowTab item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
			{
				((UIElement)item).Measure(availableSize);
				double num3 = num;
				Size desiredSize = ((UIElement)item).DesiredSize;
				num = num3 + desiredSize.Width;
				double val = num2;
				Size desiredSize2 = ((UIElement)item).DesiredSize;
				num2 = Math.Max(val, desiredSize2.Height);
			}
			return new Size(num, num2);
		}
		if ((int)Orientation == 0 && double.IsInfinity(availableSize.Height))
		{
			return new Size(0.0, 0.0);
		}
		double num4 = 0.0;
		double num5 = 0.0;
		int num6 = 0;
		foreach (WindowTab item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			num6 += Math.Max(xf504952191814d5b(item2).Length, 1);
		}
		foreach (WindowTab item3 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if ((int)Orientation == 1)
			{
				((UIElement)item3).Measure(new Size((double)Math.Max(xf504952191814d5b(item3).Length, 1) / (double)num6 * availableSize.Width, availableSize.Height));
				double num7 = num4;
				Size desiredSize3 = ((UIElement)item3).DesiredSize;
				num4 = num7 + desiredSize3.Width;
				double val2 = num5;
				Size desiredSize4 = ((UIElement)item3).DesiredSize;
				num5 = Math.Max(val2, desiredSize4.Height);
			}
			else
			{
				((UIElement)item3).Measure(new Size(availableSize.Width, (double)Math.Max(xf504952191814d5b(item3).Length, 1) / (double)num6 * availableSize.Height));
				double num8 = num4;
				Size desiredSize5 = ((UIElement)item3).DesiredSize;
				num4 = num8 + desiredSize5.Height;
				double val3 = num5;
				Size desiredSize6 = ((UIElement)item3).DesiredSize;
				num5 = Math.Max(val3, desiredSize6.Width);
			}
		}
		if ((int)Orientation == 1)
		{
			return new Size(num4, num5);
		}
		return new Size(num5, num4);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			double num2;
			if ((int)Orientation == 1)
			{
				Size desiredSize = item.DesiredSize;
				num2 = desiredSize.Width;
				item.Arrange(new Rect(num, 0.0, num2, finalSize.Height));
			}
			else
			{
				Size desiredSize2 = item.DesiredSize;
				num2 = desiredSize2.Height;
				item.Arrange(new Rect(0.0, num, finalSize.Width, num2));
			}
			num += num2;
		}
		return new Size(finalSize.Width, finalSize.Height);
	}

	private string xf504952191814d5b(WindowTab x067d6ddeefb41622)
	{
		if (x067d6ddeefb41622.Window != null)
		{
			return x067d6ddeefb41622.Window.TabText;
		}
		return string.Empty;
	}

	private static void xd4657a9d191d7e4f(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowTabPanel windowTabPanel = (WindowTabPanel)(object)x4bbc2c453c470189;
		((UIElement)windowTabPanel).InvalidateMeasure();
	}
}
