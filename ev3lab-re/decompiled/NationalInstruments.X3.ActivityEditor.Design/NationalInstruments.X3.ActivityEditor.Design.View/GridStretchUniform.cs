using System;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class GridStretchUniform : Panel
{
	public static readonly DependencyProperty EditModeProperty = DependencyProperty.Register("EditMode", typeof(bool), typeof(GridStretchUniform), new PropertyMetadata((object)false));

	public static readonly DependencyProperty UniformModeProperty = DependencyProperty.Register("UniformMode", typeof(bool), typeof(GridStretchUniform), new PropertyMetadata((object)false, (PropertyChangedCallback)OnRefresh));

	public static readonly DependencyProperty RatioWidthProperty = DependencyProperty.Register("RatioWidth", typeof(double), typeof(GridStretchUniform), new PropertyMetadata((object)1.0, (PropertyChangedCallback)OnRefresh));

	public static readonly DependencyProperty MinRatioWidthProperty = DependencyProperty.Register("MinRatioWidth", typeof(double), typeof(GridStretchUniform), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnRefresh));

	public static readonly DependencyProperty RatioHeightProperty = DependencyProperty.Register("RatioHeight", typeof(double), typeof(GridStretchUniform), new PropertyMetadata((object)1.0, (PropertyChangedCallback)OnRefresh));

	public static readonly DependencyProperty MinRatioHeightProperty = DependencyProperty.Register("MinRatioHeight", typeof(double), typeof(GridStretchUniform), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnRefresh));

	public bool EditMode
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(EditModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EditModeProperty, (object)value);
		}
	}

	public bool UniformMode
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(UniformModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UniformModeProperty, (object)value);
		}
	}

	public double RatioWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RatioWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RatioWidthProperty, (object)value);
		}
	}

	public double MinRatioWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MinRatioWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinRatioWidthProperty, (object)value);
		}
	}

	public double RatioHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RatioHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RatioHeightProperty, (object)value);
		}
	}

	public double MinRatioHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MinRatioHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinRatioHeightProperty, (object)value);
		}
	}

	private static void OnRefresh(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		((GridStretchUniform)(object)sender).Refresh();
	}

	private void Refresh()
	{
		((UIElement)this).InvalidateMeasure();
		((UIElement)this).InvalidateArrange();
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		if (!UniformMode || EditMode)
		{
			Size result = default;
			{
				foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
				{
					item.Measure(new Size(availableSize.Width, availableSize.Height));
					double width = result.Width;
					Size desiredSize = item.DesiredSize;
					result.Width = Math.Max(width, desiredSize.Width);
					double height = result.Height;
					Size desiredSize2 = item.DesiredSize;
					result.Height = Math.Max(height, desiredSize2.Height);
				}
				return result;
			}
		}
		Size result2 = default;
		double num = Math.Floor(availableSize.Height / RatioHeight * RatioWidth);
		double num2 = Math.Floor(availableSize.Width / RatioWidth * RatioHeight);
		if (Math.Min(availableSize.Width, num) == availableSize.Width)
		{
			result2.Width = Math.Floor(num2 / RatioHeight * RatioWidth);
			result2.Height = num2;
		}
		else
		{
			X3Log.DebugLog.Assert(Math.Min(availableSize.Height, num2) == availableSize.Height, "Warning: Math.Min(availableSize.Height, newHeight) != availableSize.Height");
			result2.Width = num;
			result2.Height = Math.Floor(num / RatioWidth * RatioHeight);
		}
		if (result2.Width < MinRatioWidth || result2.Height < MinRatioHeight)
		{
			result2.Width = MinRatioWidth;
			result2.Height = MinRatioHeight;
		}
		foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item2.Measure(new Size(result2.Width, result2.Height));
		}
		return result2;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Arrange(new Rect(0.0, 0.0, finalSize.Width, finalSize.Height));
		}
		return finalSize;
	}

	static GridStretchUniform()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
	}
}
