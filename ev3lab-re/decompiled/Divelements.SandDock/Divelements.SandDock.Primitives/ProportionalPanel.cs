using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandDock.Primitives;

public class ProportionalPanel : Panel
{
	public static readonly DependencyProperty WorkingSizeProperty;

	public static readonly DependencyProperty OrientationProperty;

	internal static Size x678a32e378f73fe6;

	internal static double x5ee4c7a4e772b1da;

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

	static ProportionalPanel()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		x678a32e378f73fe6 = new Size(240.0, 180.0);
		x5ee4c7a4e772b1da = 15.0;
		WorkingSizeProperty = DependencyProperty.RegisterAttached("WorkingSize", typeof(Size), typeof(ProportionalPanel), new PropertyMetadata((object)Size.Empty, (PropertyChangedCallback)x6723505c5d17a271));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(ProportionalPanel), new PropertyMetadata((object)(Orientation)0));
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected Obj, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		if (availableSize.Width == double.PositiveInfinity)
		{
			availableSize.Width = 0.0;
			foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
			{
				FrameworkElement element = item;
				Size workingSize = GetWorkingSize(element);
				double width = workingSize.Width;
				if (!double.IsPositiveInfinity(width) && !double.IsNegativeInfinity(width) && !double.IsNaN(width))
				{
					availableSize.Width += width;
				}
			}
		}
		if (availableSize.Height == double.PositiveInfinity)
		{
			availableSize.Height = 0.0;
			foreach (FrameworkElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
			{
				FrameworkElement element2 = item2;
				Size workingSize2 = GetWorkingSize(element2);
				double height = workingSize2.Height;
				if (!double.IsPositiveInfinity(height) && !double.IsNegativeInfinity(height) && !double.IsNaN(height))
				{
					availableSize.Height += height;
				}
			}
		}
		foreach (FrameworkElement item3 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			FrameworkElement val = item3;
			Size workingSize3 = GetWorkingSize(val);
			if (workingSize3.IsEmpty)
			{
				((UIElement)val).Measure(new Size(4.0, 4.0));
			}
		}
		x5bc9adfc9699501f(out var x4a6e2318f95f7b6b, out var xa8bb83fa659249cb);
		double num = Math.Max(((int)Orientation == 0) ? (availableSize.Height - xa8bb83fa659249cb) : (availableSize.Width - xa8bb83fa659249cb), 0.0);
		foreach (FrameworkElement item4 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			FrameworkElement val2 = item4;
			Size workingSize4 = GetWorkingSize(val2);
			if (!workingSize4.IsEmpty)
			{
				if ((int)Orientation == 0)
				{
					((UIElement)val2).Measure(new Size(availableSize.Width, workingSize4.Height / x4a6e2318f95f7b6b * num));
				}
				else
				{
					((UIElement)val2).Measure(new Size(workingSize4.Width / x4a6e2318f95f7b6b * num, availableSize.Height));
				}
			}
		}
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count == 0)
		{
			if ((int)Orientation == 0)
			{
				return new Size(0.0, availableSize.Height);
			}
			return new Size(availableSize.Width, 0.0);
		}
		return availableSize;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		x5bc9adfc9699501f(out var x4a6e2318f95f7b6b, out var xa8bb83fa659249cb);
		double num2 = (((int)Orientation == 0) ? (finalSize.Height - xa8bb83fa659249cb) : (finalSize.Width - xa8bb83fa659249cb));
		foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			FrameworkElement val = item;
			Size workingSize = GetWorkingSize(val);
			double num3;
			if (!workingSize.IsEmpty)
			{
				num3 = (((int)Orientation != 0) ? Math.Max(workingSize.Width / x4a6e2318f95f7b6b * num2, x5ee4c7a4e772b1da) : Math.Max(workingSize.Height / x4a6e2318f95f7b6b * num2, x5ee4c7a4e772b1da));
			}
			else
			{
				double num4;
				if ((int)Orientation != 0)
				{
					Size desiredSize = ((UIElement)val).DesiredSize;
					num4 = desiredSize.Width;
				}
				else
				{
					Size desiredSize2 = ((UIElement)val).DesiredSize;
					num4 = desiredSize2.Height;
				}
				num3 = num4;
			}
			if ((int)Orientation == 0)
			{
				((UIElement)val).Arrange(new Rect(0.0, num, finalSize.Width, num3));
				num += num3;
			}
			else
			{
				((UIElement)val).Arrange(new Rect(num, 0.0, num3, finalSize.Height));
				num += num3;
			}
		}
		return finalSize;
	}

	private void x5bc9adfc9699501f(out double x4a6e2318f95f7b6b, out double xa8bb83fa659249cb)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		x4a6e2318f95f7b6b = 0.0;
		xa8bb83fa659249cb = 0.0;
		foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			FrameworkElement val = item;
			Size workingSize = GetWorkingSize(val);
			if (workingSize.IsEmpty)
			{
				double num = xa8bb83fa659249cb;
				double num2;
				if ((int)Orientation != 0)
				{
					Size desiredSize = ((UIElement)val).DesiredSize;
					num2 = desiredSize.Width;
				}
				else
				{
					Size desiredSize2 = ((UIElement)val).DesiredSize;
					num2 = desiredSize2.Height;
				}
				xa8bb83fa659249cb = num + num2;
			}
			else
			{
				x4a6e2318f95f7b6b += (((int)Orientation == 0) ? workingSize.Height : workingSize.Width);
			}
		}
	}

	public static void SetWorkingSize(FrameworkElement element, Size value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(WorkingSizeProperty, (object)value);
	}

	public static Size GetWorkingSize(FrameworkElement element)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (Size)((DependencyObject)element).GetValue(WorkingSizeProperty);
	}

	private static void x6723505c5d17a271(DependencyObject xb330e6c5348f97c7, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)xb330e6c5348f97c7;
		if (VisualTreeHelper.GetParent((DependencyObject)(object)val) is ProportionalPanel proportionalPanel)
		{
			((UIElement)proportionalPanel).InvalidateMeasure();
		}
	}
}
