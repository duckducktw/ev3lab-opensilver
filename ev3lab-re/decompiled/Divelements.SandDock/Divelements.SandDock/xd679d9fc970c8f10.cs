using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandDock.Primitives;
using Divelements.SandDock.Properties;

namespace Divelements.SandDock;

internal static class xd679d9fc970c8f10
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4
	{
		public UIElement element;

		public bool _003CIsFocusWithin_003Eb__0(UIElement tp)
		{
			return x25cc9ab6a788acad(x5dc134fa91700d18(tp), element);
		}
	}

	private class x353503b3f4e6c578 : ComboBoxAutomationPeer
	{
		public x353503b3f4e6c578()
			: base(new ComboBox())
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
		}

		public ComboBox x5fdf5e49527afe4a(IRawElementProviderSimple x9c79b5ad7b769b12)
		{
			x353503b3f4e6c578 x353503b3f4e6c579 = new x353503b3f4e6c578();
			AutomationPeer val = PeerFromProvider(x9c79b5ad7b769b12);
			ComboBoxAutomationPeer val2 = (ComboBoxAutomationPeer)(object)((val is ComboBoxAutomationPeer) ? val : null);
			UIElement owner = ((FrameworkElementAutomationPeer)val2).Owner;
			return (ComboBox)(object)((owner is ComboBox) ? owner : null);
		}
	}

	private static int x784c7f7943f9cb1e;

	[CompilerGenerated]
	private static Func<UIElement, bool> xcb5110745db8648f;

	[CompilerGenerated]
	private static Func<ToolWindow, DateTime> x66406001675ff321;

	public static bool xec431804a61c0c05(UIElement x65bb1537d51f4cd7)
	{
		// Rewritten clean (decompiled goto spaghetti); also null-safe: OpenSilver's
		// FrameworkElementAutomationPeer.CreatePeerForElement can return null.
		try
		{
			UIElement element = FocusManager.GetFocusedElement() as UIElement;
			while (element != null)
			{
				if (element == x65bb1537d51f4cd7)
				{
					return true;
				}
				if (element is ComboBoxItem)
				{
					AutomationPeer peer = FrameworkElementAutomationPeer.CreatePeerForElement(element);
					ISelectionItemProvider selectionItemProvider = peer as ISelectionItemProvider;
					if (selectionItemProvider != null)
					{
						IRawElementProviderSimple selectionContainer = selectionItemProvider.SelectionContainer;
						if (selectionContainer != null)
						{
							ComboBox comboBox = new x353503b3f4e6c578().x5fdf5e49527afe4a(selectionContainer);
							if (comboBox != null)
							{
								element = comboBox;
							}
						}
					}
				}
				if (element.GetType().Name == "ListTimePickerPopup")
				{
					Type type = element.GetType().Assembly.GetType("System.Windows.Controls.TimePicker");
					if (type != null)
					{
						IList<UIElement> source = xf6a3d5891e6f46e6(type, x65bb1537d51f4cd7);
						_003C_003Ec__DisplayClass4 displayClass = new _003C_003Ec__DisplayClass4();
						displayClass.element = x65bb1537d51f4cd7;
						UIElement val = source.FirstOrDefault(displayClass._003CIsFocusWithin_003Eb__0);
						if (val != null)
						{
							element = val;
						}
					}
				}
				if (element.GetType().Name == "Calendar" && xc474b46ccaf1a92f(element, typeof(Popup)))
				{
					Type type2 = element.GetType().Assembly.GetType("System.Windows.Controls.DatePicker");
					if (type2 != null)
					{
						IList<UIElement> source2 = xf6a3d5891e6f46e6(type2, x65bb1537d51f4cd7);
						UIElement val2 = source2.FirstOrDefault(x8d870dba89f2ff39);
						if (val2 != null)
						{
							element = val2;
						}
					}
				}
				element = VisualTreeHelper.GetParent(element) as UIElement;
			}
		}
		catch
		{
			return false;
		}
		return false;
	}

	private static bool x8d870dba89f2ff39(UIElement x800a2ad83daa6425)
	{
		PropertyInfo property = ((object)x800a2ad83daa6425).GetType().GetProperty("IsDropDownOpen");
		if ((object)property != null)
		{
			return (bool)property.GetValue(x800a2ad83daa6425, null);
		}
		return false;
	}

	private static bool xc474b46ccaf1a92f(UIElement xde860fba55c41d76, Type xb9962183f21940a7)
	{
		UIElement val = xde860fba55c41d76;
		while (val != null)
		{
			FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			if ((object)((object)val).GetType() == xb9962183f21940a7 || (val2.Parent != null && (object)((object)val2.Parent).GetType() == xb9962183f21940a7))
			{
				return true;
			}
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return false;
	}

	private static UIElement x5dc134fa91700d18(UIElement x93c88236fdaa6f44)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		PropertyInfo property = ((object)x93c88236fdaa6f44).GetType().GetProperty("PopupChild", BindingFlags.Instance | BindingFlags.Public);
		if ((object)property != null)
		{
			return (UIElement)property.GetValue(x93c88236fdaa6f44, null);
		}
		return null;
	}

	private static bool x25cc9ab6a788acad(UIElement xb6a159a84cb992d6, UIElement xde860fba55c41d76)
	{
		UIElement val = xde860fba55c41d76;
		while (val != null)
		{
			if (val == xb6a159a84cb992d6)
			{
				return true;
			}
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return false;
	}

	private static IList<UIElement> xf6a3d5891e6f46e6(Type x43163d22e8cd5a71, DependencyObject x3f8dca45bd967826)
	{
		List<UIElement> list = new List<UIElement>();
		xf6a3d5891e6f46e6(x3f8dca45bd967826, x43163d22e8cd5a71, list);
		return list;
	}

	private static void xf6a3d5891e6f46e6(DependencyObject xb6a159a84cb992d6, Type x43163d22e8cd5a71, List<UIElement> x72a03a41ff923a0b)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		int childrenCount = VisualTreeHelper.GetChildrenCount(xb6a159a84cb992d6);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(xb6a159a84cb992d6, i);
			if (x43163d22e8cd5a71.IsAssignableFrom(((object)child).GetType()))
			{
				x72a03a41ff923a0b.Add((UIElement)child);
			}
			else if (child != null)
			{
				xf6a3d5891e6f46e6(child, x43163d22e8cd5a71, x72a03a41ff923a0b);
			}
		}
	}

	public static Control xe168d5971a933ae9(UIElement xbd6c57990a2e9312)
	{
		Control val = (Control)(object)((xbd6c57990a2e9312 is Control) ? xbd6c57990a2e9312 : null);
		if (val != null && val.IsTabStop)
		{
			return val;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount((DependencyObject)(object)xbd6c57990a2e9312); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)xbd6c57990a2e9312, i);
			UIElement val2 = (UIElement)(object)((child is UIElement) ? child : null);
			if (val2 != null)
			{
				Control val3 = xe168d5971a933ae9(val2);
				if (val3 != null)
				{
					return val3;
				}
			}
		}
		return null;
	}

	public static DockedSplitContainer x559d974f790f4e87(WindowGroup x2df2648551d39285)
	{
		for (SplitContainer splitContainer = ((FrameworkElement)x2df2648551d39285).Parent as SplitContainer; splitContainer != null; splitContainer = ((FrameworkElement)splitContainer).Parent as SplitContainer)
		{
			if (((FrameworkElement)splitContainer).Parent is DockSite)
			{
				return splitContainer as DockedSplitContainer;
			}
		}
		return null;
	}

	public static UIElement x3081a866ac071295(UIElement xbd6c57990a2e9312, Type x43163d22e8cd5a71)
	{
		UIElement val = xbd6c57990a2e9312;
		while (val != null)
		{
			if ((object)((object)val).GetType() == x43163d22e8cd5a71)
			{
				return val;
			}
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return null;
	}

	public static void x1bfedb81111c56cf()
	{
		x784c7f7943f9cb1e++;
	}

	public static void x6a0b5cc1ee52d476()
	{
		x784c7f7943f9cb1e--;
		x784c7f7943f9cb1e = Math.Max(x784c7f7943f9cb1e, 0);
	}

	public static void x68e583994d0940db()
	{
		if (x784c7f7943f9cb1e > 0)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionLayoutLocked);
		}
	}

	public static ToolWindow[] x19fa3ae70a75ea3c(SplitContainer xd3311d815ca25f02)
	{
		List<ToolWindow> list = new List<ToolWindow>();
		WindowGroup[] array = x386f01b6cc4bfd98(xd3311d815ca25f02);
		foreach (WindowGroup windowGroup in array)
		{
			foreach (ToolWindow window in windowGroup.Windows)
			{
				list.Add(window);
			}
		}
		return list.ToArray();
	}

	public static WindowGroup[] x386f01b6cc4bfd98(SplitContainer xd3311d815ca25f02)
	{
		List<WindowGroup> list = new List<WindowGroup>();
		x017446c3e62ce222(list, xd3311d815ca25f02);
		return list.ToArray();
	}

	private static void x017446c3e62ce222(List<WindowGroup> x96647f873b270031, SplitContainer x466ac91a54e86c31)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		foreach (FrameworkElement item2 in (PresentationFrameworkCollection<object>)(object)((ItemsControl)x466ac91a54e86c31).Items)
		{
			FrameworkElement val = item2;
			if (val is SplitContainer x466ac91a54e86c32)
			{
				x017446c3e62ce222(x96647f873b270031, x466ac91a54e86c32);
			}
			if (val is WindowGroup item)
			{
				x96647f873b270031.Add(item);
			}
		}
	}

	public static x5678bb8d80c0f12e x4689c8634e31fc55(DockSite x7f72cb59f44fe44c, WindowMetaData xfffbdea061bfa120)
	{
		SplitContainer[] array = x7f72cb59f44fe44c.xd3d24eb44e5e585f(xfffbdea061bfa120.LastFixedDockSide);
		if (array.Length == 0)
		{
			return x20b8eaf6666d3942(x7f72cb59f44fe44c, xfffbdea061bfa120.LastFixedDockSide, xfffbdea061bfa120.x89d9f6f099893f30, xfffbdea061bfa120.DockedContentSize);
		}
		if (array.Length >= xfffbdea061bfa120.xe62a3d24e0fde928.xd25c313925dc7d4e)
		{
			return x4689c8634e31fc55(array[xfffbdea061bfa120.xe62a3d24e0fde928.x71a5d248534c8557], xfffbdea061bfa120.xe62a3d24e0fde928.x61743036ad30763d);
		}
		if (xfffbdea061bfa120.xe62a3d24e0fde928.xd25c313925dc7d4e >= 2)
		{
			if (xfffbdea061bfa120.xe62a3d24e0fde928.x71a5d248534c8557 == 0)
			{
				SplitContainer splitContainer = x7f72cb59f44fe44c.CreateDockedSplitContainer(xfffbdea061bfa120.LastFixedDockSide, DockSiteEdge.Outside, xfffbdea061bfa120.DockedContentSize);
				return new x5678bb8d80c0f12e(splitContainer, 0);
			}
			if (xfffbdea061bfa120.xe62a3d24e0fde928.x71a5d248534c8557 == xfffbdea061bfa120.xe62a3d24e0fde928.xd25c313925dc7d4e - 1)
			{
				SplitContainer splitContainer2 = x7f72cb59f44fe44c.CreateDockedSplitContainer(xfffbdea061bfa120.LastFixedDockSide, DockSiteEdge.Inside, xfffbdea061bfa120.DockedContentSize);
				return new x5678bb8d80c0f12e(splitContainer2, 0);
			}
		}
		return x4689c8634e31fc55(array[0], xfffbdea061bfa120.xe62a3d24e0fde928.x61743036ad30763d);
	}

	private static x5678bb8d80c0f12e x20b8eaf6666d3942(DockSite x7f72cb59f44fe44c, DockSide xf33779c598cac695, xdeadcc9941b6354e[] x25abbc70af3c5c8a, double xd987e7deb2afdfde)
	{
		if (x25abbc70af3c5c8a != null)
		{
			for (int i = 0; i < Math.Min(x25abbc70af3c5c8a.Length, x7f72cb59f44fe44c.xe8d20bb87729706c.Count); i++)
			{
				if (x7f72cb59f44fe44c.xe8d20bb87729706c[i].Dock != x25abbc70af3c5c8a[i].xec73a4c1711af3d9 && x25abbc70af3c5c8a[i].xec73a4c1711af3d9 == xf33779c598cac695)
				{
					SplitContainer splitContainer = x7f72cb59f44fe44c.CreateDockedSplitContainer(xf33779c598cac695, i, xd987e7deb2afdfde);
					return new x5678bb8d80c0f12e(splitContainer, 0);
				}
			}
		}
		SplitContainer splitContainer2 = x7f72cb59f44fe44c.CreateDockedSplitContainer(xf33779c598cac695, DockSiteEdge.Inside, xd987e7deb2afdfde);
		return new x5678bb8d80c0f12e(splitContainer2, 0);
	}

	internal static x5678bb8d80c0f12e x4689c8634e31fc55(SplitContainer x32a48f2091f0f2d3, int[] x27bf3f6bb3609d15)
	{
		SplitContainer splitContainer = x32a48f2091f0f2d3;
		foreach (int num in x27bf3f6bb3609d15)
		{
			if (num >= ((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Count)
			{
				return new x5678bb8d80c0f12e(splitContainer, ((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Count);
			}
			if (!(((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items)[num] is SplitContainer splitContainer2))
			{
				return new x5678bb8d80c0f12e(splitContainer, num);
			}
			splitContainer = splitContainer2;
		}
		return new x5678bb8d80c0f12e(x32a48f2091f0f2d3, 0);
	}

	public static WindowGroup x759774c9bc2901ef(DockSite x7f72cb59f44fe44c, DockSituation xd39eba9a9a1b028e, x129cb2a2bdfd0ab2 xfffbdea061bfa120)
	{
		switch (xd39eba9a9a1b028e)
		{
		default:
			throw new InvalidOperationException();
		case DockSituation.Docked:
			foreach (DockedSplitContainer item in x7f72cb59f44fe44c.xe8d20bb87729706c)
			{
				WindowGroup[] array4 = x386f01b6cc4bfd98(item);
				foreach (WindowGroup windowGroup3 in array4)
				{
					if (windowGroup3.x0217cda8370c1f17 == xfffbdea061bfa120.x1acd7f00f3ce8dea)
					{
						return windowGroup3;
					}
				}
			}
			break;
		case DockSituation.Document:
		{
			if (x7f72cb59f44fe44c.DocumentContainer == null)
			{
				break;
			}
			WindowGroup[] array3 = x386f01b6cc4bfd98(x7f72cb59f44fe44c.DocumentContainer);
			foreach (WindowGroup windowGroup2 in array3)
			{
				if (windowGroup2.x0217cda8370c1f17 == xfffbdea061bfa120.x1acd7f00f3ce8dea)
				{
					return windowGroup2;
				}
			}
			break;
		}
		case DockSituation.Floating:
		{
			xa8c6fcd34ae0e2fe[] array = x7f72cb59f44fe44c.xd3f7bc4cdcdbbd11();
			int num2 = default;
			foreach (xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 in array)
			{
				WindowGroup[] array2 = x386f01b6cc4bfd98(xa8c6fcd34ae0e2fe2.x3b0ca20fdaf55c00);
				int num = 0;
				WindowGroup windowGroup;
				while (num < array2.Length)
				{
					windowGroup = array2[num];
					if (!(windowGroup.x0217cda8370c1f17 == xfffbdea061bfa120.x1acd7f00f3ce8dea))
					{
						num++;
						continue;
					}
					goto IL_0040;
				}
				continue;
				IL_0040:
				if ((num2 & 0) == 0)
				{
					return windowGroup;
				}
				break;
			}
			break;
		}
		}
		return null;
	}

	public static xa8c6fcd34ae0e2fe x94eafc5f4a9a0734(FrameworkElement x4bbc2c453c470189)
	{
		if (x4bbc2c453c470189 is ToolWindow toolWindow)
		{
			x4bbc2c453c470189 = (FrameworkElement)(object)toolWindow.WindowGroup;
		}
		UIElement val = (UIElement)(object)x4bbc2c453c470189;
		while (val != null)
		{
			if (val is xa8c6fcd34ae0e2fe result)
			{
				return result;
			}
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return null;
	}

	public static ToolWindow xdd7aadb2dc51d395(DockSite x7f72cb59f44fe44c, ToolWindow xdb3b6d6a2bf30132)
	{
		ToolWindow toolWindow = null;
		ToolWindow toolWindow2 = null;
		IOrderedEnumerable<ToolWindow> orderedEnumerable = from x9d007d79b26e5331 in x7f72cb59f44fe44c.GetAllWindows()
			where x9d007d79b26e5331.DockSituation != DockSituation.None && x9d007d79b26e5331 != xdb3b6d6a2bf30132
			orderby x9d007d79b26e5331.Metadata.LastFocused descending
			select x9d007d79b26e5331;
		foreach (ToolWindow item in orderedEnumerable)
		{
			if (item.DockSituation == DockSituation.Document && toolWindow2 == null)
			{
				toolWindow2 = item;
			}
			if (item.DockSituation != DockSituation.Document && toolWindow == null)
			{
				toolWindow = item;
			}
		}
		if (xdb3b6d6a2bf30132 != null && xdb3b6d6a2bf30132.DockSituation == DockSituation.Document && toolWindow2 != null)
		{
			return toolWindow2;
		}
		return toolWindow;
	}

	public static void x8efc33a82e1d8d84(ToolWindow x76b3d9d2638e5ecd)
	{
		x8efc33a82e1d8d84(x76b3d9d2638e5ecd, x76aa1bcf19e43644: false);
	}

	public static void x8efc33a82e1d8d84(ToolWindow x76b3d9d2638e5ecd, bool x76aa1bcf19e43644)
	{
		x68e583994d0940db();
		if (x76aa1bcf19e43644 && x76b3d9d2638e5ecd.IsFocusWithin && x76b3d9d2638e5ecd.DockSite != null)
		{
			xdd7aadb2dc51d395(x76b3d9d2638e5ecd.DockSite, x76b3d9d2638e5ecd)?.x6d1b64d6c637a91d(x53c0846b47593790: true);
		}
		WindowGroup windowGroup = x76b3d9d2638e5ecd.WindowGroup;
		if (windowGroup != null)
		{
			windowGroup.Windows.Remove(x76b3d9d2638e5ecd);
			if (windowGroup.Windows.Count == 0)
			{
				xaf92e3c82f3efd70(windowGroup);
			}
		}
		if (((FrameworkElement)x76b3d9d2638e5ecd).Parent != null)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionCannotRemoveDockableWindow);
		}
	}

	public static void xaf92e3c82f3efd70(WindowGroup x2df2648551d39285)
	{
		x68e583994d0940db();
		SplitContainer splitContainer = ((FrameworkElement)x2df2648551d39285).Parent as SplitContainer;
		if (splitContainer != null)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Remove((object)x2df2648551d39285);
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Count == 0)
			{
				xa0146c9f1fe5c023(splitContainer);
			}
			if (splitContainer.x0741055a93c1096f != null)
			{
				((DependencyObject)splitContainer).Dispatcher.BeginInvoke((Action)(() =>
				{
					((UIElement)splitContainer.x0741055a93c1096f).InvalidateMeasure();
				}));
			}
		}
		if (((FrameworkElement)x2df2648551d39285).Parent != null)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionCannotRemoveWindowGroup);
		}
	}

	private static void x6130cec77c7bcd73(SplitContainer xb6a159a84cb992d6, SplitContainer xde860fba55c41d76, FrameworkElement xa023f9f9059f07e4)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int num = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).IndexOf((object)xde860fba55c41d76);
		Size workingSize = ProportionalPanel.GetWorkingSize((FrameworkElement)(object)xde860fba55c41d76);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)xde860fba55c41d76).Items).Remove((object)xa023f9f9059f07e4);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).RemoveAt(num);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).Insert(num, (object)xa023f9f9059f07e4);
		ProportionalPanel.SetWorkingSize(xa023f9f9059f07e4, workingSize);
	}

	private static void xa0146c9f1fe5c023(SplitContainer x32a48f2091f0f2d3)
	{
		if (x32a48f2091f0f2d3 is DocumentContainer)
		{
			return;
		}
		if (((FrameworkElement)x32a48f2091f0f2d3).Parent is SplitContainer splitContainer)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Remove((object)x32a48f2091f0f2d3);
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Count == 0)
			{
				xa0146c9f1fe5c023(splitContainer);
			}
		}
		if (((FrameworkElement)x32a48f2091f0f2d3).Parent is DockSite dockSite && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)dockSite).Items).Contains((object)x32a48f2091f0f2d3))
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)dockSite).Items).Remove((object)x32a48f2091f0f2d3);
		}
		if (((FrameworkElement)x32a48f2091f0f2d3).Parent is xa8c6fcd34ae0e2fe { x17c7015a311b313e: false } xa8c6fcd34ae0e2fe2)
		{
			xa8c6fcd34ae0e2fe2.Close();
		}
	}

	internal static void x59373a5957a83020(Control x43bec302f92080b9)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		ScrollViewer val = null;
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)x43bec302f92080b9);
		UIElement val2 = (UIElement)(object)((parent is UIElement) ? parent : null);
		while (val2 != null)
		{
			val = (ScrollViewer)(object)((val2 is ScrollViewer) ? val2 : null);
			if (val != null || val2 is WindowGroup)
			{
				break;
			}
			DependencyObject parent2 = VisualTreeHelper.GetParent((DependencyObject)(object)val2);
			val2 = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
		}
		if (val == null || (int)val.HorizontalScrollBarVisibility == 0)
		{
			return;
		}
		object content = ((ContentControl)val).Content;
		UIElement val3 = (UIElement)((content is UIElement) ? content : null);
		if (val3 == null)
		{
			return;
		}
		try
		{
			Point val4 = ((UIElement)x43bec302f92080b9).TransformToVisual(val3).Transform(new Point(0.0, 0.0));
			if (val4.X + ((FrameworkElement)x43bec302f92080b9).ActualWidth > ((FrameworkElement)val).ActualWidth + val.HorizontalOffset)
			{
				val.ScrollToHorizontalOffset(val4.X + ((FrameworkElement)x43bec302f92080b9).ActualWidth - ((FrameworkElement)val).ActualWidth);
			}
			else if (val4.X < val.HorizontalOffset)
			{
				val.ScrollToHorizontalOffset(Math.Max(val4.X - 10.0, 0.0));
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private static bool xdde85cd76aee04f8(UIElement x800a2ad83daa6425)
	{
		return x8d870dba89f2ff39(x800a2ad83daa6425);
	}

	[CompilerGenerated]
	private static DateTime x68ba9cadf6f62e7e(ToolWindow x9d007d79b26e5331)
	{
		return x9d007d79b26e5331.Metadata.LastFocused;
	}
}
