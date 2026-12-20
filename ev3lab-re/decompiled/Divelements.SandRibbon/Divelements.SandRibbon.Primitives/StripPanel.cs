using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandRibbon.Primitives;

public class StripPanel : Panel
{
	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty ItemSpacingProperty;

	public static readonly DependencyProperty StretchProperty;

	private double x78477389bfbc448d => 3.0;

	private bool x2166eff9e8a54345 => false;

	[Category("Common Properties")]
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

	[Category("Layout")]
	public double ItemSpacing
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemSpacingProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemSpacingProperty, (object)value);
		}
	}

	static StripPanel()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(StripPanel), new PropertyMetadata((object)(Orientation)1, (PropertyChangedCallback)x5193d3c3b2eaba0d));
		ItemSpacingProperty = DependencyProperty.Register("ItemSpacing", typeof(double), typeof(StripPanel), new PropertyMetadata((object)3.0, (PropertyChangedCallback)x9a41870c533e6094));
		StretchProperty = DependencyProperty.RegisterAttached("Stretch", typeof(bool), typeof(StripPanel), new PropertyMetadata((object)false, (PropertyChangedCallback)x7ca1535fd3f4571b));
	}

	protected virtual bool BeginsNewGroup(UIElement item, UIElement previousItem)
	{
		return false;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Invalid comparison between Unknown and I4
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Invalid comparison between Unknown and I4
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		double num = (((int)Orientation == 1) ? finalSize.Width : finalSize.Height);
		double num2 = 0.0;
		double num3 = 0.0;
		int num4 = 0;
		Dictionary<UIElement, double> dictionary = new Dictionary<UIElement, double>();
		Dictionary<UIElement, double> dictionary2 = new Dictionary<UIElement, double>();
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			Size desiredSize = item.DesiredSize;
			if (!(desiredSize.Width > 0.0))
			{
				continue;
			}
			Size desiredSize2 = item.DesiredSize;
			if (desiredSize2.Height > 0.0)
			{
				dictionary[item] = num3;
				if ((int)Orientation == 1)
				{
					Size desiredSize3 = item.DesiredSize;
					dictionary2[item] = desiredSize3.Width;
				}
				else
				{
					Size desiredSize4 = item.DesiredSize;
					dictionary2[item] = desiredSize4.Height;
				}
				num3 += dictionary2[item];
				num3 += ItemSpacing;
				if (GetStretch(item))
				{
					num2 += dictionary[item];
				}
				num4++;
			}
		}
		if (num4 != 0)
		{
			num3 -= ItemSpacing;
		}
		if (num2 != 0.0 && num3 < num)
		{
			double num5 = num - num3;
			foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
			{
				Size desiredSize5 = item2.DesiredSize;
				if (!(desiredSize5.Width > 0.0))
				{
					continue;
				}
				Size desiredSize6 = item2.DesiredSize;
				if (!(desiredSize6.Height > 0.0) || !GetStretch(item2))
				{
					continue;
				}
				double num6 = dictionary2[item2] / num2 * num5;
				num5 -= num6;
				dictionary2[item2] += num6;
				for (int i = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).IndexOf(item2) + 1; i < ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count; i++)
				{
					Size desiredSize7 = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)[i].DesiredSize;
					if (desiredSize7.Width > 0.0)
					{
						Size desiredSize8 = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)[i].DesiredSize;
						if (desiredSize8.Height > 0.0)
						{
							dictionary[((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)[i]] += num6;
						}
					}
				}
				if (num5 <= 0.0)
				{
					break;
				}
			}
			num3 = num;
		}
		foreach (UIElement item3 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			Size desiredSize9 = item3.DesiredSize;
			if (!(desiredSize9.Width > 0.0))
			{
				continue;
			}
			Size desiredSize10 = item3.DesiredSize;
			if (desiredSize10.Height > 0.0)
			{
				if ((int)Orientation == 1)
				{
					item3.Arrange(new Rect(dictionary[item3], 0.0, dictionary2[item3], finalSize.Height));
				}
				else
				{
					item3.Arrange(new Rect(0.0, dictionary[item3], finalSize.Width, dictionary2[item3]));
				}
			}
		}
		if ((int)Orientation != 1)
		{
			return new Size(finalSize.Width, num3);
		}
		return new Size(num3, finalSize.Height);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Invalid comparison between Unknown and I4
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Invalid comparison between Unknown and I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		Size result = new Size(0.0, 0.0);
		Size val = (((int)Orientation != 1) ? new Size(availableSize.Width, double.PositiveInfinity) : new Size(double.PositiveInfinity, availableSize.Height));
		int num = 0;
		UIElement previousItem = null;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Measure(val);
			Size desiredSize = item.DesiredSize;
			if (!(desiredSize.Width > 0.0))
			{
				continue;
			}
			Size desiredSize2 = item.DesiredSize;
			if (!(desiredSize2.Height > 0.0))
			{
				continue;
			}
			if ((int)Orientation == 1)
			{
				if (BeginsNewGroup(item, previousItem))
				{
					result.Width += x78477389bfbc448d;
				}
				double width = result.Width;
				Size desiredSize3 = item.DesiredSize;
				result.Width = width + desiredSize3.Width;
				double height = result.Height;
				Size desiredSize4 = item.DesiredSize;
				result.Height = Math.Max(height, desiredSize4.Height);
			}
			else
			{
				if (BeginsNewGroup(item, previousItem))
				{
					result.Height += x78477389bfbc448d;
				}
				double width2 = result.Width;
				Size desiredSize5 = item.DesiredSize;
				result.Width = Math.Max(width2, desiredSize5.Width);
				double height2 = result.Height;
				Size desiredSize6 = item.DesiredSize;
				result.Height = height2 + desiredSize6.Height;
			}
			previousItem = item;
			num++;
		}
		if (num != 0)
		{
			if ((int)Orientation == 1)
			{
				result.Width += (double)(num - 1) * ItemSpacing;
			}
			else
			{
				result.Height += (double)(num - 1) * ItemSpacing;
			}
		}
		return result;
	}

	[Category("Layout")]
	public static bool GetStretch(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (bool)((DependencyObject)element).GetValue(StretchProperty);
	}

	public static void SetStretch(UIElement element, bool value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(StretchProperty, (object)value);
	}

	private static void x7ca1535fd3f4571b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		UIElement val = (UIElement)(object)((x4bbc2c453c470189 is UIElement) ? x4bbc2c453c470189 : null);
		if (val != null && VisualTreeHelper.GetParent((DependencyObject)(object)val) is StripPanel stripPanel)
		{
			((UIElement)stripPanel).InvalidateMeasure();
		}
	}

	private static void x5193d3c3b2eaba0d(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		StripPanel stripPanel = (StripPanel)(object)x4bbc2c453c470189;
		((UIElement)stripPanel).InvalidateMeasure();
	}

	private static void x9a41870c533e6094(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		StripPanel stripPanel = (StripPanel)(object)x4bbc2c453c470189;
		((UIElement)stripPanel).InvalidateMeasure();
	}

	private static bool xf2093c9a61450832(object xbcea506a33cf9111)
	{
		return (double)xbcea506a33cf9111 >= 0.0;
	}
}
