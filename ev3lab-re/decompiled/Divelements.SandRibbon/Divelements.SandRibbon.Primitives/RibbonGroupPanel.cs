using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon.Primitives;

public class RibbonGroupPanel : StripPanel
{
	private delegate void x7008796467fbe6d8(RibbonGroup group, RibbonGroupVariant variant);

	public static readonly DependencyProperty AutoCollapseGroupsProperty;

	private PagingScrollViewer x304db5978f2aebdf;

	internal static bool x619c05a7c3d7bfc4;

	public bool AutoCollapseGroups
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AutoCollapseGroupsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AutoCollapseGroupsProperty, (object)value);
		}
	}

	static RibbonGroupPanel()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		AutoCollapseGroupsProperty = DependencyProperty.Register("AutoCollapseGroups", typeof(bool), typeof(RibbonGroupPanel), new PropertyMetadata((object)false, (PropertyChangedCallback)x987c43deaff0b0b2));
	}

	public RibbonGroupPanel()
	{
		ItemSpacing = 2.0;
	}

	private double x36d0db49ed899989(RibbonGroup xe2c9497bf778cd2b, RibbonGroupVariant xfcc1227758b6239a)
	{
		return xe2c9497bf778cd2b.xa828953899532b6a(xfcc1227758b6239a);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		Dictionary<RibbonGroup, double> dictionary2 = null;
		int num4 = default;
		double num3 = default;
		GroupVariant groupVariant = null;
		double num5 = default;
		bool flag2 = default;
		GroupVariant[] array = null;
		num4 = default;
		num3 = default;
		groupVariant = null;
		num5 = default;
		flag2 = default;
		array = null;
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<RibbonGroup, RibbonGroupVariant> dictionary = new Dictionary<RibbonGroup, RibbonGroupVariant>();
		double num = default;
		if ((uint)num > uint.MaxValue)
		{
			goto IL_001b;
		}
		if (x304db5978f2aebdf == null)
		{
			x304db5978f2aebdf = PagingScrollViewer.xef4216d8ea5fbde6((UIElement)(object)this);
			if (x304db5978f2aebdf != null)
			{
				x304db5978f2aebdf.x2ee5ca4c54aa03f2 += x1736516fe4a56711;
			}
		}
		if (x304db5978f2aebdf != null)
		{
			Size x995d59b66869e = x304db5978f2aebdf.x995d59b66869e551;
			double num2 = x995d59b66869e.Width - 2.0;
			Size x995d59b66869e2 = x304db5978f2aebdf.x995d59b66869e551;
			availableSize = new Size(num2, x995d59b66869e2.Height);
		}
		List<GroupVariant> list = new List<GroupVariant>();
		foreach (RibbonGroup item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			bool flag = false;
			foreach (GroupVariant variant in item.Variants)
			{
				list.Add(variant);
				if (variant.Variant == RibbonGroupVariant.Collapsed)
				{
					flag = true;
				}
			}
			if (!flag && AutoCollapseGroups)
			{
				list.Add(new GroupVariant(item, RibbonGroupVariant.Collapsed, int.MaxValue));
			}
			dictionary[item] = RibbonGroupVariant.Large;
		}
		array = list.ToArray();
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i].Priority;
		}
		Array.Sort(array2, array);
		foreach (RibbonGroup item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			((UIElement)item2).Measure(new Size(double.PositiveInfinity, availableSize.Height));
		}
		dictionary2 = new Dictionary<RibbonGroup, double>();
		num3 = 0.0;
		flag2 = DesignerProperties.GetIsInDesignMode((DependencyObject)(object)this);
		foreach (RibbonGroup item3 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			dictionary2[item3] = x36d0db49ed899989(item3, RibbonGroupVariant.Large);
			if (double.IsNaN(dictionary2[item3]))
			{
				item3.ActiveVariant = RibbonGroupVariant.Large;
				flag2 = true;
			}
			num3 += dictionary2[item3] + ItemSpacing;
		}
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count != 0)
		{
			num3 -= ItemSpacing;
		}
		num4 = 0;
		goto IL_00ce;
		IL_00ce:
		if (!(num3 > availableSize.Width) || num4 >= array.Length || flag2)
		{
			foreach (RibbonGroup item4 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
			{
				item4.ActiveVariant = dictionary[item4];
			}
			return base.MeasureOverride(availableSize);
		}
		groupVariant = array[num4];
		num5 = x36d0db49ed899989(groupVariant.Group, groupVariant.Variant);
		goto IL_001b;
		IL_001b:
		if (double.IsNaN(num5))
		{
			groupVariant.Group.ActiveVariant = groupVariant.Variant;
			((UIElement)groupVariant.Group).InvalidateMeasure();
			((UIElement)groupVariant.Group).Measure(new Size(double.PositiveInfinity, availableSize.Height));
			num5 = x36d0db49ed899989(groupVariant.Group, groupVariant.Variant);
		}
		dictionary[groupVariant.Group] = groupVariant.Variant;
		num = dictionary2[groupVariant.Group] - num5;
		dictionary2[groupVariant.Group] -= num;
		num3 -= num;
		num4++;
		goto IL_00ce;
	}

	private void x1736516fe4a56711(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		((UIElement)this).InvalidateMeasure();
	}

	private void x2a78935c346df420(RibbonGroup xe2c9497bf778cd2b, RibbonGroupVariant xfcc1227758b6239a)
	{
		xe2c9497bf778cd2b.ActiveVariant = xfcc1227758b6239a;
		((UIElement)xe2c9497bf778cd2b).InvalidateMeasure();
		x619c05a7c3d7bfc4 = true;
	}

	private static void x987c43deaff0b0b2(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonGroupPanel ribbonGroupPanel = (RibbonGroupPanel)(object)x4bbc2c453c470189;
		((UIElement)ribbonGroupPanel).InvalidateMeasure();
	}
}
