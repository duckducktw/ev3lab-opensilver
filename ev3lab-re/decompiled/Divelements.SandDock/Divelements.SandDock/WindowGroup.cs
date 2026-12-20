using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Divelements.SandDock.InteractiveDocking;
using Divelements.SandDock.Primitives;
using Divelements.SandDock.Properties;
using Divelements.SandDock.Switching;

namespace Divelements.SandDock;

[TemplateVisualState(GroupName = "TitlebarState", Name = "TitlebarShowing")]
[TemplateVisualState(GroupName = "FocusState", Name = "FocusWithin")]
[TemplateVisualState(GroupName = "TitlebarState", Name = "TitlebarHidden")]
[TemplateVisualState(GroupName = "WindowStyle", Name = "DocumentWindow")]
[TemplateVisualState(GroupName = "FocusState", Name = "FocusWithout")]
[TemplateVisualState(GroupName = "WindowStyle", Name = "ToolWindow")]
[TemplateVisualState(GroupName = "WindowState", Name = "Normal")]
[TemplateVisualState(GroupName = "WindowState", Name = "Collapsed")]
public class WindowGroup : ItemsControl
{
	public static readonly DependencyProperty WorkingSizeProperty;

	public static readonly DependencyProperty IsPinnedProperty;

	public static readonly DependencyProperty SelectedWindowProperty;

	public static readonly DependencyProperty IsSelectedProperty;

	public static readonly DependencyProperty ShowTabsProperty;

	public static readonly DependencyProperty IsCollapsedProperty;

	public static readonly DependencyProperty ShowTitlebarProperty;

	public static readonly DependencyProperty TitleProperty;

	private ContentPresenter xdb486b191df25082;

	private WindowTabPanel xe5ac419a441dc0eb;

	private Button x2e60aaa15fd6f539;

	private Button x5e4848e82798d60b;

	private Button xc46ea145319f08db;

	private Button x6b017f3139dde3ae;

	private Button x728da4ee329fbd25;

	private Splitter xa6aea6a8cfbf17d5;

	private UIElement x9d93df28f9fcdf95;

	private ScrollViewer x14fde03960ea28bd;

	private Popup x8813a4e040fbc3dc;

	private ListBox x50adae5b8312d3ac;

	private Panel x3ea8134ec54a7edd;

	private WindowCollection x8fb2a5bf0df0416f;

	private DockSite x7f72cb59f44fe44c;

	private xaa3c066bb09ef43f x9c911703d455884e;

	private bool x927abf6f73953a36;

	private bool x6b4f74297b5f1df7;

	private Guid xb51cd75f17ace1ec;

	private UnpinnedTray xc52e01d3c7c64b75;

	private UnpinnedTray x1f05ed3568006032;

	private Point x454e10d42c2de915;

	private Panel x48018139f5f30cd1
	{
		get
		{
			return x3ea8134ec54a7edd;
		}
		set
		{
			if (value == x3ea8134ec54a7edd)
			{
				return;
			}
			if (x3ea8134ec54a7edd != null)
			{
				foreach (ToolWindow window in Windows)
				{
					x722c4b593635a426(window);
				}
				if (x1f05ed3568006032 != null)
				{
					x1f05ed3568006032.xaf92e3c82f3efd70(this);
				}
			}
			x3ea8134ec54a7edd = value;
			if (x3ea8134ec54a7edd == null)
			{
				return;
			}
			int num = 0;
			foreach (ToolWindow window2 in Windows)
			{
				x26b3145e5d93cf57(window2, num++);
			}
			x96cf6257c030373c();
		}
	}

	public bool IsFocusWithin
	{
		get
		{
			return x6b4f74297b5f1df7;
		}
		private set
		{
			if (value != x6b4f74297b5f1df7)
			{
				x6b4f74297b5f1df7 = value;
				x84a7fec9edd8e076();
			}
		}
	}

	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TitleProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

	public bool ShowTitlebar
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowTitlebarProperty);
		}
		internal set
		{
			((DependencyObject)this).SetValue(ShowTitlebarProperty, (object)value);
		}
	}

	public bool IsCollapsed
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsCollapsedProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsCollapsedProperty, (object)value);
		}
	}

	public UnpinnedTray Tray
	{
		get
		{
			return xc52e01d3c7c64b75;
		}
		private set
		{
			if (value != xc52e01d3c7c64b75)
			{
				xc52e01d3c7c64b75 = value;
				x77b6a2fc27dd1161();
			}
		}
	}

	private DockSite xbf171097d3c5ce59
	{
		get
		{
			return x7f72cb59f44fe44c;
		}
		set
		{
			if (value != x7f72cb59f44fe44c)
			{
				x7f72cb59f44fe44c = value;
				xf9bc5c58ec5246ce();
				x43fffa20848957df();
			}
		}
	}

	public bool ShowTabs
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowTabsProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ShowTabsProperty, (object)value);
		}
	}

	internal Guid x0217cda8370c1f17
	{
		get
		{
			if (xb51cd75f17ace1ec == Guid.Empty)
			{
				xb51cd75f17ace1ec = Guid.NewGuid();
			}
			return xb51cd75f17ace1ec;
		}
		set
		{
			xb51cd75f17ace1ec = value;
		}
	}

	public WindowCollection Windows => x8fb2a5bf0df0416f;

	public ToolWindow SelectedWindow
	{
		get
		{
			return (ToolWindow)((DependencyObject)this).GetValue(SelectedWindowProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedWindowProperty, (object)value);
		}
	}

	[Category("Common")]
	public bool IsPinned
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsPinnedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsPinnedProperty, (object)value);
		}
	}

	private xaa3c066bb09ef43f xaa3c066bb09ef43f
	{
		get
		{
			return x9c911703d455884e;
		}
		set
		{
			if (value != x9c911703d455884e)
			{
				x9c911703d455884e = value;
				x1b56c857c3170f99 = value == xaa3c066bb09ef43f.x58d2ccae3c5cfd08;
				x1acec5e73c6a9811();
				xf9bc5c58ec5246ce();
			}
		}
	}

	private bool x1b56c857c3170f99
	{
		get
		{
			return x927abf6f73953a36;
		}
		set
		{
			if (value != x927abf6f73953a36)
			{
				x927abf6f73953a36 = value;
				xef854314d6c789c8();
				x32e0a8d46a494fbf();
			}
		}
	}

	[Category("Common")]
	public Size WorkingSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(WorkingSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(WorkingSizeProperty, (object)value);
		}
	}

	internal event EventHandler xf5f5540058506dfb;

	static WindowGroup()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected Obj, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		WorkingSizeProperty = DependencyProperty.Register("WorkingSize", typeof(Size), typeof(WindowGroup), new PropertyMetadata((object)ProportionalPanel.x678a32e378f73fe6, (PropertyChangedCallback)x6723505c5d17a271));
		IsPinnedProperty = DependencyProperty.Register("IsPinned", typeof(bool), typeof(WindowGroup), new PropertyMetadata((object)true, (PropertyChangedCallback)x1eeb41923564a127));
		SelectedWindowProperty = DependencyProperty.Register("SelectedWindow", typeof(ToolWindow), typeof(WindowGroup), new PropertyMetadata((object)null, (PropertyChangedCallback)x94a037e54c82257b));
		IsSelectedProperty = DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(WindowGroup), new PropertyMetadata((object)false));
		ShowTabsProperty = DependencyProperty.Register("ShowTabs", typeof(bool), typeof(WindowGroup), new PropertyMetadata((object)false, (PropertyChangedCallback)xf4e53e6551b4a51e));
		IsCollapsedProperty = DependencyProperty.Register("IsCollapsed", typeof(bool), typeof(WindowGroup), new PropertyMetadata((object)false, (PropertyChangedCallback)x9134d08cfdd08449));
		ShowTitlebarProperty = DependencyProperty.Register("ShowTitlebar", typeof(bool), typeof(WindowGroup), new PropertyMetadata((object)true, (PropertyChangedCallback)xe2b0c718851d0e9d));
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(WindowGroup), new PropertyMetadata((object)string.Empty));
	}

	public WindowGroup()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		base.DefaultStyleKey = typeof(WindowGroup);
		x6723505c5d17a271((DependencyObject)(object)this, default);
		x8fb2a5bf0df0416f = new WindowCollection(this);
	}

	public override void OnApplyTemplate()
	{
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected Obj, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected Obj, but got Unknown
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected Obj, but got Unknown
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected Obj, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Expected Obj, but got Unknown
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected Obj, but got Unknown
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Expected Obj, but got Unknown
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (xdb486b191df25082 != null)
		{
			xdb486b191df25082.Content = null;
		}
		if (x2e60aaa15fd6f539 != null)
		{
			((ButtonBase)x2e60aaa15fd6f539).Click -= x2d69679d5d0c03de;
		}
		if (x5e4848e82798d60b != null)
		{
			((ButtonBase)x5e4848e82798d60b).Click -= x2d69679d5d0c03de;
		}
		if (x728da4ee329fbd25 != null)
		{
			((ButtonBase)x728da4ee329fbd25).Click -= x62b92256c16b2c58;
		}
		if (xc46ea145319f08db != null)
		{
			((ButtonBase)xc46ea145319f08db).Click -= xa20d6fc7437a1a99;
		}
		if (xa6aea6a8cfbf17d5 != null)
		{
			xa6aea6a8cfbf17d5.x513ee044244af56b -= x8caa488ce4b4bc33;
			xa6aea6a8cfbf17d5.xe7b96db1194cce56 -= xd31440b74c6ddcd3;
			xa6aea6a8cfbf17d5.DragDelta -= x1daccb85306029d1;
		}
		if (x6b017f3139dde3ae != null)
		{
			((ButtonBase)x6b017f3139dde3ae).Click -= xd0ab6ad7c2f462bc;
		}
		if (x50adae5b8312d3ac != null)
		{
			if (false)
			{
				goto IL_00e9;
			}
			((UIElement)x50adae5b8312d3ac).LostFocus -= xb00c84258495faf3;
			((UIElement)x50adae5b8312d3ac).MouseLeftButtonUp -= xb99eb3b2923e7af8;
			((UIElement)x50adae5b8312d3ac).KeyDown -= xea752bcf0552455d;
		}
		DependencyObject templateChild = base.GetTemplateChild("ContentPresenter");
		xdb486b191df25082 = (ContentPresenter)(object)((templateChild is ContentPresenter) ? templateChild : null);
		xe5ac419a441dc0eb = base.GetTemplateChild("WindowTabPanel") as WindowTabPanel;
		DependencyObject templateChild2 = base.GetTemplateChild("CloseButton");
		x2e60aaa15fd6f539 = (Button)(object)((templateChild2 is Button) ? templateChild2 : null);
		DependencyObject templateChild3 = base.GetTemplateChild("CloseButton2");
		x5e4848e82798d60b = (Button)(object)((templateChild3 is Button) ? templateChild3 : null);
		DependencyObject templateChild4 = base.GetTemplateChild("PinButton");
		xc46ea145319f08db = (Button)(object)((templateChild4 is Button) ? templateChild4 : null);
		xa6aea6a8cfbf17d5 = base.GetTemplateChild("TitlebarSplitter") as Splitter;
		DependencyObject templateChild5 = base.GetTemplateChild("TabStrip");
		x9d93df28f9fcdf95 = (UIElement)(object)((templateChild5 is UIElement) ? templateChild5 : null);
		DependencyObject templateChild6 = base.GetTemplateChild("ScrollViewer");
		x14fde03960ea28bd = (ScrollViewer)(object)((templateChild6 is ScrollViewer) ? templateChild6 : null);
		DependencyObject templateChild7 = base.GetTemplateChild("WindowsButton");
		x6b017f3139dde3ae = (Button)(object)((templateChild7 is Button) ? templateChild7 : null);
		DependencyObject templateChild8 = base.GetTemplateChild("WindowsPopup");
		x8813a4e040fbc3dc = (Popup)(object)((templateChild8 is Popup) ? templateChild8 : null);
		DependencyObject templateChild9 = base.GetTemplateChild("WindowsListBox");
		x50adae5b8312d3ac = (ListBox)(object)((templateChild9 is ListBox) ? templateChild9 : null);
		DependencyObject templateChild10 = base.GetTemplateChild("OptionsButton");
		x728da4ee329fbd25 = (Button)(object)((templateChild10 is Button) ? templateChild10 : null);
		if (xdb486b191df25082 != null)
		{
			x37dfe84b9c44816b();
		}
		if (xe5ac419a441dc0eb != null)
		{
			x77b6a2fc27dd1161();
		}
		if (x9d93df28f9fcdf95 != null)
		{
			xeb5192942c5815f5();
		}
		if (x2e60aaa15fd6f539 != null)
		{
			((ButtonBase)x2e60aaa15fd6f539).Click += x2d69679d5d0c03de;
		}
		if (x5e4848e82798d60b != null)
		{
			((ButtonBase)x5e4848e82798d60b).Click += x2d69679d5d0c03de;
		}
		if (x728da4ee329fbd25 != null)
		{
			((ButtonBase)x728da4ee329fbd25).Click += x62b92256c16b2c58;
		}
		if (xc46ea145319f08db != null)
		{
			((ButtonBase)xc46ea145319f08db).Click += xa20d6fc7437a1a99;
		}
		if (xa6aea6a8cfbf17d5 != null)
		{
			xa6aea6a8cfbf17d5.x513ee044244af56b += x8caa488ce4b4bc33;
			xa6aea6a8cfbf17d5.xe7b96db1194cce56 += xd31440b74c6ddcd3;
			xa6aea6a8cfbf17d5.DragDelta += x1daccb85306029d1;
		}
		if (x6b017f3139dde3ae != null)
		{
			((ButtonBase)x6b017f3139dde3ae).Click += xd0ab6ad7c2f462bc;
		}
		if (x50adae5b8312d3ac != null)
		{
			((UIElement)x50adae5b8312d3ac).LostFocus += xb00c84258495faf3;
			((UIElement)x50adae5b8312d3ac).MouseLeftButtonUp += xb99eb3b2923e7af8;
			((UIElement)x50adae5b8312d3ac).KeyDown += xea752bcf0552455d;
		}
		xb3b617aa96e80e9e();
		x84a7fec9edd8e076();
		x1acec5e73c6a9811();
		x32e0a8d46a494fbf();
		x14afaf5465f39ca2();
		if (15 == 0)
		{
		}
		goto IL_00e9;
		IL_00e9:
		x43fffa20848957df();
		x6501dee564d48bf5();
	}

	private void x84a7fec9edd8e076()
	{
		VisualStateManager.GoToState((Control)(object)this, IsFocusWithin ? "FocusWithin" : "FocusWithout", false);
	}

	private void x6501dee564d48bf5()
	{
		VisualStateManager.GoToState((Control)(object)this, IsCollapsed ? "Collapsed" : "Normal", false);
	}

	private void x62b92256c16b2c58(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (xbf171097d3c5ce59 != null && SelectedWindow != null)
		{
			Point val = ((UIElement)x728da4ee329fbd25).TransformToVisual((UIElement)(object)this).Transform(new Point(0.0, 0.0));
			Rect placementRectangle = new Rect(val, ((UIElement)x728da4ee329fbd25).RenderSize);
			xbf171097d3c5ce59.OnShowWindowOptions(new ShowWindowOptionsEventArgs(SelectedWindow, (UIElement)(object)this, placementRectangle));
		}
	}

	internal void x43fffa20848957df()
	{
		if (x728da4ee329fbd25 != null)
		{
			if (x7f72cb59f44fe44c == null || !x7f72cb59f44fe44c.ShowWindowOptionsButton)
			{
				((UIElement)x728da4ee329fbd25).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)x728da4ee329fbd25).Visibility = (Visibility)0;
			}
		}
	}

	internal void x02d81966d2640548()
	{
		x14afaf5465f39ca2();
	}

	private void x14afaf5465f39ca2()
	{
		if (x2e60aaa15fd6f539 != null)
		{
			((UIElement)x2e60aaa15fd6f539).Visibility = (Visibility)((SelectedWindow == null || !SelectedWindow.AllowClose) ? 1 : 0);
		}
		if (x5e4848e82798d60b != null)
		{
			((UIElement)x5e4848e82798d60b).Visibility = (Visibility)((SelectedWindow == null || !SelectedWindow.AllowClose) ? 1 : 0);
		}
	}

	internal Thickness xf23ea33e3f122673()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (xdb486b191df25082 != null)
		{
			Point val = ((UIElement)xdb486b191df25082).TransformToVisual((UIElement)(object)this).Transform(new Point(0.0, 0.0));
			return new Thickness(val.X, val.Y, ((FrameworkElement)this).ActualWidth - (val.X + ((FrameworkElement)xdb486b191df25082).ActualWidth), ((FrameworkElement)this).ActualHeight - (val.Y + ((FrameworkElement)xdb486b191df25082).ActualHeight));
		}
		return new Thickness(0.0);
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		ToolWindow toolWindow = default;
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			if (e.NewItems.Count == 0 || e.NewItems.Count > 1)
			{
				throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionOnlyOneAdditionSupported);
			}
			if (e.NewItems[0] is ToolWindow item)
			{
				if (!Windows.Contains(item))
				{
					if (e.NewStartingIndex == 0)
					{
						Windows.Insert(0, item);
						if (2 != 0)
						{
							return;
						}
						goto IL_00b9;
					}
					Windows.Add(item);
					return;
				}
				return;
			}
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionOnlyDockableWindowsAllowed);
		case NotifyCollectionChangedAction.Remove:
			{
				toolWindow = e.OldItems[0] as ToolWindow;
				if (toolWindow == null)
				{
					throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionOnlyDockableWindowsAllowed);
				}
				goto IL_00b9;
			}
			IL_00b9:
			if (Windows.Contains(toolWindow))
			{
				Windows.Remove(toolWindow);
			}
			return;
		}
		Windows.Clear();
		foreach (object item3 in (PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)
		{
			if (item3 is ToolWindow item2)
			{
				Windows.Add(item2);
				continue;
			}
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionOnlyDockableWindowsAllowed);
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		x965926e9df5a3eac();
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		x965926e9df5a3eac();
	}

	public WindowGroup(ToolWindow[] windows)
		: this()
	{
		if (windows != null)
		{
			foreach (ToolWindow item in windows)
			{
				Windows.Add(item);
			}
		}
	}

	private void x2eaab8f8c95b612d()
	{
		if (SelectedWindow == null || SelectedWindow.DockSite == null)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionDockSiteRequired);
		}
		xd679d9fc970c8f10.x68e583994d0940db();
	}

	public void Dock(WindowOpenMethod openMethod)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		x2eaab8f8c95b612d();
		if (SelectedWindow == null || SelectedWindow.DockSituation == DockSituation.Docked)
		{
			return;
		}
		xd679d9fc970c8f10.xaf92e3c82f3efd70(this);
		if (Windows.Count == 1)
		{
			SelectedWindow.Dock(openMethod);
			return;
		}
		x5678bb8d80c0f12e x5678bb8d80c0f12e2 = xd679d9fc970c8f10.x4689c8634e31fc55(SelectedWindow.DockSite, SelectedWindow.Metadata);
		ProportionalPanel.SetWorkingSize((FrameworkElement)(object)this, SelectedWindow.Metadata.xe62a3d24e0fde928.x3a4e0c379519d4a2);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)x5678bb8d80c0f12e2.xd301f1060b3751dc).Items).Insert(x5678bb8d80c0f12e2.xd1bdf42207dd3638, (object)this);
		if (openMethod != WindowOpenMethod.Background)
		{
			SelectedWindow.x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
		}
	}

	private void xea752bcf0552455d(object xe0292b9ed559da7d, KeyEventArgs xfbf34718e704c6bc)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xfbf34718e704c6bc.Key == 3)
		{
			x4031585792030855();
		}
	}

	private void xb99eb3b2923e7af8(object xe0292b9ed559da7d, MouseButtonEventArgs xfbf34718e704c6bc)
	{
		x4031585792030855();
	}

	private void x4031585792030855()
	{
		if (((Selector)x50adae5b8312d3ac).SelectedIndex != -1)
		{
			WindowInformation[] array = (WindowInformation[])((ItemsControl)x50adae5b8312d3ac).ItemsSource;
			ToolWindow window = array[((Selector)x50adae5b8312d3ac).SelectedIndex].Window;
			window.x6d1b64d6c637a91d(x53c0846b47593790: true);
		}
		x8813a4e040fbc3dc.IsOpen = false;
	}

	private void xb00c84258495faf3(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (!xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)x50adae5b8312d3ac) && x8813a4e040fbc3dc != null)
		{
			x8813a4e040fbc3dc.IsOpen = false;
		}
	}

	private void xd0ab6ad7c2f462bc(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (x8813a4e040fbc3dc != null)
		{
			xfc2803fb9c22660e();
			x8813a4e040fbc3dc.IsOpen = true;
			((UIElement)this).UpdateLayout();
			x69127c98e474a82d();
			if (x50adae5b8312d3ac != null)
			{
				ListBox val = x50adae5b8312d3ac;
				Size renderSize = Application.Current.RootVisual.RenderSize;
				((FrameworkElement)val).MaxHeight = renderSize.Height * 0.66;
				_ = ((Selector)x50adae5b8312d3ac).SelectedItem;
				((Control)x50adae5b8312d3ac).Focus();
			}
		}
	}

	private void x69127c98e474a82d()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		if (Application.Current == null || Application.Current.Host == null || Application.Current.Host.Content == null)
		{
			return;
		}
		UIElement child = x8813a4e040fbc3dc.Child;
		FrameworkElement val = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
		if (val == null)
		{
			return;
		}
		double actualWidth = Application.Current.Host.Content.ActualWidth;
		_ = Application.Current.Host.Content.ActualHeight;
		double actualWidth2 = val.ActualWidth;
		_ = val.ActualHeight;
		GeneralTransform val2 = ((UIElement)x8813a4e040fbc3dc).TransformToVisual((UIElement)null);
		MatrixTransform val3 = (MatrixTransform)(object)((val2 is MatrixTransform) ? val2 : null);
		if (val3 != null)
		{
			Matrix matrix = val3.Matrix;
			double offsetX = matrix.OffsetX;
			Matrix matrix2 = val3.Matrix;
			_ = matrix2.OffsetY;
			TranslateTransform val4 = new TranslateTransform();
			if (offsetX + actualWidth2 > actualWidth)
			{
				double x = actualWidth - (offsetX + actualWidth2);
				val4.X = x;
			}
			((UIElement)val).RenderTransform = (Transform)(object)val4;
		}
	}

	private void xfc2803fb9c22660e()
	{
		WindowInformation[] array = new WindowInformation[Windows.Count];
		for (int i = 0; i < Windows.Count; i++)
		{
			array[i] = new WindowInformation(Windows[i]);
		}
		((ItemsControl)x50adae5b8312d3ac).ItemsSource = array;
		((Selector)x50adae5b8312d3ac).SelectedIndex = Windows.IndexOf(SelectedWindow);
	}

	private void x1acec5e73c6a9811()
	{
		if (x9c911703d455884e == xaa3c066bb09ef43f.x58d2ccae3c5cfd08)
		{
			VisualStateManager.GoToState((Control)(object)this, "DocumentWindow", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "ToolWindow", false);
		}
	}

	private void x965926e9df5a3eac()
	{
		IsFocusWithin = xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)this);
	}

	private void x1daccb85306029d1(object xe0292b9ed559da7d, DragDeltaEventArgs xfbf34718e704c6bc)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		ref Point reference = ref x454e10d42c2de915;
		reference.X += xfbf34718e704c6bc.HorizontalChange;
		ref Point reference2 = ref x454e10d42c2de915;
		reference2.Y += xfbf34718e704c6bc.VerticalChange;
		if (!IsCollapsed && (x454e10d42c2de915.X > 4.0 || x454e10d42c2de915.Y > 4.0 || x454e10d42c2de915.X < -4.0 || x454e10d42c2de915.Y < -4.0))
		{
			((UIElement)xe0292b9ed559da7d).ReleaseMouseCapture();
			DockingManager dockingManager = new DockingManager(xbf171097d3c5ce59, this);
			dockingManager.Start();
		}
	}

	private void xd31440b74c6ddcd3(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedWindow != null)
		{
			SelectedWindow.x5b7f6ddd07ded8cd();
		}
		x454e10d42c2de915 = new Point(0.0, 0.0);
	}

	private void x8caa488ce4b4bc33(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		xc963cde607f738d0();
	}

	private void xc963cde607f738d0()
	{
		if (SelectedWindow == null)
		{
			return;
		}
		ToolWindow[] array = new ToolWindow[Windows.Count];
		Windows.CopyTo(array, 0);
		using (new ToolWindow.xd5caeca4b1872a1a(array))
		{
			DockingRules dockingRules = new DockingRules();
			WindowGroup windowGroup = default;
			ToolWindow toolWindow = default;
			if (0 == 0)
			{
				DockingRules[] array2 = new DockingRules[Windows.Count];
				int num = 0;
				while (true)
				{
					if (num >= Windows.Count)
					{
						dockingRules.xd5da23b762ce52a2(array2);
						switch (SelectedWindow.DockSituation)
						{
						default:
							return;
						case DockSituation.Docked:
						case DockSituation.Document:
							if (dockingRules.AllowFloat)
							{
								if (Windows.Count == 1)
								{
									SelectedWindow.Float(WindowOpenMethod.OpenSelectActivate);
								}
								else if (xbf171097d3c5ce59.xaf585445e9d9b68b)
								{
									Float(WindowOpenMethod.OpenSelectActivate);
								}
							}
							return;
						case DockSituation.Floating:
							break;
						}
						if (SelectedWindow.Metadata.LastFixedDockSide == DockSide.Left && dockingRules.AllowDockLeft)
						{
							break;
						}
						if (SelectedWindow.Metadata.LastFixedDockSide != DockSide.Right)
						{
							goto IL_00fc;
						}
					}
					else
					{
						array2[num] = Windows[num].DockingRules;
						if ((uint)num <= uint.MaxValue)
						{
							num++;
							continue;
						}
					}
					if (dockingRules.AllowDockRight)
					{
						break;
					}
					goto IL_00fc;
					IL_00fc:
					if ((SelectedWindow.Metadata.LastFixedDockSide == DockSide.Top && dockingRules.AllowDockTop) || (SelectedWindow.Metadata.LastFixedDockSide == DockSide.Bottom && dockingRules.AllowDockBottom))
					{
						break;
					}
					return;
				}
				windowGroup = this;
				toolWindow = ((Windows.Count == 1) ? Windows[0] : null);
			}
			Dock(WindowOpenMethod.OpenSelectActivate);
			if (toolWindow != null)
			{
				windowGroup = toolWindow.WindowGroup;
			}
			windowGroup.x408b3b58cf2ac7a9();
		}
	}

	public void Float(WindowOpenMethod openMethod)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		x2eaab8f8c95b612d();
		Float(new Rect(SelectedWindow.x426fa2930933c25f(), SelectedWindow.FloatingSize), openMethod);
	}

	public void Float(Rect bounds, WindowOpenMethod openMethod)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		x2eaab8f8c95b612d();
		if (SelectedWindow.DockSituation != DockSituation.Floating)
		{
			xd679d9fc970c8f10.xaf92e3c82f3efd70(this);
			xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = SelectedWindow.DockSite.x1cf0cbcfb39231a7(Guid.NewGuid());
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)xa8c6fcd34ae0e2fe2.x3b0ca20fdaf55c00).Items).Add((object)this);
			xa8c6fcd34ae0e2fe2.x12992900724b93dc = new Point(bounds.X, bounds.Y);
			xa8c6fcd34ae0e2fe2.xb1090c5821a633b5 = new Size(bounds.Width, bounds.Height);
			xa8c6fcd34ae0e2fe2.Show();
			((UIElement)xbf171097d3c5ce59).UpdateLayout();
			if (openMethod != WindowOpenMethod.Background)
			{
				SelectedWindow.x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
			}
		}
	}

	public void SplitForElement(FrameworkElement element, DockSide side)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			if (4u != 0)
			{
				throw new ArgumentNullException("element");
			}
			goto IL_000a;
		}
		SplitContainer splitContainer = ((FrameworkElement)this).Parent as SplitContainer;
		if (splitContainer == null)
		{
			return;
		}
		int num = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).IndexOf((object)this);
		SplitContainer splitContainer2 = default;
		int num2 = default;
		if ((side != DockSide.Top && side != DockSide.Bottom) || (int)splitContainer.CalculateSplitterOrientation() != 1)
		{
			if ((side != DockSide.Left && side != DockSide.Right) || (int)splitContainer.CalculateSplitterOrientation() != 0)
			{
				splitContainer2 = new SplitContainer();
				ProportionalPanel.SetWorkingSize((FrameworkElement)(object)splitContainer2, ProportionalPanel.GetWorkingSize((FrameworkElement)(object)this));
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Remove((object)this);
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Insert(num, (object)splitContainer2);
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer2).Items).Add((object)this);
				if (side != DockSide.Right)
				{
					if (false)
					{
						return;
					}
					goto IL_000a;
				}
				goto IL_0011;
			}
			if ((uint)(num - num2) > uint.MaxValue)
			{
				goto IL_000e;
			}
		}
		if (side == DockSide.Right || side == DockSide.Bottom)
		{
			num++;
		}
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Insert(num, (object)element);
		return;
		IL_0011:
		int num3 = 1;
		goto IL_0012;
		IL_000e:
		num3 = 0;
		goto IL_0012;
		IL_0012:
		num2 = num3;
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer2).Items).Insert(num2, (object)element);
		((UIElement)splitContainer).InvalidateMeasure();
		((UIElement)splitContainer).UpdateLayout();
		return;
		IL_000a:
		if (side != DockSide.Bottom)
		{
			goto IL_000e;
		}
		goto IL_0011;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if (e.Handled)
		{
			return;
		}
		if ((int)e.Key == 11 && (((int)Keyboard.Modifiers) & 2) == 2)
		{
			if (SelectedWindow != null)
			{
				SelectedWindow = Windows[Math.Min(Windows.IndexOf(SelectedWindow) + 1, Windows.Count - 1)];
				((UIElement)this).UpdateLayout();
				SelectedWindow.x5b7f6ddd07ded8cd();
			}
			e.Handled = true;
		}
		if ((int)e.Key == 10 && (((int)Keyboard.Modifiers) & 2) == 2)
		{
			if (SelectedWindow != null)
			{
				SelectedWindow = Windows[Math.Max(Windows.IndexOf(SelectedWindow) - 1, 0)];
				((UIElement)this).UpdateLayout();
				SelectedWindow.x5b7f6ddd07ded8cd();
			}
			e.Handled = true;
		}
	}

	private void x77b6a2fc27dd1161()
	{
		if (!IsPinned && Tray != null)
		{
			x48018139f5f30cd1 = Tray.xa80062fda80ae044(this);
			x1f05ed3568006032 = Tray;
			IsCollapsed = true;
		}
		else
		{
			x48018139f5f30cd1 = (Panel)(object)xe5ac419a441dc0eb;
			x1f05ed3568006032 = null;
			IsCollapsed = false;
		}
	}

	private void xa20d6fc7437a1a99(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (xbf171097d3c5ce59 == null)
		{
			return;
		}
		if (IsPinned)
		{
			xbf171097d3c5ce59.xe2e4b22571e0e95b();
		}
		IsPinned = !IsPinned;
		if (IsCollapsed)
		{
			Tray.xfdcb6ed179ea138f(this);
		}
		if (!IsCollapsed)
		{
			((UIElement)this).UpdateLayout();
			x408b3b58cf2ac7a9();
			if (SelectedWindow != null)
			{
				SelectedWindow.x5b7f6ddd07ded8cd();
			}
		}
	}

	internal void x408b3b58cf2ac7a9()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		Storyboard val = new Storyboard();
		DoubleAnimation val2 = new DoubleAnimation();
		val2.From = 0.0;
		val2.To = 1.0;
		((Timeline)val2).Duration = new Duration(TimeSpan.FromMilliseconds(250.0));
		Storyboard.SetTarget((Timeline)(object)val2, (DependencyObject)(object)this);
		Storyboard.SetTargetProperty((Timeline)(object)val2, new PropertyPath(UIElement.OpacityProperty));
		((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val2);
		val.Begin();
	}

	private void x2d69679d5d0c03de(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (SelectedWindow != null)
		{
			SelectedWindow.Close();
		}
	}

	private void x26b3145e5d93cf57(ToolWindow x76b3d9d2638e5ecd, int xc0c4c459c6ccbd00)
	{
		if (x48018139f5f30cd1 != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children).Insert(xc0c4c459c6ccbd00, (UIElement)(object)x76b3d9d2638e5ecd.x52cffb079963bcb2);
			x96cf6257c030373c();
		}
	}

	private int x722c4b593635a426(ToolWindow x76b3d9d2638e5ecd)
	{
		if (x48018139f5f30cd1 != null)
		{
			int result = ((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children).IndexOf((UIElement)(object)x76b3d9d2638e5ecd.x52cffb079963bcb2);
			((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children).Remove((UIElement)(object)x76b3d9d2638e5ecd.x52cffb079963bcb2);
			x96cf6257c030373c();
			return result;
		}
		return -1;
	}

	private void x96cf6257c030373c()
	{
		if (x48018139f5f30cd1 == null || ((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children).Count != ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count)
		{
			return;
		}
		for (int i = 0; i < Windows.Count; i++)
		{
			if (Windows[i] != SelectedWindow)
			{
				Canvas.SetZIndex(((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children)[i], Windows.Count - i);
			}
		}
		if (SelectedWindow != null && SelectedWindow.x52cffb079963bcb2 != null)
		{
			Canvas.SetZIndex((UIElement)(object)SelectedWindow.x52cffb079963bcb2, Windows.Count + 1);
		}
	}

	private void x37dfe84b9c44816b()
	{
		if (xdb486b191df25082 != null)
		{
			xdb486b191df25082.Content = SelectedWindow;
		}
	}

	internal void xf9bc5c58ec5246ce()
	{
		if (IsCollapsed)
		{
			ShowTabs = false;
		}
		else if (xbf171097d3c5ce59 == null || xbf171097d3c5ce59.ShowWindowGroupTabs == ShowWindowGroupTabs.Always || x9c911703d455884e == xaa3c066bb09ef43f.x58d2ccae3c5cfd08)
		{
			ShowTabs = true;
		}
		else
		{
			ShowTabs = Windows.Count > 1;
		}
	}

	private void xb3b617aa96e80e9e()
	{
		if (ShowTitlebar)
		{
			VisualStateManager.GoToState((Control)(object)this, "TitlebarShowing", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "TitlebarHidden", false);
		}
	}

	private void x32e0a8d46a494fbf()
	{
		if (x14fde03960ea28bd != null)
		{
			if (x1b56c857c3170f99)
			{
				x14fde03960ea28bd.HorizontalScrollBarVisibility = (ScrollBarVisibility)2;
			}
			else
			{
				x14fde03960ea28bd.HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
			}
		}
	}

	private void xeb5192942c5815f5()
	{
		if (x9d93df28f9fcdf95 != null)
		{
			x9d93df28f9fcdf95.Visibility = (!ShowTabs ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void x94a037e54c82257b(EventArgs xfbf34718e704c6bc)
	{
		if (xf5f5540058506dfb != null)
		{
			xf5f5540058506dfb(this, xfbf34718e704c6bc);
		}
	}

	internal void x3f01b04c1d421427()
	{
		Title = ((SelectedWindow != null) ? SelectedWindow.Title : string.Empty);
		if (((FrameworkElement)this).Parent is SplitContainer splitContainer && ((FrameworkElement)splitContainer).Parent is xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2)
		{
			xa8c6fcd34ae0e2fe2.x3f01b04c1d421427();
		}
	}

	public void TriggerCollapse(bool animate)
	{
		if (Tray != null)
		{
			Tray.xbaed780003e504cf(!animate);
		}
	}

	private static void xe2b0c718851d0e9d(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowGroup windowGroup = (WindowGroup)(object)x4bbc2c453c470189;
		windowGroup.xb3b617aa96e80e9e();
	}

	private static void x9134d08cfdd08449(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowGroup windowGroup = (WindowGroup)(object)x4bbc2c453c470189;
		windowGroup.xf9bc5c58ec5246ce();
		if (((FrameworkElement)windowGroup).Parent is SplitContainer splitContainer)
		{
			splitContainer.x51ab7a76f11d5437();
		}
		windowGroup.x6501dee564d48bf5();
		foreach (ToolWindow window in windowGroup.Windows)
		{
			if (window.x52cffb079963bcb2 != null)
			{
				window.x52cffb079963bcb2.SetLocationVisualState();
			}
		}
		foreach (ToolWindow window2 in windowGroup.Windows)
		{
			window2.OnDockSituationChanged(EventArgs.Empty);
		}
	}

	internal void xb66903940c6487a2(ToolWindow x76b3d9d2638e5ecd, bool x53c0846b47593790)
	{
		if (Tray != null)
		{
			Tray.x14a318f01ef2c711(x76b3d9d2638e5ecd, x53c0846b47593790);
		}
	}

	private static void xf4e53e6551b4a51e(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowGroup windowGroup = (WindowGroup)(object)x4bbc2c453c470189;
		windowGroup.xeb5192942c5815f5();
	}

	public static bool GetIsSelected(ToolWindow element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (bool)((DependencyObject)element).GetValue(IsSelectedProperty);
	}

	private static void xc79019c59e21e79d(ToolWindow x4bbc2c453c470189, bool xbcea506a33cf9111)
	{
		if (x4bbc2c453c470189 == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)x4bbc2c453c470189).SetValue(IsSelectedProperty, (object)xbcea506a33cf9111);
	}

	private static void x94a037e54c82257b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowGroup windowGroup = (WindowGroup)(object)x4bbc2c453c470189;
		ToolWindow toolWindow = (ToolWindow)xfbf34718e704c6bc.OldValue;
		ToolWindow toolWindow2 = (ToolWindow)xfbf34718e704c6bc.NewValue;
		if (toolWindow != null)
		{
			xc79019c59e21e79d(toolWindow, xbcea506a33cf9111: false);
			toolWindow.x52cffb079963bcb2.IsSelected = false;
		}
		if (toolWindow2 != null)
		{
			xc79019c59e21e79d(toolWindow2, xbcea506a33cf9111: true);
			toolWindow2.x52cffb079963bcb2.IsSelected = true;
		}
		windowGroup.x96cf6257c030373c();
		windowGroup.x37dfe84b9c44816b();
		windowGroup.x3f01b04c1d421427();
		windowGroup.x14afaf5465f39ca2();
		windowGroup.x94a037e54c82257b(EventArgs.Empty);
	}

	private static void x1eeb41923564a127(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowGroup windowGroup = (WindowGroup)(object)x4bbc2c453c470189;
		DependencyObject parent = ((FrameworkElement)windowGroup).Parent;
		FrameworkElement val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		if (val != null)
		{
			((UIElement)val).InvalidateMeasure();
		}
		windowGroup.x77b6a2fc27dd1161();
	}

	private static void x6723505c5d17a271(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		WindowGroup windowGroup = (WindowGroup)(object)x4bbc2c453c470189;
		ProportionalPanel.SetWorkingSize((FrameworkElement)(object)windowGroup, windowGroup.WorkingSize);
	}

	private void xef854314d6c789c8()
	{
		Panel val = x48018139f5f30cd1;
		x48018139f5f30cd1 = null;
		foreach (ToolWindow window in Windows)
		{
			x22fe4bdd07ca017b(window);
		}
		x48018139f5f30cd1 = val;
	}

	private void x22fe4bdd07ca017b(ToolWindow x76b3d9d2638e5ecd)
	{
		x76b3d9d2638e5ecd.x52cffb079963bcb2 = ((x9c911703d455884e == xaa3c066bb09ef43f.x58d2ccae3c5cfd08) ? ((WindowTab)new DocumentWindowTab(x76b3d9d2638e5ecd)) : ((WindowTab)new ToolWindowTab(x76b3d9d2638e5ecd)));
		if (SelectedWindow == x76b3d9d2638e5ecd)
		{
			x76b3d9d2638e5ecd.x52cffb079963bcb2.IsSelected = true;
		}
	}

	internal void x0677da706f928f90(int xc0c4c459c6ccbd00, ToolWindow xccb63ca5f63dc470)
	{
		x22fe4bdd07ca017b(xccb63ca5f63dc470);
		xccb63ca5f63dc470.WindowGroup = this;
		x26b3145e5d93cf57(xccb63ca5f63dc470, xc0c4c459c6ccbd00);
		if (SelectedWindow == null)
		{
			SelectedWindow = xccb63ca5f63dc470;
		}
		x939b53621784eef4(xccb63ca5f63dc470);
		xf9bc5c58ec5246ce();
	}

	internal void x08de27cd9c45cdac(ToolWindow xccb63ca5f63dc470)
	{
		xccb63ca5f63dc470.x91d006a8299d7934(null, xaa3c066bb09ef43f.x4d0b9d4447ba7566);
		x722c4b593635a426(xccb63ca5f63dc470);
		if (SelectedWindow != null && !Windows.Contains(SelectedWindow))
		{
			if (Windows.Count != 0)
			{
				SelectedWindow = Windows[0];
			}
			else
			{
				SelectedWindow = null;
			}
		}
		xccb63ca5f63dc470.WindowGroup = null;
		xf9bc5c58ec5246ce();
		xccb63ca5f63dc470.x52cffb079963bcb2 = null;
	}

	internal void x91d006a8299d7934(DockSite x7f72cb59f44fe44c, xaa3c066bb09ef43f x9c911703d455884e, UnpinnedTray xc52e01d3c7c64b75)
	{
		xbf171097d3c5ce59 = x7f72cb59f44fe44c;
		xaa3c066bb09ef43f = x9c911703d455884e;
		Tray = xc52e01d3c7c64b75;
		x939b53621784eef4();
	}

	private void x939b53621784eef4()
	{
		foreach (ToolWindow window in Windows)
		{
			x939b53621784eef4(window);
		}
	}

	private void x939b53621784eef4(ToolWindow x76b3d9d2638e5ecd)
	{
		x76b3d9d2638e5ecd.x91d006a8299d7934(x7f72cb59f44fe44c, x9c911703d455884e);
	}

	internal bool xbbcc37c87e05da77(x49f2d44527a78c38 xfbf34718e704c6bc)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (xa6aea6a8cfbf17d5 != null)
		{
			Size renderSize = ((UIElement)xa6aea6a8cfbf17d5).RenderSize;
			double width = renderSize.Width;
			Size renderSize2 = ((UIElement)xa6aea6a8cfbf17d5).RenderSize;
			Rect val = new Rect(0.0, 0.0, width, renderSize2.Height);
			return val.Contains(xfbf34718e704c6bc.GetPosition((UIElement)(object)xa6aea6a8cfbf17d5));
		}
		return false;
	}

	internal bool xec3c1f05c8eaa0ba()
	{
		foreach (ToolWindow window in Windows)
		{
			if (!window.DockingRules.AllowMerge)
			{
				return false;
			}
		}
		return true;
	}

	internal int x32cbe9ad3cb9d485(x49f2d44527a78c38 xfbf34718e704c6bc)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		Orientation val;
		Point position;
		int num;
		if (x48018139f5f30cd1 != null)
		{
			if (false)
			{
				goto IL_0011;
			}
			if (VisualTreeHelper.GetParent((DependencyObject)(object)x48018139f5f30cd1) != null)
			{
				val = (Orientation)1;
				if (x48018139f5f30cd1 is StackPanel)
				{
					val = ((StackPanel)x48018139f5f30cd1).Orientation;
				}
				else if (x48018139f5f30cd1 is WindowTabPanel)
				{
					val = ((WindowTabPanel)(object)x48018139f5f30cd1).Orientation;
				}
				position = xfbf34718e704c6bc.GetPosition((UIElement)(object)x48018139f5f30cd1);
				Size renderSize = ((UIElement)x48018139f5f30cd1).RenderSize;
				double width = renderSize.Width;
				Size renderSize2 = ((UIElement)x48018139f5f30cd1).RenderSize;
				Rect val2 = new Rect(0.0, 0.0, width, renderSize2.Height);
				if (val2.Contains(position))
				{
					num = 0;
					goto IL_016c;
				}
				goto IL_0257;
			}
		}
		return -1;
		IL_0011:
		GeneralTransform val4;
		Point val3 = val4.Transform(new Point(0.0, 0.0));
		double x = val3.X;
		double y = val3.Y;
		Size renderSize3 = ((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children)[num].RenderSize;
		double width2 = renderSize3.Width;
		Size renderSize4 = ((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children)[num].RenderSize;
		Rect val5 = new Rect(x, y, width2, renderSize4.Height);
		if ((int)val == 1)
		{
			if (position.X >= val5.Left && position.X < val5.Left + val5.Width / 2.0)
			{
				return num;
			}
			if (position.X >= val5.Left + val5.Width / 2.0 && position.X < val5.Right)
			{
				return num + 1;
			}
		}
		else
		{
			if (position.Y >= val5.Top && position.Y < val5.Top + val5.Height / 2.0)
			{
				return num;
			}
			if (position.Y >= val5.Top + val5.Height / 2.0 && position.Y < val5.Bottom)
			{
				return num + 1;
			}
		}
		num++;
		if (4 != 0)
		{
			goto IL_016c;
		}
		goto IL_0235;
		IL_0235:
		val4 = ((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children)[num].TransformToVisual((UIElement)(object)x48018139f5f30cd1);
		goto IL_0011;
		IL_016c:
		if (num < ((PresentationFrameworkCollection<UIElement>)(object)x48018139f5f30cd1.Children).Count)
		{
			goto IL_0235;
		}
		goto IL_0257;
		IL_0257:
		return -1;
	}
}
