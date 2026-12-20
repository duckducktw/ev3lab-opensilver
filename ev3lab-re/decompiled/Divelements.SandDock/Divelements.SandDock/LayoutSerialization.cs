using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.IsolatedStorage;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using Divelements.Licensing;
using Divelements.SandDock.Primitives;

namespace Divelements.SandDock;

public static class LayoutSerialization
{
	public static readonly DependencyProperty GuidProperty;

	public static readonly DependencyProperty GuidStringProperty;

	static LayoutSerialization()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		GuidProperty = DependencyProperty.RegisterAttached("Guid", typeof(Guid), typeof(LayoutSerialization), new PropertyMetadata((object)Guid.Empty, (PropertyChangedCallback)x2e272bef082331fb));
		GuidStringProperty = DependencyProperty.RegisterAttached("GuidString", typeof(string), typeof(LayoutSerialization), new PropertyMetadata((object)null, (PropertyChangedCallback)x71219ab92eadfc69));
	}

	internal static void x02cb79d10f5315d1(ToolWindow x76b3d9d2638e5ecd)
	{
		if (GetGuid((FrameworkElement)(object)x76b3d9d2638e5ecd) == Guid.Empty)
		{
			SetGuid((FrameworkElement)(object)x76b3d9d2638e5ecd, Guid.NewGuid());
		}
	}

	public static void SetGuidString(FrameworkElement element, string value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(GuidStringProperty, (object)value);
	}

	public static string GetGuidString(FrameworkElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (string)((DependencyObject)element).GetValue(GuidStringProperty);
	}

	private static void x71219ab92eadfc69(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		_ = (string)xfbf34718e704c6bc.OldValue;
		string text = (string)xfbf34718e704c6bc.NewValue;
		if (x4bbc2c453c470189 is ToolWindow element)
		{
			if (text != null)
			{
				SetGuid((FrameworkElement)(object)element, new Guid(text));
			}
			else
			{
				x4bbc2c453c470189.ClearValue(GuidProperty);
			}
		}
	}

	public static void SetGuid(FrameworkElement element, Guid value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(GuidProperty, (object)value);
	}

	public static Guid GetGuid(FrameworkElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (Guid)((DependencyObject)element).GetValue(GuidProperty);
	}

	private static void x2e272bef082331fb(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		_ = (Guid)xfbf34718e704c6bc.OldValue;
		_ = (Guid)xfbf34718e704c6bc.NewValue;
		if (x4bbc2c453c470189 is ToolWindow { DockSite: not null } toolWindow)
		{
			toolWindow.DockSite.x08953d02e400d049(toolWindow);
			toolWindow.DockSite.x310d7fc379b7ddb6(toolWindow);
		}
	}

	private static string x0c144824194e12eb(bool xbcea506a33cf9111)
	{
		return xbcea506a33cf9111.ToString(CultureInfo.InvariantCulture);
	}

	private static bool x7dda9d107d934995(string xbcea506a33cf9111)
	{
		return bool.Parse(xbcea506a33cf9111);
	}

	private static string xb441a3ba695b938d(long xbcea506a33cf9111)
	{
		return xbcea506a33cf9111.ToString(CultureInfo.InvariantCulture);
	}

	private static long xadc3902c60e43b8c(string xbcea506a33cf9111)
	{
		return long.Parse(xbcea506a33cf9111, CultureInfo.InvariantCulture);
	}

	private static string x29599d8c0c7d4ac0(double xbcea506a33cf9111)
	{
		return xbcea506a33cf9111.ToString(CultureInfo.InvariantCulture);
	}

	private static double xc47833c076488280(string xbcea506a33cf9111)
	{
		return double.Parse(xbcea506a33cf9111, CultureInfo.InvariantCulture);
	}

	private static string x30e7cc8d71a82ad6(int xbcea506a33cf9111)
	{
		return xbcea506a33cf9111.ToString(CultureInfo.InvariantCulture);
	}

	private static int x53ef17c505e3d60c(string xbcea506a33cf9111)
	{
		return int.Parse(xbcea506a33cf9111, CultureInfo.InvariantCulture);
	}

	private static string x728407d0c8dbe604(Point xbcea506a33cf9111)
	{
		return xbcea506a33cf9111.ToString((IFormatProvider)CultureInfo.InvariantCulture);
	}

	private static Point xa6c3bf813aa7df87(string xbcea506a33cf9111)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int num = xbcea506a33cf9111.IndexOf(CultureInfo.InvariantCulture.TextInfo.ListSeparator);
		double num2 = xc47833c076488280(xbcea506a33cf9111.Substring(0, num));
		double num3 = xc47833c076488280(xbcea506a33cf9111.Substring(num + 1));
		return new Point(num2, num3);
	}

	private static string x8191fd9833bd8cbd(Size xbcea506a33cf9111)
	{
		return x29599d8c0c7d4ac0(xbcea506a33cf9111.Width) + "," + x29599d8c0c7d4ac0(xbcea506a33cf9111.Height);
	}

	private static Size xc9f0b8c389c19aaf(string xbcea506a33cf9111)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int num = xbcea506a33cf9111.IndexOf(CultureInfo.InvariantCulture.TextInfo.ListSeparator);
		double num2 = xc47833c076488280(xbcea506a33cf9111.Substring(0, num));
		double num3 = xc47833c076488280(xbcea506a33cf9111.Substring(num + 1));
		return new Size(num2, num3);
	}

	private static string xd36fede78be11249(DateTime xbcea506a33cf9111)
	{
		return xbcea506a33cf9111.ToUniversalTime().ToString(CultureInfo.InvariantCulture);
	}

	private static DateTime x83f92134a1ba578a(string xbcea506a33cf9111)
	{
		return DateTime.Parse(xbcea506a33cf9111, CultureInfo.InvariantCulture).ToLocalTime();
	}

	private static Dictionary<string, string> x0d35021c95f865f8(XmlReader xe134235b3526fa75)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		while (xe134235b3526fa75.MoveToNextAttribute())
		{
			dictionary[xe134235b3526fa75.Name] = xe134235b3526fa75.Value;
		}
		return dictionary;
	}

	public static void LoadLayout(DockSite dockSite, string layout)
	{
		if (dockSite == null)
		{
			throw new ArgumentNullException("dockSite");
		}
		if (layout == null)
		{
			throw new ArgumentNullException("layout");
		}
		using (StringReader input = new StringReader(layout))
		{
			new XmlReaderSettings();
			XmlReader xmlReader = XmlReader.Create(input);
			if (xmlReader.ReadToFollowing("SandDockLayout"))
			{
				bool animateWindows = dockSite.FloatingCanvas.AnimateWindows;
				dockSite.FloatingCanvas.AnimateWindows = false;
				try
				{
					ToolWindow[] windows = new List<ToolWindow>(dockSite.GetAllWindows()).ToArray();
					using (new ToolWindow.xd5caeca4b1872a1a(windows))
					{
						x1ad54fd426571a47(dockSite, xmlReader);
					}
				}
				finally
				{
					dockSite.FloatingCanvas.AnimateWindows = animateWindows;
				}
			}
		}
		dockSite.xe2e4b22571e0e95b();
	}

	private static void x1ad54fd426571a47(DockSite x7f72cb59f44fe44c, XmlReader xe134235b3526fa75)
	{
		Dictionary<string, string> dictionary = x0d35021c95f865f8(xe134235b3526fa75);
		bool flag = x7dda9d107d934995(dictionary["IncludeDocuments"]);
		ClearLayout(x7f72cb59f44fe44c, flag);
		foreach (ToolWindow allWindow in x7f72cb59f44fe44c.GetAllWindows())
		{
			if (((FrameworkElement)allWindow).Parent != null && (flag || allWindow.DockSituation != DockSituation.Document))
			{
				throw new InvalidOperationException();
			}
		}
		while (xe134235b3526fa75.Read())
		{
			if (xe134235b3526fa75.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			switch (xe134235b3526fa75.Name)
			{
			case "Window":
				x0a680eda7ec8bd81(x7f72cb59f44fe44c, xe134235b3526fa75);
				break;
			case "DockedSplitContainer":
			{
				DockedSplitContainer dockedSplitContainer = xd04c36c37a8f99ab(x7f72cb59f44fe44c, xe134235b3526fa75);
				if (xd679d9fc970c8f10.x386f01b6cc4bfd98(dockedSplitContainer).Length != 0)
				{
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)x7f72cb59f44fe44c).Items).Add((object)dockedSplitContainer);
				}
				break;
			}
			case "FloatingWindow":
				xf52ad05830f9e775(x7f72cb59f44fe44c, xe134235b3526fa75);
				break;
			case "DocumentContainer":
				if (flag && x7f72cb59f44fe44c.DocumentContainer != null)
				{
					xdeadb29fda70344b(x7f72cb59f44fe44c, x7f72cb59f44fe44c.DocumentContainer, xe134235b3526fa75);
				}
				break;
			}
		}
	}

	private static void xdeadb29fda70344b(DockSite x7f72cb59f44fe44c, DocumentContainer x1f1a3b29d7ed7776, XmlReader xe134235b3526fa75)
	{
		x777159d109746247(x7f72cb59f44fe44c, x1f1a3b29d7ed7776, xe134235b3526fa75);
	}

	private static xa8c6fcd34ae0e2fe xf52ad05830f9e775(DockSite x7f72cb59f44fe44c, XmlReader xe134235b3526fa75)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = x0d35021c95f865f8(xe134235b3526fa75);
		Guid xb51cd75f17ace1ec = new Guid(dictionary["Guid"]);
		xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = x7f72cb59f44fe44c.x1cf0cbcfb39231a7(xb51cd75f17ace1ec);
		xa8c6fcd34ae0e2fe2.x12992900724b93dc = xa6c3bf813aa7df87(dictionary["Location"]);
		Size xb1090c5821a633b = new Size(0.0, 0.0);
		xb1090c5821a633b.Width = xc47833c076488280(dictionary["Width"]);
		xb1090c5821a633b.Height = xc47833c076488280(dictionary["Height"]);
		xa8c6fcd34ae0e2fe2.xb1090c5821a633b5 = xb1090c5821a633b;
		x777159d109746247(x7f72cb59f44fe44c, xa8c6fcd34ae0e2fe2.x3b0ca20fdaf55c00, xe134235b3526fa75);
		xa8c6fcd34ae0e2fe2.Show();
		return xa8c6fcd34ae0e2fe2;
	}

	private static WindowGroup x399868a2610dcb1f(DockSite x7f72cb59f44fe44c, XmlReader xe134235b3526fa75)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = x0d35021c95f865f8(xe134235b3526fa75);
		WindowGroup windowGroup = new WindowGroup();
		ProportionalPanel.SetWorkingSize((FrameworkElement)(object)windowGroup, xc9f0b8c389c19aaf(dictionary["WorkingSize"]));
		windowGroup.IsPinned = x7dda9d107d934995(dictionary["Pinned"]);
		windowGroup.x0217cda8370c1f17 = new Guid(dictionary["Guid"]);
		while (xe134235b3526fa75.Read() && xe134235b3526fa75.NodeType != XmlNodeType.EndElement)
		{
			if (xe134235b3526fa75.NodeType == XmlNodeType.Element && xe134235b3526fa75.Name == "Window")
			{
				Dictionary<string, string> dictionary2 = x0d35021c95f865f8(xe134235b3526fa75);
				ToolWindow toolWindow = x7f72cb59f44fe44c.FindWindow(new Guid(dictionary2["Guid"]));
				if (toolWindow != null)
				{
					windowGroup.Windows.Add(toolWindow);
				}
			}
		}
		ToolWindow toolWindow2 = x7f72cb59f44fe44c.FindWindow(new Guid(dictionary["SelectedWindow"]));
		if (toolWindow2 != null && windowGroup.Windows.Contains(toolWindow2))
		{
			windowGroup.SelectedWindow = toolWindow2;
		}
		return windowGroup;
	}

	private static DockedSplitContainer xd04c36c37a8f99ab(DockSite x7f72cb59f44fe44c, XmlReader xe134235b3526fa75)
	{
		Dictionary<string, string> dictionary = x0d35021c95f865f8(xe134235b3526fa75);
		DockedSplitContainer dockedSplitContainer = new DockedSplitContainer();
		dockedSplitContainer.Dock = (DockSide)Enum.Parse(typeof(DockSide), dictionary["Dock"], ignoreCase: false);
		dockedSplitContainer.ContentSize = xc47833c076488280(dictionary["ContentSize"]);
		x777159d109746247(x7f72cb59f44fe44c, dockedSplitContainer, xe134235b3526fa75);
		return dockedSplitContainer;
	}

	private static SplitContainer xc35be7f034ef4922(DockSite x7f72cb59f44fe44c, XmlReader xe134235b3526fa75)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = x0d35021c95f865f8(xe134235b3526fa75);
		SplitContainer splitContainer = new SplitContainer();
		splitContainer.WorkingSize = xc9f0b8c389c19aaf(dictionary["WorkingSize"]);
		x777159d109746247(x7f72cb59f44fe44c, splitContainer, xe134235b3526fa75);
		return splitContainer;
	}

	private static void x777159d109746247(DockSite x7f72cb59f44fe44c, SplitContainer x32a48f2091f0f2d3, XmlReader xe134235b3526fa75)
	{
		while (xe134235b3526fa75.Read() && xe134235b3526fa75.NodeType != XmlNodeType.EndElement)
		{
			if (xe134235b3526fa75.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			switch (xe134235b3526fa75.Name)
			{
			case "SplitContainer":
			{
				SplitContainer splitContainer = xc35be7f034ef4922(x7f72cb59f44fe44c, xe134235b3526fa75);
				if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Count != 0)
				{
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)x32a48f2091f0f2d3).Items).Add((object)splitContainer);
				}
				break;
			}
			case "WindowGroup":
			{
				WindowGroup windowGroup = x399868a2610dcb1f(x7f72cb59f44fe44c, xe134235b3526fa75);
				if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)windowGroup).Items).Count != 0)
				{
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)x32a48f2091f0f2d3).Items).Add((object)windowGroup);
				}
				break;
			}
			}
		}
	}

	private static void x0a680eda7ec8bd81(DockSite x7f72cb59f44fe44c, XmlReader xe134235b3526fa75)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = x0d35021c95f865f8(xe134235b3526fa75);
		ToolWindow toolWindow = x7f72cb59f44fe44c.FindWindow(new Guid(dictionary["Guid"]));
		if (toolWindow != null)
		{
			if (dictionary.ContainsKey("PopupSize"))
			{
				toolWindow.PopupSize = xc47833c076488280(dictionary["PopupSize"]);
			}
			toolWindow.Metadata.LastFocused = x83f92134a1ba578a(dictionary["LastFocused"]);
			toolWindow.Metadata.DockedContentSize = xc47833c076488280(dictionary["DockedContentSize"]);
			toolWindow.Metadata.LastOpenDockSituation = (DockSituation)Enum.Parse(typeof(DockSituation), dictionary["LastOpenDockSituation"], ignoreCase: false);
			toolWindow.Metadata.LastFixedDockSituation = (DockSituation)Enum.Parse(typeof(DockSituation), dictionary["LastFixedDockSituation"], ignoreCase: false);
			toolWindow.Metadata.LastFixedDockSide = (DockSide)Enum.Parse(typeof(DockSide), dictionary["DockedPosition"], ignoreCase: false);
			toolWindow.Metadata.xe54c39cad89808e2 = new Guid(dictionary["LastFloatingWindowGuid"]);
			toolWindow.FloatingLocation = ((dictionary["FloatingLocation"].Length != 0) ? new Nullable<Point>(xa6c3bf813aa7df87(dictionary["FloatingLocation"])) : ((Nullable<Point>)null));
			toolWindow.FloatingSize = xc9f0b8c389c19aaf(dictionary["FloatingSize"]);
			toolWindow.Metadata.xe62a3d24e0fde928.xd25c313925dc7d4e = x53ef17c505e3d60c(dictionary["LastDockContainerCount"]);
			toolWindow.Metadata.xe62a3d24e0fde928.x71a5d248534c8557 = x53ef17c505e3d60c(dictionary["LastDockContainerIndex"]);
			xac29055e1acf1a28(toolWindow, dictionary, toolWindow.Metadata.xe62a3d24e0fde928, "Docked");
			xac29055e1acf1a28(toolWindow, dictionary, toolWindow.Metadata.x25e1dbd0e63329bf, "Document");
			xac29055e1acf1a28(toolWindow, dictionary, toolWindow.Metadata.xba74b873ae2f845a, "Floating");
		}
	}

	private static void xac29055e1acf1a28(ToolWindow x76b3d9d2638e5ecd, Dictionary<string, string> x45871b1cb703f0cf, x129cb2a2bdfd0ab2 x592a8acce305e2d8, string x05bcae9c376a7a50)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		x592a8acce305e2d8.x3a4e0c379519d4a2 = xc9f0b8c389c19aaf(x45871b1cb703f0cf[x05bcae9c376a7a50 + "WorkingSize"]);
		x592a8acce305e2d8.x1acd7f00f3ce8dea = new Guid(x45871b1cb703f0cf[x05bcae9c376a7a50 + "WindowGroupGuid"]);
		x592a8acce305e2d8.xeb60189193347805 = x53ef17c505e3d60c(x45871b1cb703f0cf[x05bcae9c376a7a50 + "IndexInWindowGroup"]);
		x592a8acce305e2d8.x61743036ad30763d = xad77aeacfb4bb694(x45871b1cb703f0cf[x05bcae9c376a7a50 + "SplitPath"]);
	}

	private static int[] xad77aeacfb4bb694(string xc077f627453a9374)
	{
		if (xc077f627453a9374.Length == 0)
		{
			return new int[0];
		}
		string[] array = xc077f627453a9374.Split(new char[1] { '|' });
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = x53ef17c505e3d60c(array[i]);
		}
		return array2;
	}

	public static void ClearLayout(DockSite dockSite, bool includeDocuments)
	{
		int num3 = default;
		xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = null;
		xa8c6fcd34ae0e2fe[] array5 = null;
		if (dockSite == null)
		{
			throw new ArgumentNullException("dockSite");
		}
		DockedSplitContainer[] array = new DockedSplitContainer[dockSite.xe8d20bb87729706c.Count];
		dockSite.xe8d20bb87729706c.CopyTo(array, 0);
		dockSite.xe8d20bb87729706c.Clear();
		DockedSplitContainer[] array2 = array;
		int num = default;
		if ((uint)num > uint.MaxValue)
		{
			goto IL_0039;
		}
		int num2 = 0;
		while (num2 < array2.Length)
		{
			SplitContainer xd3311d815ca25f = array2[num2];
			ToolWindow[] array3 = xd679d9fc970c8f10.x19fa3ae70a75ea3c(xd3311d815ca25f);
			for (num = 0; num < array3.Length; num++)
			{
				ToolWindow toolWindow = array3[num];
				toolWindow.Hide();
			}
			if ((uint)(num - num) >= 0u)
			{
				num2++;
				continue;
			}
			goto IL_0086;
		}
		xa8c6fcd34ae0e2fe[] array4 = dockSite.xd3f7bc4cdcdbbd11();
		array5 = array4;
		num3 = 0;
		goto IL_0047;
		IL_0086:
		ToolWindow[] array6 = default;
		int num4 = default;
		ToolWindow toolWindow2 = array6[num4];
		toolWindow2.Hide();
		num4++;
		goto IL_0031;
		IL_0031:
		if (num4 >= array6.Length)
		{
			goto IL_0039;
		}
		goto IL_0086;
		IL_0047:
		if (num3 >= array5.Length)
		{
			if (includeDocuments && dockSite.DocumentContainer != null)
			{
				ToolWindow[] array7 = xd679d9fc970c8f10.x19fa3ae70a75ea3c(dockSite.DocumentContainer);
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)dockSite.DocumentContainer).Items).Clear();
				ToolWindow[] array8 = array7;
				foreach (ToolWindow toolWindow3 in array8)
				{
					toolWindow3.Hide();
				}
			}
			return;
		}
		xa8c6fcd34ae0e2fe2 = array5[num3];
		((UIElement)xa8c6fcd34ae0e2fe2).Visibility = (Visibility)1;
		ToolWindow[] array9 = xd679d9fc970c8f10.x19fa3ae70a75ea3c(xa8c6fcd34ae0e2fe2.x3b0ca20fdaf55c00);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)xa8c6fcd34ae0e2fe2.x3b0ca20fdaf55c00).Items).Clear();
		array6 = array9;
		num4 = 0;
		goto IL_0031;
		IL_0039:
		xa8c6fcd34ae0e2fe2.Close();
		num3++;
		goto IL_0047;
	}

	public static void SaveLayoutToIsolatedStorage(DockSite dockSite, bool includeDocuments)
	{
		string text = x98328a172a0e927b(dockSite);
		string text2 = SaveLayout(dockSite, includeDocuments);
		IsolatedStorageSettings.ApplicationSettings[text] = text2;
	}

	public static void LoadLayoutFromIsolatedStorage(DockSite dockSite)
	{
		string text = x98328a172a0e927b(dockSite);
		if (IsolatedStorageSettings.ApplicationSettings.Contains(text) && IsolatedStorageSettings.ApplicationSettings[text] is string { Length: not 0 } text2)
		{
			LoadLayout(dockSite, text2);
		}
	}

	private static string x98328a172a0e927b(DockSite x7f72cb59f44fe44c)
	{
		if (((FrameworkElement)x7f72cb59f44fe44c).Name != null && ((FrameworkElement)x7f72cb59f44fe44c).Name.Length != 0)
		{
			return ((FrameworkElement)x7f72cb59f44fe44c).Name + "_layout";
		}
		return "sanddocklayout";
	}

	public static string SaveLayout(DockSite dockSite, bool includeDocuments)
	{
		if (dockSite == null)
		{
			throw new ArgumentNullException("dockSite");
		}
		using StringWriter stringWriter = new StringWriter();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings))
		{
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("SandDockLayout");
			xmlWriter.WriteAttributeString("Version", x82d9ac98ca71b857.xa901efc767c6d5ae(typeof(LayoutSerialization).Assembly).ToString());
			xmlWriter.WriteAttributeString("IncludeDocuments", x0c144824194e12eb(includeDocuments));
			foreach (ToolWindow allWindow in dockSite.GetAllWindows())
			{
				if (x569baefcaa407a6b(allWindow) && (includeDocuments || allWindow.DockSituation != DockSituation.Document))
				{
					x4229d31a884b2577(allWindow, xmlWriter);
				}
			}
			foreach (DockedSplitContainer item in dockSite.xe8d20bb87729706c)
			{
				if (xcf324f013237ce9a(item))
				{
					xa53993a452bf4eba(item, xmlWriter);
				}
			}
			x5651d5c997d9832e(dockSite, xmlWriter);
			if (includeDocuments && dockSite.DocumentContainer != null)
			{
				xdd4308d6977f1f3e(dockSite.DocumentContainer, xmlWriter);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		return stringWriter.ToString();
	}

	private static void x5651d5c997d9832e(DockSite x7f72cb59f44fe44c, XmlWriter x536ee0b561cc97c2)
	{
		xa8c6fcd34ae0e2fe[] array = x7f72cb59f44fe44c.xd3f7bc4cdcdbbd11();
		foreach (xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 in array)
		{
			if (xcf324f013237ce9a(xa8c6fcd34ae0e2fe2.x3b0ca20fdaf55c00))
			{
				x197813d3b1ab5507(xa8c6fcd34ae0e2fe2, x536ee0b561cc97c2);
			}
		}
	}

	private static void xdd4308d6977f1f3e(DocumentContainer x1f1a3b29d7ed7776, XmlWriter xbdfb620b7167944b)
	{
		xbdfb620b7167944b.WriteStartElement("DocumentContainer");
		x1be2df41c4226337(x1f1a3b29d7ed7776, xbdfb620b7167944b);
		xbdfb620b7167944b.WriteEndElement();
	}

	private static void x197813d3b1ab5507(xa8c6fcd34ae0e2fe x3db253e15383fe11, XmlWriter xbdfb620b7167944b)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		xbdfb620b7167944b.WriteStartElement("FloatingWindow");
		xbdfb620b7167944b.WriteAttributeString("Location", x728407d0c8dbe604(x3db253e15383fe11.x12992900724b93dc));
		Size xb1090c5821a633b = x3db253e15383fe11.xb1090c5821a633b5;
		xbdfb620b7167944b.WriteAttributeString("Width", x29599d8c0c7d4ac0(xb1090c5821a633b.Width));
		Size xb1090c5821a633b2 = x3db253e15383fe11.xb1090c5821a633b5;
		xbdfb620b7167944b.WriteAttributeString("Height", x29599d8c0c7d4ac0(xb1090c5821a633b2.Height));
		xbdfb620b7167944b.WriteAttributeString("Guid", x3db253e15383fe11.x0217cda8370c1f17.ToString());
		x1be2df41c4226337(x3db253e15383fe11.x3b0ca20fdaf55c00, xbdfb620b7167944b);
		xbdfb620b7167944b.WriteEndElement();
	}

	private static void xd01cb2985eabf02d(WindowGroup x2df2648551d39285, XmlWriter xbdfb620b7167944b)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		x02cb79d10f5315d1(x2df2648551d39285.SelectedWindow);
		xbdfb620b7167944b.WriteStartElement("WindowGroup");
		xbdfb620b7167944b.WriteAttributeString("WorkingSize", x8191fd9833bd8cbd(ProportionalPanel.GetWorkingSize((FrameworkElement)(object)x2df2648551d39285)));
		xbdfb620b7167944b.WriteAttributeString("Pinned", x0c144824194e12eb(x2df2648551d39285.IsPinned));
		xbdfb620b7167944b.WriteAttributeString("SelectedWindow", GetGuid((FrameworkElement)(object)x2df2648551d39285.SelectedWindow).ToString());
		xbdfb620b7167944b.WriteAttributeString("Guid", x2df2648551d39285.x0217cda8370c1f17.ToString());
		foreach (ToolWindow window in x2df2648551d39285.Windows)
		{
			if (x569baefcaa407a6b(window))
			{
				x02cb79d10f5315d1(window);
				xbdfb620b7167944b.WriteStartElement("Window");
				xbdfb620b7167944b.WriteAttributeString("Guid", GetGuid((FrameworkElement)(object)window).ToString());
				xbdfb620b7167944b.WriteEndElement();
			}
		}
		xbdfb620b7167944b.WriteEndElement();
	}

	private static void xa53993a452bf4eba(DockedSplitContainer xd399f5c958d9baf2, XmlWriter xbdfb620b7167944b)
	{
		xbdfb620b7167944b.WriteStartElement("DockedSplitContainer");
		xbdfb620b7167944b.WriteAttributeString("Dock", xd399f5c958d9baf2.Dock.ToString());
		xbdfb620b7167944b.WriteAttributeString("ContentSize", x29599d8c0c7d4ac0(xd399f5c958d9baf2.ContentSize));
		x1be2df41c4226337(xd399f5c958d9baf2, xbdfb620b7167944b);
		xbdfb620b7167944b.WriteEndElement();
	}

	private static void x9ed331b683fee4a5(SplitContainer x32a48f2091f0f2d3, XmlWriter xbdfb620b7167944b)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		xbdfb620b7167944b.WriteStartElement("SplitContainer");
		xbdfb620b7167944b.WriteAttributeString("WorkingSize", x8191fd9833bd8cbd(x32a48f2091f0f2d3.WorkingSize));
		x1be2df41c4226337(x32a48f2091f0f2d3, xbdfb620b7167944b);
		xbdfb620b7167944b.WriteEndElement();
	}

	private static void x1be2df41c4226337(SplitContainer x32a48f2091f0f2d3, XmlWriter xbdfb620b7167944b)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		foreach (FrameworkElement item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)x32a48f2091f0f2d3).Items)
		{
			FrameworkElement val = item;
			if (val is SplitContainer x32a48f2091f0f2d4 && xcf324f013237ce9a(x32a48f2091f0f2d4))
			{
				x9ed331b683fee4a5(x32a48f2091f0f2d4, xbdfb620b7167944b);
			}
			if (val is WindowGroup x2df2648551d && xcf324f013237ce9a(x2df2648551d))
			{
				xd01cb2985eabf02d(x2df2648551d, xbdfb620b7167944b);
			}
		}
	}

	private static void x4229d31a884b2577(ToolWindow x76b3d9d2638e5ecd, XmlWriter xbdfb620b7167944b)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		x02cb79d10f5315d1(x76b3d9d2638e5ecd);
		xbdfb620b7167944b.WriteStartElement("Window");
		xbdfb620b7167944b.WriteAttributeString("Guid", GetGuid((FrameworkElement)(object)x76b3d9d2638e5ecd).ToString());
		xbdfb620b7167944b.WriteAttributeString("PopupSize", x29599d8c0c7d4ac0(x76b3d9d2638e5ecd.PopupSize));
		xbdfb620b7167944b.WriteAttributeString("LastFocused", xd36fede78be11249(x76b3d9d2638e5ecd.Metadata.LastFocused));
		xbdfb620b7167944b.WriteAttributeString("DockedContentSize", x29599d8c0c7d4ac0(x76b3d9d2638e5ecd.Metadata.DockedContentSize));
		xbdfb620b7167944b.WriteAttributeString("LastOpenDockSituation", x76b3d9d2638e5ecd.Metadata.LastOpenDockSituation.ToString());
		xbdfb620b7167944b.WriteAttributeString("LastFixedDockSituation", x76b3d9d2638e5ecd.Metadata.LastFixedDockSituation.ToString());
		xbdfb620b7167944b.WriteAttributeString("DockedPosition", x76b3d9d2638e5ecd.Metadata.LastFixedDockSide.ToString());
		xbdfb620b7167944b.WriteAttributeString("LastFloatingWindowGuid", x76b3d9d2638e5ecd.Metadata.xe54c39cad89808e2.ToString());
		xbdfb620b7167944b.WriteAttributeString("FloatingLocation", x76b3d9d2638e5ecd.FloatingLocation.HasValue ? x728407d0c8dbe604(x76b3d9d2638e5ecd.FloatingLocation.Value) : string.Empty);
		xbdfb620b7167944b.WriteAttributeString("FloatingSize", x8191fd9833bd8cbd(x76b3d9d2638e5ecd.FloatingSize));
		xbdfb620b7167944b.WriteAttributeString("LastDockContainerCount", x30e7cc8d71a82ad6(x76b3d9d2638e5ecd.Metadata.xe62a3d24e0fde928.xd25c313925dc7d4e));
		xbdfb620b7167944b.WriteAttributeString("LastDockContainerIndex", x30e7cc8d71a82ad6(x76b3d9d2638e5ecd.Metadata.xe62a3d24e0fde928.x71a5d248534c8557));
		x47161f81513f1258(x76b3d9d2638e5ecd, xbdfb620b7167944b, x76b3d9d2638e5ecd.Metadata.xe62a3d24e0fde928, "Docked");
		x47161f81513f1258(x76b3d9d2638e5ecd, xbdfb620b7167944b, x76b3d9d2638e5ecd.Metadata.x25e1dbd0e63329bf, "Document");
		x47161f81513f1258(x76b3d9d2638e5ecd, xbdfb620b7167944b, x76b3d9d2638e5ecd.Metadata.xba74b873ae2f845a, "Floating");
		xbdfb620b7167944b.WriteEndElement();
	}

	private static void x47161f81513f1258(ToolWindow x76b3d9d2638e5ecd, XmlWriter xbdfb620b7167944b, x129cb2a2bdfd0ab2 x592a8acce305e2d8, string x05bcae9c376a7a50)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		xbdfb620b7167944b.WriteAttributeString(x05bcae9c376a7a50 + "WorkingSize", x8191fd9833bd8cbd(x592a8acce305e2d8.x3a4e0c379519d4a2));
		xbdfb620b7167944b.WriteAttributeString(x05bcae9c376a7a50 + "WindowGroupGuid", x592a8acce305e2d8.x1acd7f00f3ce8dea.ToString());
		xbdfb620b7167944b.WriteAttributeString(x05bcae9c376a7a50 + "IndexInWindowGroup", x30e7cc8d71a82ad6(x592a8acce305e2d8.xeb60189193347805));
		xbdfb620b7167944b.WriteAttributeString(x05bcae9c376a7a50 + "SplitPath", x8c8bb4495a487cc5(x592a8acce305e2d8.x61743036ad30763d));
	}

	private static string x8c8bb4495a487cc5(int[] x6a80d3cc98596663)
	{
		string[] array = new string[x6a80d3cc98596663.Length];
		for (int i = 0; i < x6a80d3cc98596663.Length; i++)
		{
			array[i] = x30e7cc8d71a82ad6(x6a80d3cc98596663[i]);
		}
		return string.Join("|", array);
	}

	private static bool xcf324f013237ce9a(WindowGroup x2df2648551d39285)
	{
		foreach (ToolWindow window in x2df2648551d39285.Windows)
		{
			if (x569baefcaa407a6b(window))
			{
				return true;
			}
		}
		return false;
	}

	private static bool xcf324f013237ce9a(SplitContainer x32a48f2091f0f2d3)
	{
		ToolWindow[] array = xd679d9fc970c8f10.x19fa3ae70a75ea3c(x32a48f2091f0f2d3);
		foreach (ToolWindow x76b3d9d2638e5ecd in array)
		{
			if (x569baefcaa407a6b(x76b3d9d2638e5ecd))
			{
				return true;
			}
		}
		return false;
	}

	private static bool x569baefcaa407a6b(ToolWindow x76b3d9d2638e5ecd)
	{
		return true;
	}
}
