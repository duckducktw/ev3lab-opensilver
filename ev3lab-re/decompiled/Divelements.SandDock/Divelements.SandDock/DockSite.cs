using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.Licensing;
using Divelements.SandDock.Automation;
using Divelements.SandDock.InteractiveDocking;
using Divelements.SandDock.Primitives;
using Divelements.SandDock.Properties;
using Divelements.Util;

namespace Divelements.SandDock;

public class DockSite : ItemsControl
{
	internal const double xdb2b8faf7aefe99a = 10.0;

	public static readonly DependencyProperty LastActiveWindowProperty;

	private DockSitePanel x24109e4b8f285cf0;

	private x7085dbe8b097b514 x047ce29e86327cc3;

	private UIElement x3aea029e24e57c67;

	private ShowWindowGroupTabs xb68e65094a441d44 = ShowWindowGroupTabs.WhenNecessary;

	private List<ToolWindow> x5114f276062ac139;

	private UnpinnedTray xc8aadb114935815f;

	private UnpinnedTray x62ce05a45a7d081b;

	private UnpinnedTray xfdcc5d16df98e8dc;

	private UnpinnedTray xdddf90834b58029a;

	private PopupWindowHost x35635373357dc558;

	private PopupWindowHost x4af3e4e124e96cb7;

	private PopupWindowHost x3c813433213d0b67;

	private PopupWindowHost x162cb0f88bd541d5;

	private WindowHost xc4148bca8b293730;

	private xbf44d83cbb952b71 xa6650edf75690660;

	private Dictionary<Guid, xa8c6fcd34ae0e2fe> x9f0bfeacdecad59b;

	private DocumentContainer x1f1a3b29d7ed7776;

	private bool xe9e9b3d3e65eabed;

	private PopupAnimationType x12640481c105dbfe = PopupAnimationType.Combined;

	private EventHandler<DockingStartedEventArgs> xc5f1fda5242cf905;

	private EventHandler x61e179c33c87efd9;

	private EventHandler<ToolWindowEventArgs> x42a48f2d9510e1e7;

	private EventHandler<ToolWindowEventArgs> x17069597026fa3c2;

	private EventHandler xd2275cc45428fef0;

	private EventHandler<ShowWindowOptionsEventArgs> xba5ce1df86ba24cc;

	private EventHandler<LoadWindowEventArgs> xe5bf5d4820d5626d;

	[CompilerGenerated]
	private static Func<ToolWindow, bool> xcb5110745db8648f;

	[CompilerGenerated]
	private static Func<ToolWindow, DateTime> x1ecac4c96d3f3733;

	[CompilerGenerated]
	private static Func<ToolWindow, bool> x90d2682d7adec16e;

	[CompilerGenerated]
	private static Func<ToolWindow, DateTime> xcd3a29c3cfb3776e;

	internal Rect x6440a25c6ad098c3
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (x24109e4b8f285cf0 != null)
			{
				return x24109e4b8f285cf0.RemainingClientBounds;
			}
			return Rect.Empty;
		}
	}

	public ToolWindow LastActiveWindow
	{
		get
		{
			return (ToolWindow)((DependencyObject)this).GetValue(LastActiveWindowProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(LastActiveWindowProperty, (object)value);
		}
	}

	public DocumentContainer DocumentContainer
	{
		get
		{
			return x1f1a3b29d7ed7776;
		}
		set
		{
			if (value != x1f1a3b29d7ed7776)
			{
				if (x1f1a3b29d7ed7776 != null)
				{
					x1f1a3b29d7ed7776.x91d006a8299d7934(null, xaa3c066bb09ef43f.x4d0b9d4447ba7566, null, 0);
				}
				x1f1a3b29d7ed7776 = value;
				if (x1f1a3b29d7ed7776 != null)
				{
					x1f1a3b29d7ed7776.x91d006a8299d7934(this, xaa3c066bb09ef43f.x58d2ccae3c5cfd08, null, 0);
				}
			}
		}
	}

	internal Key xf508aef22bbe7161 => (Key)46;

	public WindowHost FloatingCanvas
	{
		get
		{
			if (xc4148bca8b293730 == null)
			{
				xc4148bca8b293730 = WindowHost.Default;
			}
			return xc4148bca8b293730;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Window[] array = new Window[0];
			if (xc4148bca8b293730 != null)
			{
				array = new Window[((PresentationFrameworkCollection<UIElement>)(object)((Panel)xc4148bca8b293730).Children).Count];
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)xc4148bca8b293730).Children).CopyTo((UIElement[])(object)array, 0);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)xc4148bca8b293730).Children).Clear();
			}
			xc4148bca8b293730 = value;
			Window[] array2 = array;
			foreach (Window window in array2)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)xc4148bca8b293730).Children).Add((UIElement)(object)window);
			}
		}
	}

	internal xbf44d83cbb952b71 x6ef6bd04351b4c9e => xa6650edf75690660;

	internal xbf44d83cbb952b71 xbf44d83cbb952b71
	{
		get
		{
			if (xa6650edf75690660 == null)
			{
				xa6650edf75690660 = new xbf44d83cbb952b71(this);
				Canvas.SetZIndex((UIElement)(object)xa6650edf75690660, 99);
				if (!xa4ad26c01345312a.xd882b4e118d5eb7d((FrameworkElement)(object)xa6650edf75690660, 99))
				{
					if (x24109e4b8f285cf0 == null)
					{
						throw new InvalidOperationException("SandDock was unable to show docking hints. Ensure the root element within your application is a Grid.");
					}
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)x24109e4b8f285cf0).Children).Add((UIElement)(object)xa6650edf75690660);
				}
			}
			return xa6650edf75690660;
		}
	}

	internal int xdc97d870097de38e => 200;

	internal int x4cee4d243a090514 => 350;

	internal bool xaf585445e9d9b68b => true;

	[Category("Common Properties")]
	[DefaultValue(typeof(PopupAnimationType), "Combined")]
	public PopupAnimationType AnimationType
	{
		get
		{
			return x12640481c105dbfe;
		}
		set
		{
			x12640481c105dbfe = value;
		}
	}

	public ShowWindowGroupTabs ShowWindowGroupTabs
	{
		get
		{
			return xb68e65094a441d44;
		}
		set
		{
			if (value == xb68e65094a441d44)
			{
				return;
			}
			xb68e65094a441d44 = value;
			foreach (ToolWindow allWindow in GetAllWindows())
			{
				if (allWindow.WindowGroup != null)
				{
					allWindow.WindowGroup.xf9bc5c58ec5246ce();
				}
			}
		}
	}

	public UIElement VisualContent
	{
		get
		{
			return x3aea029e24e57c67;
		}
		private set
		{
			if (value != x3aea029e24e57c67)
			{
				if (x24109e4b8f285cf0 != null && x3aea029e24e57c67 != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)x24109e4b8f285cf0).Children).Remove(x3aea029e24e57c67);
				}
				if (x3aea029e24e57c67 != null && (object)x3aea029e24e57c67 == DocumentContainer)
				{
					DocumentContainer = null;
				}
				x3aea029e24e57c67 = value;
				if (x24109e4b8f285cf0 != null && x3aea029e24e57c67 != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)x24109e4b8f285cf0).Children).Add(x3aea029e24e57c67);
				}
				if (x3aea029e24e57c67 is DocumentContainer documentContainer)
				{
					DocumentContainer = documentContainer;
				}
			}
		}
	}

	[Category("Common")]
	public bool ShowWindowOptionsButton
	{
		get
		{
			return xe9e9b3d3e65eabed;
		}
		set
		{
			if (value == xe9e9b3d3e65eabed)
			{
				return;
			}
			xe9e9b3d3e65eabed = value;
			foreach (ToolWindow allWindow in GetAllWindows())
			{
				if (allWindow.WindowGroup != null)
				{
					allWindow.WindowGroup.x43fffa20848957df();
				}
			}
		}
	}

	internal x7085dbe8b097b514 xe8d20bb87729706c => x047ce29e86327cc3;

	public event EventHandler<DockingStartedEventArgs> DockingStarted
	{
		add
		{
			EventHandler<DockingStartedEventArgs> eventHandler = xc5f1fda5242cf905;
			EventHandler<DockingStartedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DockingStartedEventArgs> value2 = (EventHandler<DockingStartedEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xc5f1fda5242cf905, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<DockingStartedEventArgs> eventHandler = xc5f1fda5242cf905;
			EventHandler<DockingStartedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DockingStartedEventArgs> value2 = (EventHandler<DockingStartedEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xc5f1fda5242cf905, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler DockingStopped
	{
		add
		{
			EventHandler eventHandler = x61e179c33c87efd9;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x61e179c33c87efd9, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = x61e179c33c87efd9;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x61e179c33c87efd9, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<ToolWindowEventArgs> WindowRegistered
	{
		add
		{
			EventHandler<ToolWindowEventArgs> eventHandler = x42a48f2d9510e1e7;
			EventHandler<ToolWindowEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ToolWindowEventArgs> value2 = (EventHandler<ToolWindowEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x42a48f2d9510e1e7, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<ToolWindowEventArgs> eventHandler = x42a48f2d9510e1e7;
			EventHandler<ToolWindowEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ToolWindowEventArgs> value2 = (EventHandler<ToolWindowEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x42a48f2d9510e1e7, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<ToolWindowEventArgs> WindowUnregistered
	{
		add
		{
			EventHandler<ToolWindowEventArgs> eventHandler = x17069597026fa3c2;
			EventHandler<ToolWindowEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ToolWindowEventArgs> value2 = (EventHandler<ToolWindowEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x17069597026fa3c2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<ToolWindowEventArgs> eventHandler = x17069597026fa3c2;
			EventHandler<ToolWindowEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ToolWindowEventArgs> value2 = (EventHandler<ToolWindowEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x17069597026fa3c2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler LastActiveWindowChanged
	{
		add
		{
			EventHandler eventHandler = xd2275cc45428fef0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xd2275cc45428fef0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = xd2275cc45428fef0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xd2275cc45428fef0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<ShowWindowOptionsEventArgs> ShowWindowOptions
	{
		add
		{
			EventHandler<ShowWindowOptionsEventArgs> eventHandler = xba5ce1df86ba24cc;
			EventHandler<ShowWindowOptionsEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ShowWindowOptionsEventArgs> value2 = (EventHandler<ShowWindowOptionsEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xba5ce1df86ba24cc, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<ShowWindowOptionsEventArgs> eventHandler = xba5ce1df86ba24cc;
			EventHandler<ShowWindowOptionsEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ShowWindowOptionsEventArgs> value2 = (EventHandler<ShowWindowOptionsEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xba5ce1df86ba24cc, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<LoadWindowEventArgs> LoadWindow
	{
		add
		{
			EventHandler<LoadWindowEventArgs> eventHandler = xe5bf5d4820d5626d;
			EventHandler<LoadWindowEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<LoadWindowEventArgs> value2 = (EventHandler<LoadWindowEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xe5bf5d4820d5626d, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<LoadWindowEventArgs> eventHandler = xe5bf5d4820d5626d;
			EventHandler<LoadWindowEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<LoadWindowEventArgs> value2 = (EventHandler<LoadWindowEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xe5bf5d4820d5626d, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static DockSite()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		LastActiveWindowProperty = DependencyProperty.Register("LastActiveWindow", typeof(ToolWindow), typeof(DockSite), new PropertyMetadata((object)null, (PropertyChangedCallback)x72fc8f53c3cbb4c0));
	}

	public DockSite()
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(DockSite);
		x047ce29e86327cc3 = new x7085dbe8b097b514(this);
		x5114f276062ac139 = new List<ToolWindow>();
		x9f0bfeacdecad59b = new Dictionary<Guid, xa8c6fcd34ae0e2fe>();
		x35635373357dc558 = new PopupWindowHost(this, DockSide.Left);
		x4af3e4e124e96cb7 = new PopupWindowHost(this, DockSide.Right);
		x3c813433213d0b67 = new PopupWindowHost(this, DockSide.Top);
		x162cb0f88bd541d5 = new PopupWindowHost(this, DockSide.Bottom);
		Canvas.SetZIndex((UIElement)(object)x35635373357dc558, 2);
		Canvas.SetZIndex((UIElement)(object)x4af3e4e124e96cb7, 2);
		Canvas.SetZIndex((UIElement)(object)x3c813433213d0b67, 2);
		Canvas.SetZIndex((UIElement)(object)x162cb0f88bd541d5, 2);
		xc8aadb114935815f = new UnpinnedTray(this, DockSide.Left, x35635373357dc558);
		x62ce05a45a7d081b = new UnpinnedTray(this, DockSide.Right, x4af3e4e124e96cb7);
		xfdcc5d16df98e8dc = new UnpinnedTray(this, DockSide.Top, x3c813433213d0b67);
		xdddf90834b58029a = new UnpinnedTray(this, DockSide.Bottom, x162cb0f88bd541d5);
		Canvas.SetZIndex((UIElement)(object)xc8aadb114935815f, 1);
		Canvas.SetZIndex((UIElement)(object)x62ce05a45a7d081b, 1);
		Canvas.SetZIndex((UIElement)(object)xfdcc5d16df98e8dc, 1);
		Canvas.SetZIndex((UIElement)(object)xdddf90834b58029a, 1);
		((FrameworkElement)this).Loaded += x5b25d92845d46d28;
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return (AutomationPeer)(object)new x872a5ef27cd5056d(this);
	}

	private void x5b25d92845d46d28(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
	}

	protected internal virtual void OnShowWindowOptions(ShowWindowOptionsEventArgs e)
	{
		if (xba5ce1df86ba24cc != null)
		{
			xba5ce1df86ba24cc(this, e);
		}
	}

	internal void xeb53a27ff96ae489()
	{
		LastActiveWindow = (from x9d007d79b26e5331 in GetAllWindows()
			where x9d007d79b26e5331.DockSituation != DockSituation.None
			orderby x9d007d79b26e5331.Metadata.LastFocused descending
			select x9d007d79b26e5331).FirstOrDefault();
	}

	protected virtual void OnLastActiveWindowChanged(EventArgs e)
	{
		xd679d9fc970c8f10.x1bfedb81111c56cf();
		try
		{
			if (xd2275cc45428fef0 != null)
			{
				xd2275cc45428fef0(this, e);
			}
		}
		finally
		{
			xd679d9fc970c8f10.x6a0b5cc1ee52d476();
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
	}

	internal GeneralTransform x533844c6c4dc7b79(UIElement x6f9a35a1a04b6e05)
	{
		if (x24109e4b8f285cf0 != null)
		{
			return x6f9a35a1a04b6e05.TransformToVisual((UIElement)(object)x24109e4b8f285cf0);
		}
		return x6f9a35a1a04b6e05.TransformToVisual((UIElement)(object)this);
	}

	protected virtual void OnWindowRegistered(ToolWindowEventArgs e)
	{
		if (x42a48f2d9510e1e7 != null)
		{
			x42a48f2d9510e1e7(this, e);
		}
	}

	protected virtual void OnWindowUnregistered(ToolWindowEventArgs e)
	{
		if (x17069597026fa3c2 != null)
		{
			x17069597026fa3c2(this, e);
		}
	}

	protected virtual void OnLoadWindow(LoadWindowEventArgs e)
	{
		if (xe5bf5d4820d5626d != null)
		{
			xe5bf5d4820d5626d(this, e);
		}
	}

	protected internal virtual void OnDockingStarted(DockingStartedEventArgs e)
	{
		if (xc5f1fda5242cf905 != null)
		{
			xc5f1fda5242cf905(this, e);
		}
	}

	protected internal virtual void OnDockingStopped(EventArgs e)
	{
		if (x61e179c33c87efd9 != null)
		{
			x61e179c33c87efd9(this, e);
		}
	}

	internal UnpinnedTray x3f9164416029b6fd(DockSide xc67c8a7775a13b36)
	{
		return xc67c8a7775a13b36 switch
		{
			DockSide.Left => xc8aadb114935815f, 
			DockSide.Right => x62ce05a45a7d081b, 
			DockSide.Top => xfdcc5d16df98e8dc, 
			_ => xdddf90834b58029a, 
		};
	}

	internal PopupWindowHost x595bc0358158cf38(DockSide xc67c8a7775a13b36)
	{
		return xc67c8a7775a13b36 switch
		{
			DockSide.Left => x35635373357dc558, 
			DockSide.Right => x4af3e4e124e96cb7, 
			DockSide.Top => x3c813433213d0b67, 
			_ => x162cb0f88bd541d5, 
		};
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (x24109e4b8f285cf0 != null)
		{
			x24109e4b8f285cf0.DockSite = null;
		}
		x24109e4b8f285cf0 = base.GetTemplateChild("LayoutPanel") as DockSitePanel;
		if (x24109e4b8f285cf0 != null)
		{
			x24109e4b8f285cf0.DockSite = this;
		}
	}

	internal xa8c6fcd34ae0e2fe x1cf0cbcfb39231a7(Guid xb51cd75f17ace1ec)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = new xa8c6fcd34ae0e2fe(this, xb51cd75f17ace1ec);
		x9f3af6ae66e806da(xa8c6fcd34ae0e2fe2);
		((Control)xa8c6fcd34ae0e2fe2).FontFamily = ((Control)this).FontFamily;
		((Control)xa8c6fcd34ae0e2fe2).FontSize = ((Control)this).FontSize;
		((Control)xa8c6fcd34ae0e2fe2).FontStyle = ((Control)this).FontStyle;
		((Control)xa8c6fcd34ae0e2fe2).FontWeight = ((Control)this).FontWeight;
		return xa8c6fcd34ae0e2fe2;
	}

	internal void x9f3af6ae66e806da(xa8c6fcd34ae0e2fe x76b3d9d2638e5ecd)
	{
		x9f0bfeacdecad59b[x76b3d9d2638e5ecd.x0217cda8370c1f17] = x76b3d9d2638e5ecd;
		x76b3d9d2638e5ecd.Closed += x2b161c25cb38af6d;
	}

	internal void x00b0c4008d6b6bb7(xa8c6fcd34ae0e2fe x76b3d9d2638e5ecd)
	{
		x9f0bfeacdecad59b.Remove(x76b3d9d2638e5ecd.x0217cda8370c1f17);
		x76b3d9d2638e5ecd.Closed -= x2b161c25cb38af6d;
	}

	private void x2b161c25cb38af6d(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		xa8c6fcd34ae0e2fe x76b3d9d2638e5ecd = (xa8c6fcd34ae0e2fe)xe0292b9ed559da7d;
		x00b0c4008d6b6bb7(x76b3d9d2638e5ecd);
	}

	internal xa8c6fcd34ae0e2fe[] xd3f7bc4cdcdbbd11()
	{
		xa8c6fcd34ae0e2fe[] array = new xa8c6fcd34ae0e2fe[x9f0bfeacdecad59b.Count];
		x9f0bfeacdecad59b.Values.CopyTo(array, 0);
		return array;
	}

	internal xa8c6fcd34ae0e2fe x9cf2d00b9687c109(Guid xb51cd75f17ace1ec)
	{
		if (x9f0bfeacdecad59b.TryGetValue(xb51cd75f17ace1ec, out var value))
		{
			return value;
		}
		return null;
	}

	private int x55d8c5608110eb02(DockedSplitContainer x32a48f2091f0f2d3)
	{
		int num = 0;
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count; i++)
		{
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[i] == x32a48f2091f0f2d3)
			{
				return num;
			}
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[i] is DockedSplitContainer)
			{
				num++;
			}
		}
		return -1;
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		if (true)
		{
			switch (e.Action)
			{
			case NotifyCollectionChangedAction.Remove:
				if (e.OldItems[0] is DockedSplitContainer item2)
				{
					x047ce29e86327cc3.Remove(item2);
				}
				if (e.OldItems[0] == VisualContent)
				{
					VisualContent = null;
				}
				return;
			default:
				x047ce29e86327cc3.Clear();
				foreach (object item3 in (PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)
				{
					if (item3 is DockedSplitContainer item)
					{
						x047ce29e86327cc3.Add(item);
					}
				}
				if (VisualContent != null && !((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Contains((object)VisualContent))
				{
					VisualContent = null;
				}
				return;
			case NotifyCollectionChangedAction.Add:
				break;
			}
			if (e.NewItems.Count == 0 || e.NewItems.Count > 1)
			{
				throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionOnlyOneAdditionSupported);
			}
			if (e.NewItems[0] is DockedSplitContainer dockedSplitContainer)
			{
				x047ce29e86327cc3.Insert(x55d8c5608110eb02(dockedSplitContainer), dockedSplitContainer);
				return;
			}
			object? obj = e.NewItems[0];
			UIElement val = (UIElement)((obj is UIElement) ? obj : null);
			if (val != null && VisualContent == null)
			{
				VisualContent = val;
				return;
			}
		}
		throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionDockSiteContent);
	}

	public DockedSplitContainer CreateDockedSplitContainer(DockSide dock, DockSiteEdge edge, double contentSize)
	{
		if (edge == DockSiteEdge.Outside)
		{
			return CreateDockedSplitContainer(dock, 0, contentSize);
		}
		return CreateDockedSplitContainer(dock, ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count, contentSize);
	}

	public DockedSplitContainer CreateDockedSplitContainer(DockSide dock, int index, double contentSize)
	{
		DockedSplitContainer dockedSplitContainer = new DockedSplitContainer();
		dockedSplitContainer.Dock = dock;
		dockedSplitContainer.ContentSize = contentSize;
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Insert(index, (object)dockedSplitContainer);
		return dockedSplitContainer;
	}

	internal DockedSplitContainer[] xd3d24eb44e5e585f(DockSide xc67c8a7775a13b36)
	{
		DockedSplitContainer[] array = new DockedSplitContainer[xe8d20bb87729706c.Count];
		int num = 0;
		for (int i = 0; i < xe8d20bb87729706c.Count; i++)
		{
			if (xe8d20bb87729706c[i].Dock == xc67c8a7775a13b36)
			{
				array[num++] = xe8d20bb87729706c[i];
			}
		}
		DockedSplitContainer[] array2 = new DockedSplitContainer[num];
		Array.Copy(array, array2, num);
		return array2;
	}

	private void x939b53621784eef4()
	{
		foreach (DockedSplitContainer item in xe8d20bb87729706c)
		{
			x939b53621784eef4(item);
		}
	}

	internal void x939b53621784eef4(DockedSplitContainer x32a48f2091f0f2d3)
	{
		switch (x32a48f2091f0f2d3.Dock)
		{
		case DockSide.Top:
			x32a48f2091f0f2d3.x91d006a8299d7934(this, xaa3c066bb09ef43f.xa18d78abe52c222f, xfdcc5d16df98e8dc, 0);
			break;
		case DockSide.Bottom:
			x32a48f2091f0f2d3.x91d006a8299d7934(this, xaa3c066bb09ef43f.xc37416c68fbf7598, xdddf90834b58029a, 0);
			break;
		case DockSide.Left:
			x32a48f2091f0f2d3.x91d006a8299d7934(this, xaa3c066bb09ef43f.xcaf0f31d9128e046, xc8aadb114935815f, 0);
			break;
		case DockSide.Right:
			x32a48f2091f0f2d3.x91d006a8299d7934(this, xaa3c066bb09ef43f.x761695aec8511d22, x62ce05a45a7d081b, 0);
			break;
		}
	}

	internal void x310d7fc379b7ddb6(ToolWindow x76b3d9d2638e5ecd)
	{
		x5114f276062ac139.Add(x76b3d9d2638e5ecd);
		OnWindowRegistered(new ToolWindowEventArgs(x76b3d9d2638e5ecd));
	}

	internal void x08953d02e400d049(ToolWindow x76b3d9d2638e5ecd)
	{
		bool flag = LastActiveWindow == x76b3d9d2638e5ecd;
		x5114f276062ac139.Remove(x76b3d9d2638e5ecd);
		OnWindowUnregistered(new ToolWindowEventArgs(x76b3d9d2638e5ecd));
		if (flag)
		{
			xeb53a27ff96ae489();
		}
	}

	public ToolWindow FindWindow(Guid guid)
	{
		foreach (ToolWindow item in x5114f276062ac139)
		{
			if (LayoutSerialization.GetGuid((FrameworkElement)(object)item) == guid)
			{
				return item;
			}
		}
		LoadWindowEventArgs e = new LoadWindowEventArgs(guid);
		xd679d9fc970c8f10.x1bfedb81111c56cf();
		try
		{
			OnLoadWindow(e);
		}
		finally
		{
			xd679d9fc970c8f10.x6a0b5cc1ee52d476();
		}
		if (e.Window != null)
		{
			e.Window.DockSite = this;
			LayoutSerialization.SetGuid((FrameworkElement)(object)e.Window, guid);
			return e.Window;
		}
		return null;
	}

	public IEnumerable<ToolWindow> GetAllWindows()
	{
		return new List<ToolWindow>(x5114f276062ac139);
	}

	public IEnumerable<ToolWindow> GetAllWindows(DockSituation dockSituation)
	{
		return x5114f276062ac139.Where((ToolWindow w) => w.DockSituation == dockSituation);
	}

	private void xb4108ad1ff8ebf2b(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
	}

	private static void x72fc8f53c3cbb4c0(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		DockSite dockSite = (DockSite)(object)x4bbc2c453c470189;
		dockSite.OnLastActiveWindowChanged(EventArgs.Empty);
	}

	internal void x99404c1b922ecd6f(DockedSplitContainer x32a48f2091f0f2d3)
	{
	}

	internal void x59a51642731871cf(DockedSplitContainer x32a48f2091f0f2d3)
	{
		if (x24109e4b8f285cf0 != null)
		{
			x24109e4b8f285cf0.x2718b7ae985b925a(x32a48f2091f0f2d3);
		}
		x939b53621784eef4(x32a48f2091f0f2d3);
	}

	internal void x6b1f030b7c0c283f(DockedSplitContainer x32a48f2091f0f2d3)
	{
		if (x24109e4b8f285cf0 != null)
		{
			x24109e4b8f285cf0.xa0146c9f1fe5c023(x32a48f2091f0f2d3);
		}
		x32a48f2091f0f2d3.x91d006a8299d7934(null, xaa3c066bb09ef43f.x4d0b9d4447ba7566, null, 0);
	}

	internal bool xe2e4b22571e0e95b()
	{
		IOrderedEnumerable<ToolWindow> orderedEnumerable = from x9d007d79b26e5331 in GetAllWindows()
			where x9d007d79b26e5331.DockSituation == DockSituation.Document
			orderby x9d007d79b26e5331.Metadata.LastFocused descending
			select x9d007d79b26e5331;
		using (IEnumerator<ToolWindow> enumerator = orderedEnumerable.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ToolWindow current = enumerator.Current;
				current.x6d1b64d6c637a91d(x53c0846b47593790: true);
				return true;
			}
		}
		if (VisualContent != null)
		{
			Control val = xd679d9fc970c8f10.xe168d5971a933ae9(VisualContent);
			if (val != null)
			{
				val.Focus();
				return true;
			}
		}
		return false;
	}

	public static void ActivateProduct(string licenseKey)
	{
		x82d9ac98ca71b857.x8aad3d0d5bf60719(licenseKey);
	}

	[CompilerGenerated]
	private static bool x5638ba71052bd2f0(ToolWindow x9d007d79b26e5331)
	{
		return x9d007d79b26e5331.DockSituation != DockSituation.None;
	}

	[CompilerGenerated]
	private static DateTime x3a3e3a7f3bfcd920(ToolWindow x9d007d79b26e5331)
	{
		return x9d007d79b26e5331.Metadata.LastFocused;
	}

	[CompilerGenerated]
	private static bool xe05a6d3413687348(ToolWindow x9d007d79b26e5331)
	{
		return x9d007d79b26e5331.DockSituation == DockSituation.Document;
	}

	[CompilerGenerated]
	private static DateTime x41210d29c02161a5(ToolWindow x9d007d79b26e5331)
	{
		return x9d007d79b26e5331.Metadata.LastFocused;
	}
}
