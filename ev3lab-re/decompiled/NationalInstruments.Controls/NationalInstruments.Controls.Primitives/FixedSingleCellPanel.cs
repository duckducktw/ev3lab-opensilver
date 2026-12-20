using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class FixedSingleCellPanel : Panel
{
	public static readonly DependencyProperty IsFixedProperty;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static FixedSingleCellPanel()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		IsFixedProperty = DependencyProperty.RegisterAttached("IsFixed", typeof(bool), typeof(FixedSingleCellPanel), new PropertyMetadata((object)false));
	}

	public static bool GetIsFixed(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (bool)((DependencyObject)element).GetValue(IsFixedProperty);
	}

	public static void SetIsFixed(UIElement element, bool value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(IsFixedProperty, (object)value);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		Size val = new Size(0.0, 0.0);
		bool flag = true;
		IEnumerable<UIElement> source = from UIElement u in (IEnumerable)((Panel)this).Children
			where u != null
			select u;
		foreach (UIElement item in source.Where(GetIsFixed))
		{
			if (item != null)
			{
				if (flag)
				{
					item.Measure(availableSize);
					Size desiredSize = item.DesiredSize;
					double width = desiredSize.Width;
					Size desiredSize2 = item.DesiredSize;
					val = new Size(width, desiredSize2.Height);
					flag = false;
				}
				else
				{
					item.Measure(val);
				}
			}
		}
		foreach (UIElement item2 in source.Where((UIElement e) => !GetIsFixed(e)))
		{
			if (item2 != null)
			{
				item2.Measure(val);
			}
		}
		return val;
	}

	private Rect CalculateRectWithinRect(UIElement child, double top, double left, Size finalSize, bool useContainerAlignment)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected I4, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected I4, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
		Rect result;
		if (val == null)
		{
			result = new Rect(top, left, finalSize.Width, finalSize.Height);
		}
		else
		{
			VerticalAlignment val2 = (useContainerAlignment ? ((FrameworkElement)this).VerticalAlignment : val.VerticalAlignment);
			VerticalAlignment val3 = val2;
			double num;
			double num2;
			switch ((int)val3)
			{
			default:
			{
				num = 0.0;
				double height5 = finalSize.Height;
				Size desiredSize5 = ((UIElement)val).DesiredSize;
				num2 = Math.Min(height5, desiredSize5.Height);
				break;
			}
			case 2:
			{
				double height3 = finalSize.Height;
				Size desiredSize3 = ((UIElement)val).DesiredSize;
				num = Math.Max(0.0, height3 - desiredSize3.Height);
				double height4 = finalSize.Height;
				Size desiredSize4 = ((UIElement)val).DesiredSize;
				num2 = Math.Min(height4, desiredSize4.Height);
				break;
			}
			case 1:
			{
				double height = finalSize.Height;
				Size desiredSize = ((UIElement)val).DesiredSize;
				num = Math.Max(0.0, height - desiredSize.Height) / 2.0;
				double height2 = finalSize.Height;
				Size desiredSize2 = ((UIElement)val).DesiredSize;
				num2 = Math.Min(height2, desiredSize2.Height);
				break;
			}
			case 3:
				num = 0.0;
				num2 = finalSize.Height;
				break;
			}
			HorizontalAlignment val4 = (useContainerAlignment ? ((FrameworkElement)this).HorizontalAlignment : val.HorizontalAlignment);
			HorizontalAlignment val5 = val4;
			double num3;
			double num4;
			switch ((int)val5)
			{
			default:
			{
				num3 = 0.0;
				double width5 = finalSize.Width;
				Size desiredSize10 = ((UIElement)val).DesiredSize;
				num4 = Math.Min(width5, desiredSize10.Width);
				break;
			}
			case 2:
			{
				double width3 = finalSize.Width;
				Size desiredSize8 = ((UIElement)val).DesiredSize;
				num3 = Math.Max(0.0, width3 - desiredSize8.Width);
				double width4 = finalSize.Width;
				Size desiredSize9 = ((UIElement)val).DesiredSize;
				num4 = Math.Min(width4, desiredSize9.Width);
				break;
			}
			case 1:
			{
				double width = finalSize.Width;
				Size desiredSize6 = ((UIElement)val).DesiredSize;
				num3 = Math.Max(0.0, width - desiredSize6.Width) / 2.0;
				double width2 = finalSize.Width;
				Size desiredSize7 = ((UIElement)val).DesiredSize;
				num4 = Math.Min(width2, desiredSize7.Width);
				break;
			}
			case 3:
				num3 = 0.0;
				num4 = finalSize.Width;
				break;
			}
			result = new Rect(num3 + top, num + left, num4, num2);
		}
		return result;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		Rect val = new Rect(0.0, 0.0, finalSize.Width, finalSize.Height);
		Size val2 = new Size(finalSize.Width, finalSize.Height);
		bool flag = true;
		IEnumerable<UIElement> source = ((IEnumerable)((Panel)this).Children).Cast<UIElement>();
		foreach (UIElement item in source.Where(GetIsFixed))
		{
			if (item != null)
			{
				if (flag)
				{
					Rect val3 = CalculateRectWithinRect(item, 0.0, 0.0, finalSize, useContainerAlignment: true);
					item.Arrange(val3);
					FrameworkElement val4 = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
					val = ((val4 == null) ? val3 : new Rect(val3.Left, val3.Top, val4.ActualWidth, val4.ActualHeight));
					val2 = new Size(val.Width, val.Height);
					flag = false;
				}
				else
				{
					Rect val5 = CalculateRectWithinRect(item, val.Top, val.Left, val2, useContainerAlignment: false);
					item.Arrange(val5);
				}
			}
		}
		foreach (UIElement item2 in source.Where((UIElement e) => !GetIsFixed(e)))
		{
			if (item2 != null)
			{
				Rect val6 = CalculateRectWithinRect(item2, val.Top, val.Left, val2, useContainerAlignment: false);
				item2.Arrange(val6);
			}
		}
		return val2;
	}
}
