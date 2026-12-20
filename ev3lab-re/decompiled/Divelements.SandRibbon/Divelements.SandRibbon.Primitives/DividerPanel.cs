using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandRibbon.Primitives;

public class DividerPanel : Panel
{
	public static readonly DependencyProperty DividerDarkBrushProperty;

	public static readonly DependencyProperty DividerLightBrushProperty;

	private List<UIElement> xffd861c4fc9ace66;

	private List<Border> x06a42e5ebad4944c;

	public Brush DividerDarkBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(DividerDarkBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DividerDarkBrushProperty, (object)value);
		}
	}

	public Brush DividerLightBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(DividerLightBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DividerLightBrushProperty, (object)value);
		}
	}

	static DividerPanel()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		DividerDarkBrushProperty = DependencyProperty.Register("DividerDarkBrush", typeof(Brush), typeof(DividerPanel), new PropertyMetadata((object)null, (PropertyChangedCallback)x2fb1568c6d8edfd7));
		DividerLightBrushProperty = DependencyProperty.Register("DividerLightBrush", typeof(Brush), typeof(DividerPanel), new PropertyMetadata((object)null, (PropertyChangedCallback)x2fb1568c6d8edfd7));
	}

	public DividerPanel()
	{
		xffd861c4fc9ace66 = new List<UIElement>();
		x06a42e5ebad4944c = new List<Border>();
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		for (int i = 0; i < xffd861c4fc9ace66.Count; i++)
		{
			UIElement val = xffd861c4fc9ace66[i];
			double num2 = num;
			Size desiredSize = xffd861c4fc9ace66[i].DesiredSize;
			val.Arrange(new Rect(num2, 0.0, desiredSize.Width, finalSize.Height));
			double num3 = num;
			Size desiredSize2 = xffd861c4fc9ace66[i].DesiredSize;
			num = num3 + desiredSize2.Width;
			if (i < xffd861c4fc9ace66.Count - 1)
			{
				((UIElement)x06a42e5ebad4944c[i]).Arrange(new Rect(num - 1.0, 0.0, 2.0, finalSize.Height));
			}
			else
			{
				((UIElement)x06a42e5ebad4944c[i]).Arrange(new Rect(0.0, 0.0, 0.0, 0.0));
			}
		}
		return finalSize;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Size result = new Size(0.0, 0.0);
		foreach (UIElement item in xffd861c4fc9ace66)
		{
			item.Measure(availableSize);
			double width = result.Width;
			Size desiredSize = item.DesiredSize;
			result.Width = width + desiredSize.Width;
			double height = result.Height;
			Size desiredSize2 = item.DesiredSize;
			result.Height = Math.Max(height, desiredSize2.Height);
		}
		foreach (Border item2 in x06a42e5ebad4944c)
		{
			((UIElement)item2).Measure(new Size(2.0, availableSize.Height));
		}
		return result;
	}

	public void AddElement(int index, UIElement item)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		xffd861c4fc9ace66.Insert(index, item);
		Border val = new Border();
		Canvas.SetZIndex((UIElement)(object)val, 1);
		val.BorderThickness = new Thickness(1.0, 0.0, 0.0, 0.0);
		val.BorderBrush = DividerDarkBrush;
		val.Background = DividerLightBrush;
		x06a42e5ebad4944c.Insert(index, val);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add(item);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val);
		((UIElement)this).InvalidateMeasure();
	}

	public void RemoveElement(UIElement item)
	{
		int index = xffd861c4fc9ace66.IndexOf(item);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove(item);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)x06a42e5ebad4944c[index]);
		xffd861c4fc9ace66.Remove(item);
		x06a42e5ebad4944c.RemoveAt(index);
		((UIElement)this).InvalidateMeasure();
	}

	private static void x2fb1568c6d8edfd7(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		DividerPanel dividerPanel = (DividerPanel)(object)x4bbc2c453c470189;
		foreach (Border item in dividerPanel.x06a42e5ebad4944c)
		{
			item.BorderBrush = dividerPanel.DividerDarkBrush;
			item.Background = dividerPanel.DividerLightBrush;
		}
	}
}
