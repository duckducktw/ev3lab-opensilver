using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class LimitedInfinityPanel : Panel
{
	public static readonly DependencyProperty PreferredWidthProperty;

	public static readonly DependencyProperty PreferredHeightProperty;

	public static readonly DependencyProperty BaseSizeProperty;

	public static readonly DependencyProperty ScaledSizeProperty;

	[Category("Layout")]
	public double PreferredWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PreferredWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PreferredWidthProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double PreferredHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PreferredHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PreferredHeightProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double BaseSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BaseSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BaseSizeProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double ScaledSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaledSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaledSizeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LimitedInfinityPanel()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		PreferredWidthProperty = DependencyProperty.Register("PreferredWidth", typeof(double), typeof(LimitedInfinityPanel), new PropertyMetadata((object)double.PositiveInfinity, (PropertyChangedCallback)PreferredWidthChangedShim));
		PreferredHeightProperty = DependencyProperty.Register("PreferredHeight", typeof(double), typeof(LimitedInfinityPanel), new PropertyMetadata((object)double.PositiveInfinity, (PropertyChangedCallback)PreferredHeightChangedShim));
		BaseSizeProperty = DependencyProperty.Register("BaseSize", typeof(double), typeof(LimitedInfinityPanel), new PropertyMetadata((object)1.0, (PropertyChangedCallback)BaseSizeChangedShim));
		ScaledSizeProperty = DependencyProperty.Register("ScaledSize", typeof(double), typeof(LimitedInfinityPanel), new PropertyMetadata((object)1.0, (PropertyChangedCallback)ScaledSizeChangedShim));
	}

	private static void PreferredWidthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LimitedInfinityPanel limitedInfinityPanel = (LimitedInfinityPanel)(object)d;
		((UIElement)limitedInfinityPanel).InvalidateMeasure();
	}

	private static void PreferredHeightChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LimitedInfinityPanel limitedInfinityPanel = (LimitedInfinityPanel)(object)d;
		((UIElement)limitedInfinityPanel).InvalidateMeasure();
	}

	private static void BaseSizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LimitedInfinityPanel limitedInfinityPanel = (LimitedInfinityPanel)(object)d;
		((UIElement)limitedInfinityPanel).InvalidateMeasure();
	}

	private static void ScaledSizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LimitedInfinityPanel limitedInfinityPanel = (LimitedInfinityPanel)(object)d;
		((UIElement)limitedInfinityPanel).InvalidateMeasure();
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		double num = ScaledSize / BaseSize;
		double num2 = PreferredWidth * num;
		double num3 = PreferredHeight * num;
		bool flag = double.IsInfinity(constraint.Width);
		bool flag2 = double.IsInfinity(constraint.Height);
		bool flag3 = flag2 != flag;
		if (flag3)
		{
			if (double.IsInfinity(PreferredHeight) || double.IsInfinity(PreferredWidth))
			{
				if (flag)
				{
					if (!double.IsInfinity(PreferredWidth))
					{
						constraint = new Size(PreferredWidth, constraint.Height);
					}
				}
				else if (!double.IsInfinity(PreferredHeight))
				{
					constraint = new Size(constraint.Width, PreferredHeight);
				}
				flag3 = false;
			}
			else if (flag)
			{
				double num4 = PreferredWidth / PreferredHeight;
				constraint = new Size(constraint.Height * num4, constraint.Height);
				flag = false;
			}
			else
			{
				double num5 = PreferredHeight / PreferredWidth;
				constraint = new Size(constraint.Width, constraint.Width * num5);
				flag2 = false;
			}
		}
		double num6 = 0.0;
		double num7 = 0.0;
		bool flag4 = false;
		IEnumerable<UIElement> enumerable = ((IEnumerable)((Panel)this).Children).Cast<UIElement>().WhereNotNull();
		foreach (UIElement item in enumerable)
		{
			item.Measure(constraint);
			double val = num6;
			Size desiredSize = item.DesiredSize;
			num6 = Math.Max(val, desiredSize.Width);
			double val2 = num7;
			Size desiredSize2 = item.DesiredSize;
			num7 = Math.Max(val2, desiredSize2.Height);
		}
		if (!double.IsInfinity(PreferredWidth) && flag && num6 < num2)
		{
			flag4 = true;
			num6 = num2;
		}
		if (!double.IsInfinity(PreferredHeight) && flag2 && num7 < num3)
		{
			flag4 = true;
			num7 = num3;
		}
		Size val3 = (Size)(flag3 ? constraint : new Size(num6, num7));
		if (flag4)
		{
			foreach (UIElement item2 in enumerable)
			{
				item2.Measure(val3);
			}
		}
		return val3;
	}

	protected override Size ArrangeOverride(Size arrangeSize)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Rect val = new Rect(0.0, 0.0, arrangeSize.Width, arrangeSize.Height);
		IEnumerable<UIElement> enumerable = ((IEnumerable)((Panel)this).Children).Cast<UIElement>().WhereNotNull();
		foreach (UIElement item in enumerable)
		{
			item.Arrange(val);
		}
		return arrangeSize;
	}
}
