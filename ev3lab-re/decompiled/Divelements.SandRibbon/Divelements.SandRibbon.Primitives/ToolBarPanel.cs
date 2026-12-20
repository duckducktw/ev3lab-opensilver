using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandRibbon.Primitives;

public class ToolBarPanel : Panel
{
	public static readonly DependencyProperty IsRelocatedProperty;

	private ToolBar x2183afa7b8ad9896;

	private ItemsControl x9e191c74ed45fec4;

	private Panel xd3b921088fe5561c;

	internal ToolBar x9ae6d8e6036b80a5
	{
		get
		{
			return x2183afa7b8ad9896;
		}
		set
		{
			if (value != x2183afa7b8ad9896)
			{
				x2183afa7b8ad9896 = value;
				((UIElement)this).InvalidateMeasure();
			}
		}
	}

	internal Panel xd36dd6f3a3b55a3b
	{
		get
		{
			return xd3b921088fe5561c;
		}
		set
		{
			if (value != xd3b921088fe5561c)
			{
				if (xd3b921088fe5561c != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)xd3b921088fe5561c.Children).Clear();
				}
				xd3b921088fe5561c = value;
				((UIElement)this).InvalidateMeasure();
			}
		}
	}

	static ToolBarPanel()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		IsRelocatedProperty = DependencyProperty.RegisterAttached("IsRelocated", typeof(bool), typeof(ToolBarPanel), new PropertyMetadata((object)false));
	}

	public ToolBarPanel()
	{
		((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)0;
	}

	private ItemsControl xd2e495966b40f903()
	{
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)this);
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

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (x9e191c74ed45fec4 == null)
		{
			return finalSize;
		}
		double num = 0.0;
		foreach (object item in (PresentationFrameworkCollection<object>)(object)x9e191c74ed45fec4.Items)
		{
			UIElement val = (UIElement)((item is UIElement) ? item : null);
			if (val != null && !GetIsRelocated(val))
			{
				double num2 = num;
				Size desiredSize = val.DesiredSize;
				val.Arrange(new Rect(num2, 0.0, desiredSize.Width, finalSize.Height));
				double num3 = num;
				Size desiredSize2 = val.DesiredSize;
				num = num3 + desiredSize2.Width;
			}
		}
		return new Size(num, finalSize.Height);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (x9e191c74ed45fec4 == null)
		{
			x9e191c74ed45fec4 = xd2e495966b40f903();
			if (x9e191c74ed45fec4 == null)
			{
				return new Size(0.0, 0.0);
			}
		}
		Size result = new Size(0.0, 0.0);
		bool flag = false;
		if (xd36dd6f3a3b55a3b != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)xd36dd6f3a3b55a3b.Children).Clear();
		}
		foreach (object item in (PresentationFrameworkCollection<object>)(object)x9e191c74ed45fec4.Items)
		{
			UIElement val = (UIElement)((item is UIElement) ? item : null);
			if (val == null)
			{
				continue;
			}
			val.Measure(new Size(double.PositiveInfinity, availableSize.Height));
			if (!flag)
			{
				double width = result.Width;
				Size desiredSize = val.DesiredSize;
				if (!(width + desiredSize.Width > availableSize.Width))
				{
					x05898395fd0dc801(val);
					val.Measure(availableSize);
					double width2 = result.Width;
					Size desiredSize2 = val.DesiredSize;
					result.Width = width2 + desiredSize2.Width;
					double height = result.Height;
					Size desiredSize3 = val.DesiredSize;
					result.Height = Math.Max(height, desiredSize3.Height);
					xd2874352d9ad5f08(val, xbcea506a33cf9111: false);
					continue;
				}
			}
			flag = true;
			x691551480351ce23(val);
			xd2874352d9ad5f08(val, xbcea506a33cf9111: true);
		}
		if (x9ae6d8e6036b80a5 != null)
		{
			x9ae6d8e6036b80a5.HasChevronedItems = flag;
		}
		return result;
	}

	private void x691551480351ce23(UIElement x4bbc2c453c470189)
	{
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains(x4bbc2c453c470189))
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove(x4bbc2c453c470189);
		}
		if (xd36dd6f3a3b55a3b != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)xd36dd6f3a3b55a3b.Children).Add(x4bbc2c453c470189);
		}
	}

	private void x05898395fd0dc801(UIElement x4bbc2c453c470189)
	{
		if (!((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains(x4bbc2c453c470189))
		{
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)x4bbc2c453c470189);
			Panel val = (Panel)(object)((parent is Panel) ? parent : null);
			if (val != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove(x4bbc2c453c470189);
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add(x4bbc2c453c470189);
		}
	}

	private static void xd2874352d9ad5f08(UIElement x4bbc2c453c470189, bool xbcea506a33cf9111)
	{
		if (x4bbc2c453c470189 == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)x4bbc2c453c470189).SetValue(IsRelocatedProperty, (object)xbcea506a33cf9111);
	}

	[Category("Common Properties")]
	public static bool GetIsRelocated(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (bool)((DependencyObject)element).GetValue(IsRelocatedProperty);
	}
}
