using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.Primitives;

public sealed class RelativeMarginPanel : Panel
{
	public static readonly DependencyProperty RelativeMarginProperty;

	[Category("Layout")]
	public Thickness RelativeMargin
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(RelativeMarginProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(RelativeMarginProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RelativeMarginPanel()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		RelativeMarginProperty = DependencyProperty.Register("RelativeMargin", typeof(Thickness), typeof(RelativeMarginPanel), new PropertyMetadata((object)default(Thickness), (PropertyChangedCallback)RelativeMarginChangedShim));
	}

	private static void RelativeMarginChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RelativeMarginPanel relativeMarginPanel = (RelativeMarginPanel)(object)d;
		((UIElement)relativeMarginPanel).InvalidateMeasure();
	}

	public RelativeMarginPanel()
	{
		((UIElement)this).UseLayoutRounding = false;
	}

	internal static Size GetSizeFactor(Thickness relativeMargin)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(0.0, 1.0 - (relativeMargin.Left + relativeMargin.Right) * 0.5);
		double num2 = Math.Max(0.0, 1.0 - (relativeMargin.Top + relativeMargin.Bottom) * 0.5);
		return new Size(num, num2);
	}

	internal static Size ScaleDownByRelativeMargin(Size original, Size factor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		double num = original.Width * factor.Width;
		double num2 = original.Height * factor.Height;
		return new Size(num, num2);
	}

	internal static Size ScaleUpByRelativeMargin(double actualWidth, double actualHeight, Size factor, Size availableSize)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (0.0 == factor.Width)
		{
			return availableSize;
		}
		double num = actualWidth / factor.Width;
		double num2 = actualHeight / factor.Height;
		return new Size(num, num2);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return MeasureInternal(availableSize, isTest: false);
	}

	internal Size MeasureInternal(Size availableSize, bool isTest)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Size sizeFactor = GetSizeFactor(RelativeMargin);
		Size val = ScaleDownByRelativeMargin(availableSize, sizeFactor);
		double num;
		double num2;
		if (isTest)
		{
			num = val.Width;
			num2 = val.Height;
		}
		else
		{
			num = (num2 = 0.0);
			foreach (UIElement item in ((IEnumerable)((Panel)this).Children).OfType<UIElement>())
			{
				item.Measure(val);
				double val2 = num2;
				Size desiredSize = item.DesiredSize;
				num2 = Math.Max(val2, desiredSize.Height);
				double val3 = num;
				Size desiredSize2 = item.DesiredSize;
				num = Math.Max(val3, desiredSize2.Width);
			}
		}
		return ScaleUpByRelativeMargin(num, num2, sizeFactor, availableSize);
	}

	private static double GetLeft(double horizontalMargin, Thickness relativeMargin)
	{
		double num = relativeMargin.Left + relativeMargin.Right;
		if (num == 0.0)
		{
			return 0.0;
		}
		return horizontalMargin * relativeMargin.Left / num;
	}

	private static double GetTop(double verticalMargin, Thickness relativeMargin)
	{
		double num = relativeMargin.Top + relativeMargin.Bottom;
		if (num == 0.0)
		{
			return 0.0;
		}
		return verticalMargin * relativeMargin.Top / num;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		Rect elementRect;
		return ArrangeInternal(finalSize, isTest: false, out elementRect);
	}

	internal Size ArrangeInternal(Size finalSize, bool isTest, out Rect elementRect)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Thickness relativeMargin = RelativeMargin;
		Size val = ScaleDownByRelativeMargin(finalSize, GetSizeFactor(relativeMargin));
		double left = GetLeft(finalSize.Width - val.Width, relativeMargin);
		double top = GetTop(finalSize.Height - val.Height, relativeMargin);
		elementRect = new Rect(left, top, val.Width, val.Height);
		if (!isTest)
		{
			foreach (UIElement item in ((IEnumerable)((Panel)this).Children).OfType<UIElement>())
			{
				item.Arrange(elementRect);
			}
		}
		return finalSize;
	}
}
