using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Divelements.SandDock.InteractiveDocking;

namespace Divelements.SandDock.Primitives;

internal class xa8c6fcd34ae0e2fe : Window
{
	private DockSite x7f72cb59f44fe44c;

	private Guid xb51cd75f17ace1ec;

	private WindowGroup x02f59fde384fceac;

	private bool x74c1e7c8247bd68a;

	private Point x9820a8b63818d22d;

	private Splitter x9f6e0c398309d076;

	public bool x17c7015a311b313e => x74c1e7c8247bd68a;

	public WindowGroup xef59f3f7d247e912
	{
		get
		{
			return x02f59fde384fceac;
		}
		set
		{
			if (value != x02f59fde384fceac)
			{
				if (x02f59fde384fceac != null)
				{
					x02f59fde384fceac.ShowTitlebar = true;
					x02f59fde384fceac.xf5f5540058506dfb -= x100fef2a3b5b54b3;
				}
				x02f59fde384fceac = value;
				if (x02f59fde384fceac != null)
				{
					x02f59fde384fceac.ShowTitlebar = false;
					x02f59fde384fceac.xf5f5540058506dfb += x100fef2a3b5b54b3;
				}
				x3f01b04c1d421427();
			}
		}
	}

	public Guid x0217cda8370c1f17 => xb51cd75f17ace1ec;

	public SplitContainer x3b0ca20fdaf55c00
	{
		get
		{
			return ((ContentControl)this).Content as SplitContainer;
		}
		set
		{
			if (value != ((ContentControl)this).Content)
			{
				if (x3b0ca20fdaf55c00 != null)
				{
					x3b0ca20fdaf55c00.xb567ad2b13e32ae2 -= x7f43fea7da8fadb5;
					x3b0ca20fdaf55c00.x91d006a8299d7934(null, xaa3c066bb09ef43f.x4d0b9d4447ba7566, null, 0);
				}
				((ContentControl)this).Content = value;
				if (x3b0ca20fdaf55c00 != null)
				{
					x3b0ca20fdaf55c00.x91d006a8299d7934(x7f72cb59f44fe44c, xaa3c066bb09ef43f.x5d1aeeb0b6ebccac, null, 0);
					x3b0ca20fdaf55c00.xb567ad2b13e32ae2 += x7f43fea7da8fadb5;
				}
				x1d9abf18b9fbd9f9();
			}
		}
	}

	public Size xb1090c5821a633b5
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return WindowHost.GetRestoredSize(this);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			WindowHost.SetRestoredSize(this, value);
		}
	}

	public Point x12992900724b93dc
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return new Point(WindowHost.GetX((UIElement)(object)this), WindowHost.GetY((UIElement)(object)this));
		}
		set
		{
			WindowHost.SetX((UIElement)(object)this, value.X);
			WindowHost.SetY((UIElement)(object)this, value.Y);
		}
	}

	public xa8c6fcd34ae0e2fe(DockSite dockSite, Guid guid)
	{
		x7f72cb59f44fe44c = dockSite;
		xb51cd75f17ace1ec = guid;
		WindowStyle = WindowStyle.ToolWindow;
		((Control)this).Background = ((Control)dockSite).Background;
		ShowActivated = false;
		x3b0ca20fdaf55c00 = new SplitContainer();
	}

	public override void OnApplyTemplate()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (x9f6e0c398309d076 != null)
		{
			x9f6e0c398309d076.x513ee044244af56b -= x8caa488ce4b4bc33;
			x9f6e0c398309d076.xe7b96db1194cce56 -= xd31440b74c6ddcd3;
			x9f6e0c398309d076.DragStarted -= xd673172f0dec189a;
		}
		x9f6e0c398309d076 = base.GetTemplateChild("MoveSplitter") as Splitter;
		if (x9f6e0c398309d076 != null)
		{
			x9f6e0c398309d076.x513ee044244af56b += x8caa488ce4b4bc33;
			x9f6e0c398309d076.xe7b96db1194cce56 += xd31440b74c6ddcd3;
			x9f6e0c398309d076.DragStarted += xd673172f0dec189a;
		}
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		base.OnClosing(e);
		ToolWindow[] array = xd679d9fc970c8f10.x19fa3ae70a75ea3c(x3b0ca20fdaf55c00);
		foreach (ToolWindow toolWindow in array)
		{
			if (!toolWindow.AllowClose)
			{
				e.Cancel = true;
				return;
			}
		}
		x74c1e7c8247bd68a = true;
		try
		{
			((Control)x7f72cb59f44fe44c).IsTabStop = true;
			((Control)x7f72cb59f44fe44c).Focus();
			ToolWindow[] array2 = xd679d9fc970c8f10.x19fa3ae70a75ea3c(x3b0ca20fdaf55c00);
			foreach (ToolWindow toolWindow2 in array2)
			{
				if (!toolWindow2.Close())
				{
					e.Cancel = true;
					break;
				}
			}
		}
		finally
		{
			x74c1e7c8247bd68a = false;
			xd679d9fc970c8f10.xdd7aadb2dc51d395(x7f72cb59f44fe44c, null)?.Open(WindowOpenMethod.OpenSelectActivate);
			((Control)x7f72cb59f44fe44c).IsTabStop = false;
		}
	}

	public void xb81fae045ebd30b5()
	{
		ToolWindow toolWindow = null;
		if (xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)this))
		{
			toolWindow = xf3f9f0652104120d();
		}
		using (new ToolWindow.xd5caeca4b1872a1a(xd679d9fc970c8f10.x19fa3ae70a75ea3c(x3b0ca20fdaf55c00)))
		{
			WindowGroup[] array = xd679d9fc970c8f10.x386f01b6cc4bfd98(x3b0ca20fdaf55c00);
			int num = 0;
			int i = default;
			while (true)
			{
				if (num >= array.Length)
				{
					if (toolWindow != null)
					{
						if ((uint)i >= 0u)
						{
							((UIElement)x7f72cb59f44fe44c).UpdateLayout();
							toolWindow.x6d1b64d6c637a91d(x53c0846b47593790: true);
							break;
						}
						continue;
					}
					break;
				}
				WindowGroup windowGroup = array[num];
				if (windowGroup.SelectedWindow.Metadata.LastFixedDockSituation == DockSituation.Docked)
				{
					WindowGroup windowGroup2 = windowGroup;
					ToolWindow toolWindow2 = ((windowGroup.Windows.Count == 1) ? windowGroup.Windows[0] : null);
					windowGroup.Dock(WindowOpenMethod.OpenSelectActivate);
					if (toolWindow2 != null)
					{
						windowGroup2 = toolWindow2.WindowGroup;
					}
					windowGroup2.x408b3b58cf2ac7a9();
				}
				else
				{
					ToolWindow[] array2 = new ToolWindow[windowGroup.Windows.Count];
					windowGroup.Windows.CopyTo(array2, 0);
					ToolWindow[] array3 = array2;
					if ((uint)(i - i) < 0u)
					{
						break;
					}
					for (i = 0; i < array3.Length; i++)
					{
						ToolWindow toolWindow3 = array3[i];
						xd679d9fc970c8f10.x8efc33a82e1d8d84(toolWindow3);
						toolWindow3.Document(WindowOpenMethod.OpenSelectActivate);
					}
				}
				num++;
			}
		}
	}

	private ToolWindow xf3f9f0652104120d()
	{
		WindowGroup[] array = xd679d9fc970c8f10.x386f01b6cc4bfd98(x3b0ca20fdaf55c00);
		foreach (WindowGroup windowGroup in array)
		{
			if (windowGroup.SelectedWindow != null)
			{
				return windowGroup.SelectedWindow;
			}
		}
		return null;
	}

	private void xd673172f0dec189a(object xe0292b9ed559da7d, DragStartedEventArgs xfbf34718e704c6bc)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Splitter splitter = (Splitter)xe0292b9ed559da7d;
		((UIElement)splitter).ReleaseMouseCapture();
		DockingManager dockingManager = new DockingManager(x7f72cb59f44fe44c, this, x9820a8b63818d22d);
		dockingManager.Start();
	}

	private void xd31440b74c6ddcd3(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ToolWindow toolWindow = null;
		DateTime dateTime = DateTime.MinValue;
		MouseEventArgs e = (MouseEventArgs)xfbf34718e704c6bc;
		x9820a8b63818d22d = e.GetPosition((UIElement)(object)this);
		WindowGroup[] array = xd679d9fc970c8f10.x386f01b6cc4bfd98(x3b0ca20fdaf55c00);
		foreach (WindowGroup windowGroup in array)
		{
			if (windowGroup.SelectedWindow != null && windowGroup.SelectedWindow.Metadata.LastFocused >= dateTime)
			{
				dateTime = windowGroup.SelectedWindow.Metadata.LastFocused;
				toolWindow = windowGroup.SelectedWindow;
			}
		}
		toolWindow?.x5b7f6ddd07ded8cd();
	}

	private void x8caa488ce4b4bc33(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		xb81fae045ebd30b5();
	}

	private void x7f43fea7da8fadb5(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x1d9abf18b9fbd9f9();
	}

	private void x1d9abf18b9fbd9f9()
	{
		if (x3b0ca20fdaf55c00 != null && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)x3b0ca20fdaf55c00).Items).Count == 1 && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)x3b0ca20fdaf55c00).Items)[0] is WindowGroup)
		{
			xef59f3f7d247e912 = (WindowGroup)((PresentationFrameworkCollection<object>)(object)((ItemsControl)x3b0ca20fdaf55c00).Items)[0];
		}
		else
		{
			xef59f3f7d247e912 = null;
		}
	}

	protected internal override void OnLocationChanged()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		base.OnLocationChanged();
		WindowGroup[] array = xd679d9fc970c8f10.x386f01b6cc4bfd98(x3b0ca20fdaf55c00);
		foreach (WindowGroup windowGroup in array)
		{
			foreach (ToolWindow window in windowGroup.Windows)
			{
				window.FloatingLocation = x12992900724b93dc;
			}
		}
	}

	protected internal override void OnSizeChanged()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		base.OnSizeChanged();
		WindowGroup[] array = xd679d9fc970c8f10.x386f01b6cc4bfd98(x3b0ca20fdaf55c00);
		foreach (WindowGroup windowGroup in array)
		{
			foreach (ToolWindow window in windowGroup.Windows)
			{
				window.FloatingSize = xb1090c5821a633b5;
			}
		}
	}

	internal void x3f01b04c1d421427()
	{
		if (xef59f3f7d247e912 == null)
		{
			Title = string.Empty;
		}
		else
		{
			Title = ((xef59f3f7d247e912.SelectedWindow != null) ? xef59f3f7d247e912.SelectedWindow.Title : null);
		}
	}

	private void x100fef2a3b5b54b3(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		Title = ((x02f59fde384fceac.SelectedWindow != null) ? x02f59fde384fceac.SelectedWindow.Title : null);
	}
}
