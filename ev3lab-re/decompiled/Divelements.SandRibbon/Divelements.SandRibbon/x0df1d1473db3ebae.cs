using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Divelements.SandRibbon;

internal static class x0df1d1473db3ebae
{
	public static bool xc12b9374d2082ce5(UIElement x65bb1537d51f4cd7)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Control, Rect> dictionary = x28e56c04ac38c6df(x65bb1537d51f4cd7);
		Point val = xd5b5302acb9681fb(x65bb1537d51f4cd7);
		Control[] x14fea753f9d = new Control[dictionary.Count];
		int num = (int)val.X + 1;
		while (true)
		{
			double num2 = num;
			Size renderSize = x65bb1537d51f4cd7.RenderSize;
			if (!(num2 < renderSize.Width))
			{
				break;
			}
			if (xccc58a1c67a8d40a(dictionary, x14fea753f9d, num, val.Y))
			{
				return true;
			}
			num++;
		}
		if ((int)val.X != -1)
		{
			for (int i = 0; i < (int)val.X; i++)
			{
				if (xccc58a1c67a8d40a(dictionary, x14fea753f9d, i, val.Y))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool xbd044d055be01202(UIElement x65bb1537d51f4cd7)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Control, Rect> dictionary = x28e56c04ac38c6df(x65bb1537d51f4cd7);
		Point val = xd5b5302acb9681fb(x65bb1537d51f4cd7);
		Control[] x14fea753f9d = new Control[dictionary.Count];
		for (int num = (int)val.X - 1; num > 0; num--)
		{
			if (xccc58a1c67a8d40a(dictionary, x14fea753f9d, num, val.Y))
			{
				return true;
			}
		}
		if ((int)val.X != -1)
		{
			Size renderSize = x65bb1537d51f4cd7.RenderSize;
			for (int num2 = (int)renderSize.Width; num2 > (int)val.X; num2--)
			{
				if (xccc58a1c67a8d40a(dictionary, x14fea753f9d, num2, val.Y))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool x5733d59eab84bc62(UIElement x65bb1537d51f4cd7)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Control, Rect> dictionary = x28e56c04ac38c6df(x65bb1537d51f4cd7);
		Point val = xd5b5302acb9681fb(x65bb1537d51f4cd7);
		Control[] x14fea753f9d = new Control[dictionary.Count];
		int num = (int)val.Y + 1;
		while (true)
		{
			double num2 = num;
			Size renderSize = x65bb1537d51f4cd7.RenderSize;
			if (!(num2 < renderSize.Height))
			{
				break;
			}
			if (x99ba34f27103ddba(dictionary, x14fea753f9d, x984399ee4edeb5af: true, val.X, num))
			{
				return true;
			}
			num++;
		}
		if ((int)val.Y != -1)
		{
			for (int i = 0; i < (int)val.Y; i++)
			{
				if (x99ba34f27103ddba(dictionary, x14fea753f9d, x984399ee4edeb5af: true, val.X, i))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool xe9353be3ab374c01(UIElement x65bb1537d51f4cd7)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Control, Rect> dictionary = x28e56c04ac38c6df(x65bb1537d51f4cd7);
		Point val = xd5b5302acb9681fb(x65bb1537d51f4cd7);
		Control[] x14fea753f9d = new Control[dictionary.Count];
		for (int num = (int)val.Y - 1; num > 0; num--)
		{
			if (x99ba34f27103ddba(dictionary, x14fea753f9d, x984399ee4edeb5af: false, val.X, num))
			{
				return true;
			}
		}
		if ((int)val.Y != -1)
		{
			Size renderSize = x65bb1537d51f4cd7.RenderSize;
			for (int num2 = (int)renderSize.Height; num2 > (int)val.Y; num2--)
			{
				if (x99ba34f27103ddba(dictionary, x14fea753f9d, x984399ee4edeb5af: false, val.X, num2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool x99ba34f27103ddba(Dictionary<Control, Rect> xe477cc01ecfef1fb, Control[] x14fea753f9d22710, bool x984399ee4edeb5af, double x08db3aeabb253cb1, int x1e218ceaee1bb583)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (Control key in xe477cc01ecfef1fb.Keys)
		{
			Rect val = xe477cc01ecfef1fb[key];
			if ((int)(val.Y + val.Height / 2.0) == x1e218ceaee1bb583)
			{
				x14fea753f9d22710[num++] = key;
			}
		}
		if (num != 0)
		{
			Control val2 = null;
			double num2 = double.MaxValue;
			for (int i = 0; i < num; i++)
			{
				Rect val3 = xe477cc01ecfef1fb[x14fea753f9d22710[i]];
				double x = val3.X;
				Rect val4 = xe477cc01ecfef1fb[x14fea753f9d22710[i]];
				double num3 = x + val4.Width / 2.0;
				double num4 = Math.Abs(x08db3aeabb253cb1 - num3);
				if (num4 < num2)
				{
					val2 = x14fea753f9d22710[i];
					num2 = num4;
				}
			}
			val2.Focus();
			return true;
		}
		return false;
	}

	private static bool xccc58a1c67a8d40a(Dictionary<Control, Rect> xe477cc01ecfef1fb, Control[] x14fea753f9d22710, int x08db3aeabb253cb1, double x1e218ceaee1bb583)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (Control key in xe477cc01ecfef1fb.Keys)
		{
			Rect val = xe477cc01ecfef1fb[key];
			if ((int)(val.X + val.Width / 2.0) == x08db3aeabb253cb1 && (x1e218ceaee1bb583 == -1.0 || (x1e218ceaee1bb583 >= val.Y && x1e218ceaee1bb583 <= val.Bottom)))
			{
				x14fea753f9d22710[num++] = key;
			}
		}
		if (num != 0)
		{
			Control val2 = null;
			double num2 = double.MaxValue;
			for (int i = 0; i < num; i++)
			{
				Rect val3 = xe477cc01ecfef1fb[x14fea753f9d22710[i]];
				double y = val3.Y;
				Rect val4 = xe477cc01ecfef1fb[x14fea753f9d22710[i]];
				double num3 = y + val4.Height / 2.0;
				double num4 = Math.Abs(x1e218ceaee1bb583 - num3);
				if (num4 < num2)
				{
					val2 = x14fea753f9d22710[i];
					num2 = num4;
				}
			}
			val2.Focus();
			return true;
		}
		return false;
	}

	private static Point xd5b5302acb9681fb(UIElement x65bb1537d51f4cd7)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		object focusedElement = FocusManager.GetFocusedElement();
		Control val = (Control)((focusedElement is Control) ? focusedElement : null);
		if ((object)val != x65bb1537d51f4cd7 && x26d83c27fcffefc5(val, x65bb1537d51f4cd7))
		{
			GeneralTransform val2 = ((UIElement)val).TransformToVisual(x65bb1537d51f4cd7);
			Size renderSize = ((UIElement)val).RenderSize;
			double num = renderSize.Width / 2.0;
			Size renderSize2 = ((UIElement)val).RenderSize;
			Point val3 = val2.Transform(new Point(num, renderSize2.Height / 2.0));
			Size renderSize3 = x65bb1537d51f4cd7.RenderSize;
			double width = renderSize3.Width;
			Size renderSize4 = x65bb1537d51f4cd7.RenderSize;
			Rect val4 = new Rect(0.0, 0.0, width, renderSize4.Height);
			if (val4.Contains(val3))
			{
				return val3;
			}
		}
		return new Point(-1.0, -1.0);
	}

	private static bool x26d83c27fcffefc5(Control x43bec302f92080b9, UIElement x65bb1537d51f4cd7)
	{
		UIElement val = (UIElement)(object)x43bec302f92080b9;
		while (val != null)
		{
			if (val == x65bb1537d51f4cd7)
			{
				return true;
			}
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return false;
	}

	private static Dictionary<Control, Rect> x28e56c04ac38c6df(UIElement x65bb1537d51f4cd7)
	{
		Dictionary<Control, Rect> dictionary = new Dictionary<Control, Rect>();
		x061467b09f02ccba(x65bb1537d51f4cd7, x65bb1537d51f4cd7, dictionary);
		Control val = (Control)(object)((x65bb1537d51f4cd7 is Control) ? x65bb1537d51f4cd7 : null);
		if (val != null && dictionary.ContainsKey(val))
		{
			dictionary.Remove(val);
		}
		return dictionary;
	}

	private static void x061467b09f02ccba(UIElement x6a08e821fd77a3e4, UIElement x65bb1537d51f4cd7, Dictionary<Control, Rect> xe477cc01ecfef1fb)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Control val = (Control)(object)((x65bb1537d51f4cd7 is Control) ? x65bb1537d51f4cd7 : null);
		if (val != null && val.IsTabStop && val.IsEnabled)
		{
			Size renderSize = ((UIElement)val).RenderSize;
			if (renderSize.Width != 0.0)
			{
				Size renderSize2 = ((UIElement)val).RenderSize;
				if (renderSize2.Height != 0.0)
				{
					Point val2 = ((UIElement)val).TransformToVisual(x6a08e821fd77a3e4).Transform(new Point(0.0, 0.0));
					xe477cc01ecfef1fb[val] = new Rect(val2, ((UIElement)val).RenderSize);
				}
			}
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount((DependencyObject)(object)x65bb1537d51f4cd7); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)x65bb1537d51f4cd7, i);
			UIElement val3 = (UIElement)(object)((child is UIElement) ? child : null);
			if (val3 == null)
			{
				continue;
			}
			Size renderSize3 = val3.RenderSize;
			if (renderSize3.Width != 0.0)
			{
				Size renderSize4 = val3.RenderSize;
				if (renderSize4.Height != 0.0)
				{
					x061467b09f02ccba(x6a08e821fd77a3e4, val3, xe477cc01ecfef1fb);
				}
			}
		}
	}
}
