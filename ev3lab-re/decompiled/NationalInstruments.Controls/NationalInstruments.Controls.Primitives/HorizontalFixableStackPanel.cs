using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Primitives;

public class HorizontalFixableStackPanel : FixableStackPanel
{
	private Dictionary<UIElement, DependencyPropertyListener> _listeners = new Dictionary<UIElement, DependencyPropertyListener>();

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Invalid comparison between Unknown and I4
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double val = 0.0;
		IEnumerable<UIElement> source = from UIElement u in (IEnumerable)((Panel)this).Children
			where u != null
			select u;
		foreach (UIElement item in source.Where(FixableStackPanel.GetIsFixedHeight))
		{
			item.Measure(availableSize);
			if ((int)item.Visibility != 1)
			{
				Size desiredSize = item.DesiredSize;
				double height = desiredSize.Height;
				FrameworkElement val2 = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
				if (val2 != null && (int)val2.VerticalAlignment == 3 && !double.IsInfinity(availableSize.Height))
				{
					height = availableSize.Height;
				}
				val = Math.Max(val, height);
				double num2 = num;
				Size desiredSize2 = item.DesiredSize;
				num = num2 + desiredSize2.Width;
			}
		}
		val = Math.Min(val, availableSize.Height);
		Size val3 = new Size(availableSize.Width, val);
		foreach (UIElement item2 in source.Where((UIElement e) => !FixableStackPanel.GetIsFixedHeight(e)))
		{
			item2.Measure(val3);
			if ((int)item2.Visibility != 1)
			{
				double num3 = num;
				Size desiredSize3 = item2.DesiredSize;
				num = num3 + desiredSize3.Width;
			}
		}
		return new Size(Math.Min(num, availableSize.Width), val);
	}

	private static int GetGridColumn(UIElement element)
	{
		FrameworkElement val = (FrameworkElement)(object)((element is FrameworkElement) ? element : null);
		if (val == null)
		{
			return 0;
		}
		return Grid.GetColumn(val);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<UIElement, DependencyPropertyListener> listener in _listeners)
		{
			listener.Value.Changed -= GridColumnChanged;
		}
		List<UIElement> list = _listeners.Keys.ToList();
		foreach (UIElement item in list)
		{
			if (!((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains(item))
			{
				_listeners.Remove(item);
			}
		}
		IEnumerable<UIElement> source = ((IEnumerable)((Panel)this).Children).Cast<UIElement>();
		IEnumerable<UIElement> source2 = source.Where((UIElement e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)e.Visibility != 1;
		});
		double num = source2.Where((UIElement e) => FixableStackPanel.GetIsFixedWidth(e)).Sum((UIElement e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Size desiredSize2 = e.DesiredSize;
			return desiredSize2.Width;
		});
		double num2 = finalSize.Width - num;
		double num3 = 0.0;
		if (num2 < 0.0)
		{
			num3 = 0.0 - num2;
			num2 = 0.0;
		}
		int num4 = source2.Where((UIElement e) => !FixableStackPanel.GetIsFixedWidth(e)).Count();
		double num5 = ((num4 == 0) ? 0.0 : (num2 / (double)num4));
		int num6 = source2.Where(FixableStackPanel.GetIsFixedWidth).Count();
		double num7 = ((num6 == 0) ? 0.0 : (num3 / (double)num6));
		double num8 = 0.0;
		foreach (UIElement item2 in source.OrderBy(GetGridColumn))
		{
			double num9;
			if (!FixableStackPanel.GetIsFixedWidth(item2))
			{
				num9 = num5;
			}
			else
			{
				Size desiredSize = item2.DesiredSize;
				num9 = Math.Max(0.0, desiredSize.Width - num7);
			}
			double num10 = num9;
			Rect val = new Rect(num8, 0.0, num10, finalSize.Height);
			item2.Arrange(val);
			if ((int)item2.Visibility != 1)
			{
				num8 += num10;
			}
			if (!_listeners.TryGetValue(item2, out var value))
			{
				value = new DependencyPropertyListener((DependencyObject)(object)item2, "(Grid.Column)");
				_listeners[item2] = value;
			}
			value.Changed += GridColumnChanged;
		}
		return finalSize;
	}

	private void GridColumnChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		((UIElement)this).InvalidateArrange();
	}
}
