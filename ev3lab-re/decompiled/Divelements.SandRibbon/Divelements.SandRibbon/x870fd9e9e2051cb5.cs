using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

internal class x870fd9e9e2051cb5
{
	private static x870fd9e9e2051cb5 x6ed4ed9ed59eb694;

	private x3026cf77c8dbd10f xea0c61d00e6a0cc3;

	private Stack<RibbonPopup> xc50fd9babd78a03d;

	private Control x4cc4ffa77ab477d3;

	private Control x5121bf05d1012fa8;

	private DateTime x162d00fcf3699296;

	private RibbonPopup x024a919ac23e9eb0;

	private DispatcherTimer x020f215c2170c83c;

	private bool x2d1e109d4c44ec04;

	public static x870fd9e9e2051cb5 x9834ddb0e0bd5996
	{
		get
		{
			if (x6ed4ed9ed59eb694 == null)
			{
				x6ed4ed9ed59eb694 = new x870fd9e9e2051cb5();
			}
			return x6ed4ed9ed59eb694;
		}
	}

	public bool x8c84b6fad60c11f5
	{
		get
		{
			if (x2d1e109d4c44ec04)
			{
				return false;
			}
			return xc7c6b550da505541 != null;
		}
	}

	private Control x80f007d218a752df
	{
		get
		{
			return x5121bf05d1012fa8;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			if (value != x5121bf05d1012fa8)
			{
				if (x5121bf05d1012fa8 != null)
				{
					((UIElement)x5121bf05d1012fa8).LostFocus -= x0bf6c61e4e22002c;
				}
				x5121bf05d1012fa8 = value;
				if (x5121bf05d1012fa8 != null)
				{
					((UIElement)x5121bf05d1012fa8).LostFocus += x0bf6c61e4e22002c;
				}
			}
		}
	}

	private RibbonPopup xc7c6b550da505541
	{
		get
		{
			if (xc50fd9babd78a03d.Count == 0)
			{
				return null;
			}
			return xc50fd9babd78a03d.Peek();
		}
	}

	private x870fd9e9e2051cb5()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		xc50fd9babd78a03d = new Stack<RibbonPopup>();
		x020f215c2170c83c = new DispatcherTimer();
		x020f215c2170c83c.Interval = TimeSpan.FromMilliseconds(500.0);
		x020f215c2170c83c.Tick += xdf57b1f482c8f6dd;
	}

	private void xee9ba176f736741c(RibbonPopup xa38d3d7af234c0d4)
	{
		RibbonPopup[] array = new RibbonPopup[xc50fd9babd78a03d.Count];
		xc50fd9babd78a03d.CopyTo(array, 0);
		bool flag = false;
		MenuItem menuItem = null;
		foreach (RibbonPopup ribbonPopup in array)
		{
			flag = flag || ribbonPopup == xa38d3d7af234c0d4;
			if (ribbonPopup != xa38d3d7af234c0d4)
			{
				if (!flag)
				{
					ribbonPopup.x3fee0986be46023d = null;
				}
				else if (menuItem != null)
				{
					ribbonPopup.x3fee0986be46023d = (Control)(object)menuItem;
				}
			}
			menuItem = ribbonPopup.x7f6185ee21056a36 as MenuItem;
		}
	}

	private void xdf57b1f482c8f6dd(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x020f215c2170c83c.Stop();
		while (xc7c6b550da505541 != null && xc7c6b550da505541 != x024a919ac23e9eb0)
		{
			x750e7b9237652fc1();
		}
		x024a919ac23e9eb0 = null;
	}

	public bool xe7f1ba969defd20b(RibbonPopup xd70b090e3181abff, bool xc301afa072787492, LaunchPopupFocusAction x3d090843adb86146)
	{
		RibbonPopup ribbonPopup2 = null;
		ribbonPopup2 = null;
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		x3026cf77c8dbd10f.x0b41aec5f81e0501();
		int num = default;
		if ((uint)(num - (xc301afa072787492 ? 1 : 0)) > uint.MaxValue)
		{
			goto IL_0071;
		}
		goto IL_01d2;
		IL_0071:
		Control val = default;
		if (val != null)
		{
			val.Focus();
		}
		num--;
		goto IL_0083;
		IL_01b2:
		return false;
		IL_0034:
		((Control)xd70b090e3181abff).IsTabStop = false;
		if (x3d090843adb86146 == LaunchPopupFocusAction.FocusFirstItem)
		{
			Control val2 = x3026cf77c8dbd10f.xe168d5971a933ae9((UIElement)(object)xd70b090e3181abff, xf2aa6a83af71384e: false);
			if (val2 != null)
			{
				val2.Focus();
			}
			else
			{
				xd70b090e3181abff.x30e5319feda27222();
			}
		}
		else
		{
			xd70b090e3181abff.x30e5319feda27222();
			if ((uint)((xc301afa072787492 ? 1 : 0) + num) < 0u)
			{
				if ((uint)((xc301afa072787492 ? 1 : 0) - num) > uint.MaxValue)
				{
					goto IL_01b2;
				}
				goto IL_01d2;
			}
		}
		return true;
		IL_0083:
		List<RibbonPopup> list = default;
		if (num >= 0)
		{
			if (xe7f1ba969defd20b(list[num], xc301afa072787492: false, LaunchPopupFocusAction.FocusPopup))
			{
				FrameworkElement x7f6185ee21056a = list[num].x7f6185ee21056a36;
				val = (Control)(object)((x7f6185ee21056a is Control) ? x7f6185ee21056a : null);
				if (255 == 0)
				{
					goto IL_01d2;
				}
			}
			else if (0 == 0)
			{
				goto IL_01b2;
			}
			goto IL_0071;
		}
		goto IL_008b;
		IL_0278:
		RibbonPopup ribbonPopup;
		while (ribbonPopup != null)
		{
			list.Add(ribbonPopup);
			ribbonPopup = ribbonPopup.x65c1261f23c205b0();
		}
		num = list.Count - 1;
		goto IL_0083;
		IL_00a1:
		xc50fd9babd78a03d.Push(xd70b090e3181abff);
		xd70b090e3181abff.x0c052183fef7d337 = xc301afa072787492;
		x020f215c2170c83c.Stop();
		if (xc50fd9babd78a03d.Count == 1)
		{
			object focusedElement = FocusManager.GetFocusedElement();
			x4cc4ffa77ab477d3 = (Control)((focusedElement is Control) ? focusedElement : null);
			xea0c61d00e6a0cc3 = x3026cf77c8dbd10f.x84f23099a9f15d6e();
			((UIElement)xea0c61d00e6a0cc3).MouseLeftButtonDown += x17ccc07febe3f7f8;
			x162d00fcf3699296 = DateTime.Now;
			object focusedElement2 = FocusManager.GetFocusedElement();
			x80f007d218a752df = (Control)((focusedElement2 is Control) ? focusedElement2 : null);
		}
		xd70b090e3181abff.x3fee0986be46023d = null;
		((UIElement)xd70b090e3181abff).MouseMove += x894821aaf2f93144;
		((UIElement)xd70b090e3181abff).GotFocus += x70aa2575e8d89856;
		((UIElement)xd70b090e3181abff).LostFocus += xc6e6c2f73696b85f;
		((UIElement)xd70b090e3181abff).KeyDown += xd3b01e7aa144f6d6;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)xea0c61d00e6a0cc3).Children).Add((UIElement)(object)xd70b090e3181abff);
		((UIElement)xea0c61d00e6a0cc3).UpdateLayout();
		xd70b090e3181abff.IsOpen = true;
		goto IL_0034;
		IL_01d2:
		if (xc7c6b550da505541 == xd70b090e3181abff)
		{
			goto IL_0034;
		}
		BeforeOpenEventArgs e = default;
		if ((uint)((xc301afa072787492 ? 1 : 0) + num) <= uint.MaxValue)
		{
			e = new BeforeOpenEventArgs(xd70b090e3181abff, (UIElement)(object)xd70b090e3181abff.x7f6185ee21056a36);
		}
		xd70b090e3181abff.OnBeforeOpen(e);
		if (e.Cancel || !xd70b090e3181abff.CanShow())
		{
			return false;
		}
		ribbonPopup2 = xd70b090e3181abff.x65c1261f23c205b0();
		if (ribbonPopup2 == null)
		{
			xa3d67626f8dfea9e(x225aac3187b6dc21: false);
			goto IL_00a1;
		}
		while (xc7c6b550da505541 != null && xc7c6b550da505541 != ribbonPopup2)
		{
			x750e7b9237652fc1();
		}
		while (xc7c6b550da505541 != ribbonPopup2)
		{
			list = new List<RibbonPopup>();
			ribbonPopup = ribbonPopup2;
			if ((uint)num > uint.MaxValue)
			{
				continue;
			}
			goto IL_0278;
		}
		goto IL_008b;
		IL_008b:
		if (xc7c6b550da505541 != ribbonPopup2)
		{
			throw new InvalidOperationException();
		}
		goto IL_00a1;
	}

	private void xd3b01e7aa144f6d6(object xe0292b9ed559da7d, KeyEventArgs xfbf34718e704c6bc)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		RibbonPopup x65bb1537d51f4cd = (RibbonPopup)xe0292b9ed559da7d;
		if ((int)xfbf34718e704c6bc.Key == 8)
		{
			xfbf34718e704c6bc.Handled = true;
			x750e7b9237652fc1();
		}
		else if ((int)xfbf34718e704c6bc.Key == 3)
		{
			xfbf34718e704c6bc.Handled = true;
			xa3d67626f8dfea9e(x225aac3187b6dc21: true);
		}
		else if ((int)xfbf34718e704c6bc.Key == 17)
		{
			xfbf34718e704c6bc.Handled = x0df1d1473db3ebae.x5733d59eab84bc62((UIElement)(object)x65bb1537d51f4cd);
		}
		else if ((int)xfbf34718e704c6bc.Key == 15)
		{
			xfbf34718e704c6bc.Handled = x0df1d1473db3ebae.xe9353be3ab374c01((UIElement)(object)x65bb1537d51f4cd);
		}
		else if ((int)xfbf34718e704c6bc.Key == 16)
		{
			xfbf34718e704c6bc.Handled = x0df1d1473db3ebae.xc12b9374d2082ce5((UIElement)(object)x65bb1537d51f4cd);
		}
		else if ((int)xfbf34718e704c6bc.Key == 14)
		{
			xfbf34718e704c6bc.Handled = x0df1d1473db3ebae.xbd044d055be01202((UIElement)(object)x65bb1537d51f4cd);
		}
	}

	private void x894821aaf2f93144(object xe0292b9ed559da7d, MouseEventArgs xfbf34718e704c6bc)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		RibbonPopup[] array = new RibbonPopup[xc50fd9babd78a03d.Count];
		xc50fd9babd78a03d.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			Size renderSize = ((UIElement)array[i]).RenderSize;
			double width = renderSize.Width;
			Size renderSize2 = ((UIElement)array[i]).RenderSize;
			Rect val = new Rect(0.0, 0.0, width, renderSize2.Height);
			if (val.Contains(xfbf34718e704c6bc.GetPosition((UIElement)(object)array[i])))
			{
				xa4d9fad068d57aad(array[i]);
				xee9ba176f736741c(array[i]);
				break;
			}
		}
	}

	public void x750e7b9237652fc1()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		if (xc7c6b550da505541 == null)
		{
			return;
		}
		Control val = default;
		do
		{
			RibbonPopup ribbonPopup = xc50fd9babd78a03d.Pop();
			ribbonPopup.x3fee0986be46023d = null;
			((UIElement)ribbonPopup).MouseMove -= x894821aaf2f93144;
			((UIElement)ribbonPopup).GotFocus -= x70aa2575e8d89856;
			((UIElement)ribbonPopup).LostFocus -= xc6e6c2f73696b85f;
			((UIElement)ribbonPopup).KeyDown -= xd3b01e7aa144f6d6;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)xea0c61d00e6a0cc3).Children).Remove((UIElement)(object)ribbonPopup);
			ribbonPopup.IsOpen = false;
			x020f215c2170c83c.Stop();
			if (x024a919ac23e9eb0 == ribbonPopup)
			{
				x024a919ac23e9eb0 = null;
			}
			if (xc7c6b550da505541 != null)
			{
				if (x2d1e109d4c44ec04)
				{
					break;
				}
				if (-1 != 0)
				{
					val = null;
					if (ribbonPopup.x0c052183fef7d337)
					{
						FrameworkElement x7f6185ee21056a = ribbonPopup.x7f6185ee21056a36;
						val = (Control)(object)((x7f6185ee21056a is Control) ? x7f6185ee21056a : null);
					}
					else
					{
						val = xc7c6b550da505541.x3fee0986be46023d;
					}
				}
				if (val != null)
				{
					val.Focus();
				}
				break;
			}
			x80f007d218a752df = null;
			if (x4cc4ffa77ab477d3 != null && !x2d1e109d4c44ec04)
			{
				x4cc4ffa77ab477d3.Focus();
				x4cc4ffa77ab477d3 = null;
			}
			((UIElement)xea0c61d00e6a0cc3).MouseLeftButtonDown -= x17ccc07febe3f7f8;
			x3026cf77c8dbd10f.x3e1727a106f358eb(xea0c61d00e6a0cc3, x225aac3187b6dc21: false);
			xea0c61d00e6a0cc3 = null;
		}
		while (3 == 0);
	}

	private void xc6e6c2f73696b85f(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (!x3026cf77c8dbd10f.xec431804a61c0c05((UIElement)(object)xea0c61d00e6a0cc3) && !x2d1e109d4c44ec04)
		{
			xa3d67626f8dfea9e(x225aac3187b6dc21: true);
		}
	}

	private void x70aa2575e8d89856(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (!x3026cf77c8dbd10f.xec431804a61c0c05((UIElement)(object)xea0c61d00e6a0cc3))
		{
			xa3d67626f8dfea9e(x225aac3187b6dc21: true);
		}
	}

	private void x17ccc07febe3f7f8(object xe0292b9ed559da7d, MouseButtonEventArgs xfbf34718e704c6bc)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		RibbonPopup[] array = new RibbonPopup[xc50fd9babd78a03d.Count];
		xc50fd9babd78a03d.CopyTo(array, 0);
		RibbonPopup ribbonPopup = array[^1];
		xa3d67626f8dfea9e(x225aac3187b6dc21: true);
		if (ribbonPopup.x7f6185ee21056a36 == null || !(((UIElement)ribbonPopup.x7f6185ee21056a36).RenderSize != new Size(0.0, 0.0)))
		{
			return;
		}
		if (DateTime.Now < x162d00fcf3699296.AddMilliseconds(500.0))
		{
			Size renderSize = ((UIElement)ribbonPopup.x7f6185ee21056a36).RenderSize;
			double width = renderSize.Width;
			Size renderSize2 = ((UIElement)ribbonPopup.x7f6185ee21056a36).RenderSize;
			Rect val = new Rect(0.0, 0.0, width, renderSize2.Height);
			if (val.Contains(((MouseEventArgs)xfbf34718e704c6bc).GetPosition((UIElement)(object)ribbonPopup.x7f6185ee21056a36)) && ribbonPopup.x7f6185ee21056a36 is xf2fcf01188d973ff xf2fcf01188d973ff2)
			{
				xf2fcf01188d973ff2.xbed1e1d3216e647c();
			}
		}
		else
		{
			Size renderSize3 = ((UIElement)ribbonPopup.x7f6185ee21056a36).RenderSize;
			double width2 = renderSize3.Width;
			Size renderSize4 = ((UIElement)ribbonPopup.x7f6185ee21056a36).RenderSize;
			Rect val2 = new Rect(0.0, 0.0, width2, renderSize4.Height);
			if (val2.Contains(((MouseEventArgs)xfbf34718e704c6bc).GetPosition((UIElement)(object)ribbonPopup.x7f6185ee21056a36)) && ribbonPopup.x7f6185ee21056a36 is x5eb88e3b74b5e19d x5eb88e3b74b5e19d2)
			{
				x5eb88e3b74b5e19d2.x5717f71aef8b8e62((MouseEventArgs)(object)xfbf34718e704c6bc);
			}
		}
	}

	private void xa4d9fad068d57aad(RibbonPopup xd70b090e3181abff)
	{
		if (x024a919ac23e9eb0 != xd70b090e3181abff)
		{
			x020f215c2170c83c.Stop();
		}
		RibbonPopup[] array = new RibbonPopup[xc50fd9babd78a03d.Count];
		xc50fd9babd78a03d.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].x65c1261f23c205b0() == xd70b090e3181abff)
			{
				if (array[i].x7f6185ee21056a36 is IRibbonPopupHost { IsMouseOver: not false })
				{
					xd70b090e3181abff = array[i];
				}
				break;
			}
		}
		x024a919ac23e9eb0 = xd70b090e3181abff;
		x020f215c2170c83c.Start();
	}

	public void xa3d67626f8dfea9e(bool x225aac3187b6dc21)
	{
		xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xc41542615cddb5dc();
		if (xc7c6b550da505541 == null)
		{
			return;
		}
		if (x225aac3187b6dc21)
		{
			x2d1e109d4c44ec04 = true;
			x80f007d218a752df = null;
			x3026cf77c8dbd10f.x3e1727a106f358eb(xea0c61d00e6a0cc3, x225aac3187b6dc21: true);
			if (x4cc4ffa77ab477d3 != null)
			{
				x4cc4ffa77ab477d3.Focus();
				x4cc4ffa77ab477d3 = null;
			}
		}
		else
		{
			while (xc50fd9babd78a03d.Count != 0)
			{
				x750e7b9237652fc1();
			}
			x2d1e109d4c44ec04 = false;
		}
	}

	private void x0bf6c61e4e22002c(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (!x3026cf77c8dbd10f.xec431804a61c0c05((UIElement)(object)xea0c61d00e6a0cc3))
		{
			xa3d67626f8dfea9e(x225aac3187b6dc21: true);
			return;
		}
		if (FocusManager.GetFocusedElement() == xfbf34718e704c6bc.OriginalSource)
		{
			xa3d67626f8dfea9e(x225aac3187b6dc21: true);
			return;
		}
		object focusedElement = FocusManager.GetFocusedElement();
		x80f007d218a752df = (Control)((focusedElement is Control) ? focusedElement : null);
	}
}
