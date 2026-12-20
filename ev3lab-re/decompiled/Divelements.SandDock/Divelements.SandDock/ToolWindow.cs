using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandDock.Automation;
using Divelements.SandDock.Primitives;
using Divelements.SandDock.Properties;

namespace Divelements.SandDock;

public class ToolWindow : ContentControl
{
	internal class xd5caeca4b1872a1a : IDisposable
	{
		private ToolWindow[] x8fb2a5bf0df0416f;

		private xd5caeca4b1872a1a[] x78a7c91caba5e8ea;

		private ToolWindow x76b3d9d2638e5ecd;

		private DockSituation x87589c458b971e6c;

		private DockSide x76b5441db9f23c09;

		private Guid x1c14b1e6c9fec630 = Guid.Empty;

		public xd5caeca4b1872a1a(ToolWindow window)
		{
			x76b3d9d2638e5ecd = window;
			window.xdbd2ef59366f91df++;
			x87589c458b971e6c = window.DockSituation;
			x76b5441db9f23c09 = window.Metadata.LastFixedDockSide;
			if (window.WindowGroup != null)
			{
				x1c14b1e6c9fec630 = window.WindowGroup.x0217cda8370c1f17;
			}
		}

		public xd5caeca4b1872a1a(ToolWindow[] windows)
		{
			x8fb2a5bf0df0416f = windows;
			x78a7c91caba5e8ea = new xd5caeca4b1872a1a[windows.Length];
			for (int i = 0; i < windows.Length; i++)
			{
				x78a7c91caba5e8ea[i] = new xd5caeca4b1872a1a(windows[i]);
			}
		}

		public void Dispose()
		{
			if (x78a7c91caba5e8ea != null)
			{
				for (int i = 0; i < x78a7c91caba5e8ea.Length; i++)
				{
					x78a7c91caba5e8ea[i].Dispose();
				}
				return;
			}
			x76b3d9d2638e5ecd.xdbd2ef59366f91df--;
			if (x76b3d9d2638e5ecd.xdbd2ef59366f91df == 0)
			{
				if (x76b3d9d2638e5ecd.DockSituation != x87589c458b971e6c || (x76b3d9d2638e5ecd.DockSituation == DockSituation.Docked && x76b3d9d2638e5ecd.Metadata.LastFixedDockSide != x76b5441db9f23c09) || (x76b3d9d2638e5ecd.DockSituation == DockSituation.Docked && x76b3d9d2638e5ecd.WindowGroup != null && x1c14b1e6c9fec630 != Guid.Empty && x76b3d9d2638e5ecd.WindowGroup.x0217cda8370c1f17 != x1c14b1e6c9fec630))
				{
					x76b3d9d2638e5ecd.OnDockSituationChanged(EventArgs.Empty);
				}
				if (x76b3d9d2638e5ecd.DockSituation == DockSituation.None && x76b3d9d2638e5ecd.DockSite != null && x76b3d9d2638e5ecd.DockSite.LastActiveWindow == x76b3d9d2638e5ecd)
				{
					x76b3d9d2638e5ecd.DockSite.xeb53a27ff96ae489();
				}
			}
		}
	}

	internal const double x970b7284df976757 = 225.0;

	public static readonly DependencyProperty TitleProperty;

	public static readonly DependencyProperty TabTextProperty;

	public static readonly DependencyProperty PopupSizeProperty;

	public static readonly DependencyProperty DockSituationProperty;

	public static readonly DependencyProperty DockingRulesProperty;

	public static readonly DependencyProperty FloatingLocationProperty;

	public static readonly DependencyProperty FloatingSizeProperty;

	public static readonly DependencyProperty TabImageProperty;

	public static readonly DependencyProperty TabToolTipProperty;

	private EventHandler<CancelEventArgs> xb451d7f50d849473;

	private EventHandler x289bf94a509dd84c;

	private EventHandler x8e01005e38b88f59;

	private WindowGroup x2df2648551d39285;

	private DockSite x7f72cb59f44fe44c;

	private WindowMetaData x3e8ea862f19f49ea;

	private bool x6b4f74297b5f1df7;

	private bool xc8eedd8a6b0b8f11 = true;

	private WindowTab x067d6ddeefb41622;

	private int xdbd2ef59366f91df;

	private WindowCloseMethod x4fc1be9cef6eaa93;

	[Category("Docking")]
	public Size FloatingSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(FloatingSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(FloatingSizeProperty, (object)value);
		}
	}

	[Category("Docking")]
	public Nullable<Point> FloatingLocation
	{
		get
		{
			return (Nullable<Point>)((DependencyObject)this).GetValue(FloatingLocationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FloatingLocationProperty, (object)value);
		}
	}

	internal WindowTab x52cffb079963bcb2
	{
		get
		{
			return x067d6ddeefb41622;
		}
		set
		{
			if (value != x067d6ddeefb41622)
			{
				if (x067d6ddeefb41622 != null)
				{
					x067d6ddeefb41622.Window = null;
				}
				x067d6ddeefb41622 = value;
				if (x067d6ddeefb41622 != null)
				{
					x067d6ddeefb41622.Window = this;
					x1ebfeb6837b2dc3f();
				}
			}
		}
	}

	[Category("Common")]
	public ImageSource TabImage
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(TabImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TabImageProperty, (object)value);
		}
	}

	public WindowCloseMethod CloseMethod
	{
		get
		{
			return x4fc1be9cef6eaa93;
		}
		set
		{
			x4fc1be9cef6eaa93 = value;
		}
	}

	[Category("Docking")]
	public DockingRules DockingRules
	{
		get
		{
			return (DockingRules)((DependencyObject)this).GetValue(DockingRulesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DockingRulesProperty, (object)value);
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
				if (x52cffb079963bcb2 != null)
				{
					x52cffb079963bcb2.SetCommonVisualState();
				}
			}
		}
	}

	[Category("Common")]
	public bool AllowClose
	{
		get
		{
			return xc8eedd8a6b0b8f11;
		}
		set
		{
			if (value != xc8eedd8a6b0b8f11)
			{
				xc8eedd8a6b0b8f11 = value;
				x1ebfeb6837b2dc3f();
				if (WindowGroup != null)
				{
					WindowGroup.x02d81966d2640548();
				}
			}
		}
	}

	[Category("Docking")]
	public bool IsPinned
	{
		get
		{
			if (WindowGroup != null)
			{
				return WindowGroup.IsPinned;
			}
			return true;
		}
		set
		{
			if (WindowGroup != null)
			{
				WindowGroup.IsPinned = value;
			}
		}
	}

	public DockSituation DockSituation
	{
		get
		{
			return (DockSituation)((DependencyObject)this).GetValue(DockSituationProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(DockSituationProperty, (object)value);
		}
	}

	public WindowMetaData Metadata => x3e8ea862f19f49ea;

	public DockSite DockSite
	{
		get
		{
			return x7f72cb59f44fe44c;
		}
		set
		{
			if (value != x7f72cb59f44fe44c)
			{
				if (x7f72cb59f44fe44c != null)
				{
					x7f72cb59f44fe44c.x08953d02e400d049(this);
				}
				x7f72cb59f44fe44c = value;
				if (x7f72cb59f44fe44c != null)
				{
					x7f72cb59f44fe44c.x310d7fc379b7ddb6(this);
				}
			}
		}
	}

	public WindowGroup WindowGroup
	{
		get
		{
			return x2df2648551d39285;
		}
		internal set
		{
			x2df2648551d39285 = value;
		}
	}

	[Category("Common")]
	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TitleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

	public object TabToolTip
	{
		get
		{
			return ((DependencyObject)this).GetValue(TabToolTipProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TabToolTipProperty, value);
		}
	}

	public string TabText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TabTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TabTextProperty, (object)value);
		}
	}

	[Category("Docking")]
	public double PopupSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PopupSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PopupSizeProperty, (object)value);
		}
	}

	public event EventHandler<CancelEventArgs> Closing
	{
		add
		{
			EventHandler<CancelEventArgs> eventHandler = xb451d7f50d849473;
			EventHandler<CancelEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CancelEventArgs> value2 = (EventHandler<CancelEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xb451d7f50d849473, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<CancelEventArgs> eventHandler = xb451d7f50d849473;
			EventHandler<CancelEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CancelEventArgs> value2 = (EventHandler<CancelEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xb451d7f50d849473, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler Closed
	{
		add
		{
			EventHandler eventHandler = x289bf94a509dd84c;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x289bf94a509dd84c, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = x289bf94a509dd84c;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x289bf94a509dd84c, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler DockSituationChanged
	{
		add
		{
			EventHandler eventHandler = x8e01005e38b88f59;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x8e01005e38b88f59, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = x8e01005e38b88f59;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x8e01005e38b88f59, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static ToolWindow()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected Obj, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected Obj, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected Obj, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(ToolWindow), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x57174c3095f3278e));
		TabTextProperty = DependencyProperty.Register("TabText", typeof(string), typeof(ToolWindow), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)xbc222bbc1878bbb9));
		PopupSizeProperty = DependencyProperty.Register("PopupSize", typeof(double), typeof(ToolWindow), new PropertyMetadata((object)225.0, (PropertyChangedCallback)xbf5e01c197cad2d5));
		DockSituationProperty = DependencyProperty.Register("DockSituation", typeof(DockSituation), typeof(ToolWindow), new PropertyMetadata((object)DockSituation.None));
		DockingRulesProperty = DependencyProperty.Register("DockingRules", typeof(DockingRules), typeof(ToolWindow), new PropertyMetadata((object)new DockingRules(allowDock: true, allowTab: false, allowFloat: true)));
		FloatingLocationProperty = DependencyProperty.Register("FloatingLocation", typeof(Nullable<Point>), typeof(ToolWindow), new PropertyMetadata((object)null, (PropertyChangedCallback)x8f9c023f49147493));
		FloatingSizeProperty = DependencyProperty.Register("FloatingSize", typeof(Size), typeof(ToolWindow), new PropertyMetadata((object)new Size(182.0, 260.0), (PropertyChangedCallback)xa33a0bc4b1c63e33));
		TabImageProperty = DependencyProperty.Register("TabImage", typeof(ImageSource), typeof(ToolWindow), new PropertyMetadata((object)null, (PropertyChangedCallback)x7fbc0de156b12c0b));
		TabToolTipProperty = DependencyProperty.Register("TabToolTip", typeof(object), typeof(ToolWindow), new PropertyMetadata((object)null, (PropertyChangedCallback)x4bc4140c68c56413));
	}

	public ToolWindow()
	{
		base.DefaultStyleKey = typeof(ToolWindow);
		x3e8ea862f19f49ea = new WindowMetaData();
		Metadata.LastOpenDockSituation = DockSituation.Docked;
		Metadata.LastFixedDockSituation = DockSituation.Docked;
	}

	public ToolWindow(DockSite dockSite, string title)
		: this()
	{
		DockSite = dockSite;
		Title = title;
	}

	public ToolWindow(DockSite dockSite, string title, UIElement content)
		: this(dockSite, title)
	{
		((ContentControl)this).Content = content;
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return (AutomationPeer)(object)new x2ca3405a08f0613c(this);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		x965926e9df5a3eac();
		if (IsFocusWithin)
		{
			x63491667e252563e();
		}
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		x965926e9df5a3eac();
	}

	private void x965926e9df5a3eac()
	{
		IsFocusWithin = xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)this);
	}

	internal void x1ebfeb6837b2dc3f()
	{
		if (x52cffb079963bcb2 != null)
		{
			x52cffb079963bcb2.Text = TabText;
			x52cffb079963bcb2.Image = TabImage;
			x52cffb079963bcb2.AllowClose = AllowClose;
			ToolTipService.SetToolTip((DependencyObject)(object)x52cffb079963bcb2, TabToolTip);
		}
	}

	private static void xa33a0bc4b1c63e33(DependencyObject x73f821c71fe1e676, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		ToolWindow toolWindow = x73f821c71fe1e676 as ToolWindow;
		if (toolWindow.WindowGroup != null)
		{
			xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = xd679d9fc970c8f10.x94eafc5f4a9a0734((FrameworkElement)(object)toolWindow.WindowGroup);
			if (xa8c6fcd34ae0e2fe2 != null)
			{
				xa8c6fcd34ae0e2fe2.xb1090c5821a633b5 = (Size)xfbf34718e704c6bc.NewValue;
			}
		}
	}

	private static void x8f9c023f49147493(DependencyObject x73f821c71fe1e676, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		ToolWindow toolWindow = x73f821c71fe1e676 as ToolWindow;
		Nullable<Point> val = (Nullable<Point>)xfbf34718e704c6bc.NewValue;
		if (val.HasValue && toolWindow.WindowGroup != null)
		{
			xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = xd679d9fc970c8f10.x94eafc5f4a9a0734((FrameworkElement)(object)toolWindow.WindowGroup);
			if (xa8c6fcd34ae0e2fe2 != null)
			{
				xa8c6fcd34ae0e2fe2.x12992900724b93dc = val.Value;
			}
		}
	}

	private static void x7fbc0de156b12c0b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ToolWindow toolWindow = (ToolWindow)(object)x4bbc2c453c470189;
		toolWindow.x1ebfeb6837b2dc3f();
	}

	private static void x57174c3095f3278e(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ToolWindow toolWindow = (ToolWindow)(object)x4bbc2c453c470189;
		string text = (string)xfbf34718e704c6bc.OldValue;
		_ = (string)xfbf34718e704c6bc.NewValue;
		if (toolWindow.TabText == null || toolWindow.TabText.Length == 0 || toolWindow.TabText == text)
		{
			toolWindow.TabText = (string)xfbf34718e704c6bc.NewValue;
		}
		if (toolWindow.WindowGroup != null && toolWindow.WindowGroup.SelectedWindow == toolWindow)
		{
			toolWindow.WindowGroup.x3f01b04c1d421427();
		}
	}

	private static void x4bc4140c68c56413(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ToolWindow toolWindow = (ToolWindow)(object)x4bbc2c453c470189;
		toolWindow.x1ebfeb6837b2dc3f();
	}

	private static void xbc222bbc1878bbb9(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ToolWindow toolWindow = (ToolWindow)(object)x4bbc2c453c470189;
		toolWindow.x1ebfeb6837b2dc3f();
	}

	private static void xbf5e01c197cad2d5(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ToolWindow toolWindow = (ToolWindow)(object)x4bbc2c453c470189;
		if (toolWindow.WindowGroup != null && toolWindow.WindowGroup.IsCollapsed && xd679d9fc970c8f10.x3081a866ac071295((UIElement)(object)toolWindow.WindowGroup, typeof(PopupWindowHost)) is PopupWindowHost popupWindowHost)
		{
			((UIElement)popupWindowHost).InvalidateMeasure();
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if (!e.Handled && (int)e.Key == 8 && (DockSituation == DockSituation.Docked || DockSituation == DockSituation.Floating))
		{
			e.Handled = DockSite.xe2e4b22571e0e95b();
		}
	}

	public bool Close()
	{
		CancelEventArgs e = new CancelEventArgs();
		OnClosing(e);
		if (e.Cancel)
		{
			return false;
		}
		xd679d9fc970c8f10.x8efc33a82e1d8d84(this, x76aa1bcf19e43644: true);
		OnClosed(EventArgs.Empty);
		if (CloseMethod == WindowCloseMethod.Detach && DockSituation == DockSituation.None)
		{
			DockSite = null;
		}
		return true;
	}

	protected virtual void OnClosing(CancelEventArgs e)
	{
		if (xb451d7f50d849473 != null)
		{
			xb451d7f50d849473(this, e);
		}
	}

	protected virtual void OnClosed(EventArgs e)
	{
		if (x289bf94a509dd84c != null)
		{
			x289bf94a509dd84c(this, e);
		}
	}

	private void x2eaab8f8c95b612d()
	{
		if (DockSite == null)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionDockSiteRequired);
		}
		xd679d9fc970c8f10.x68e583994d0940db();
	}

	internal void xc963cde607f738d0()
	{
		using (new xd5caeca4b1872a1a(this))
		{
			switch (DockSituation)
			{
			case DockSituation.Docked:
			case DockSituation.Document:
				if (DockingRules.AllowFloat)
				{
					Float(WindowOpenMethod.OpenSelectActivate);
				}
				break;
			case DockSituation.Floating:
				if (Metadata.LastFixedDockSituation == DockSituation.Docked)
				{
					if ((Metadata.LastFixedDockSide == DockSide.Left && DockingRules.AllowDockLeft) || (Metadata.LastFixedDockSide == DockSide.Right && DockingRules.AllowDockRight) || (Metadata.LastFixedDockSide == DockSide.Top && DockingRules.AllowDockTop) || (Metadata.LastFixedDockSide == DockSide.Bottom && DockingRules.AllowDockBottom))
					{
						Dock(WindowOpenMethod.OpenSelectActivate);
						WindowGroup.x408b3b58cf2ac7a9();
					}
				}
				else if (Metadata.LastFixedDockSituation == DockSituation.Document && DockingRules.AllowTab)
				{
					Document(WindowOpenMethod.OpenSelectActivate);
				}
				break;
			}
		}
	}

	internal Point x426fa2930933c25f()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (FloatingLocation.HasValue)
		{
			return FloatingLocation.Value;
		}
		x2eaab8f8c95b612d();
		GeneralTransform val = ((UIElement)DockSite).TransformToVisual((UIElement)(object)DockSite.FloatingCanvas);
		Size renderSize = ((UIElement)DockSite).RenderSize;
		double num = renderSize.Width / 2.0;
		Size renderSize2 = ((UIElement)DockSite).RenderSize;
		Point val2 = val.Transform(new Point(num, renderSize2.Height / 2.0));
		Point val3 = val2;
		if (DockSituation != DockSituation.None)
		{
			try
			{
				GeneralTransform val4 = ((UIElement)this).TransformToVisual((UIElement)(object)DockSite.FloatingCanvas);
				Size renderSize3 = ((UIElement)this).RenderSize;
				double num2 = renderSize3.Width / 2.0;
				Size renderSize4 = ((UIElement)this).RenderSize;
				val3 = val4.Transform(new Point(num2, renderSize4.Height / 2.0));
			}
			catch
			{
			}
		}
		Point val5 = new Point(val3.X - (val3.X - val2.X) * 0.3, val3.Y - (val3.Y - val2.Y) * 0.3);
		double x = val5.X;
		Size floatingSize = FloatingSize;
		val5.X = x - floatingSize.Width / 2.0;
		double y = val5.Y;
		Size floatingSize2 = FloatingSize;
		val5.Y = y - floatingSize2.Height / 2.0;
		FloatingLocation = val5;
		return val5;
	}

	public void Float(WindowOpenMethod openMethod)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		x2eaab8f8c95b612d();
		if (DockSituation == DockSituation.Floating)
		{
			return;
		}
		using (new xd5caeca4b1872a1a(this))
		{
			Rect val = new Rect(x426fa2930933c25f(), FloatingSize);
			Hide();
			WindowGroup windowGroup = xd679d9fc970c8f10.x759774c9bc2901ef(DockSite, DockSituation.Floating, Metadata.xba74b873ae2f845a);
			if (windowGroup != null)
			{
				windowGroup.Windows.Insert(Math.Min(Metadata.xba74b873ae2f845a.xeb60189193347805, windowGroup.Windows.Count), this);
				if (openMethod != WindowOpenMethod.Background)
				{
					x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
				}
				return;
			}
			xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = DockSite.x9cf2d00b9687c109(Metadata.xe54c39cad89808e2);
			if (xa8c6fcd34ae0e2fe2 == null)
			{
				if (-2 == 0)
				{
					return;
				}
				if (Metadata.xe54c39cad89808e2 == Guid.Empty)
				{
					Metadata.xe54c39cad89808e2 = Guid.NewGuid();
				}
				xa8c6fcd34ae0e2fe2 = DockSite.x1cf0cbcfb39231a7(Metadata.xe54c39cad89808e2);
				if (int.MinValue == 0)
				{
					goto IL_0128;
				}
				xa8c6fcd34ae0e2fe2.x12992900724b93dc = new Point(val.X, val.Y);
				xa8c6fcd34ae0e2fe2.xb1090c5821a633b5 = new Size(val.Width, val.Height);
			}
			x5678bb8d80c0f12e x5678bb8d80c0f12e2 = xd679d9fc970c8f10.x4689c8634e31fc55(xa8c6fcd34ae0e2fe2.x3b0ca20fdaf55c00, Metadata.xba74b873ae2f845a.x61743036ad30763d);
			windowGroup = new WindowGroup(new ToolWindow[1] { this });
			ProportionalPanel.SetWorkingSize((FrameworkElement)(object)windowGroup, Metadata.xba74b873ae2f845a.x3a4e0c379519d4a2);
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)x5678bb8d80c0f12e2.xd301f1060b3751dc).Items).Insert(x5678bb8d80c0f12e2.xd1bdf42207dd3638, (object)windowGroup);
			if (!xa8c6fcd34ae0e2fe2.IsOpen)
			{
				xa8c6fcd34ae0e2fe2.Show();
			}
			((UIElement)DockSite.FloatingCanvas).UpdateLayout();
			goto IL_0128;
			IL_0128:
			if (openMethod != WindowOpenMethod.Background)
			{
				x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
			}
		}
	}

	public void Hide()
	{
		xd679d9fc970c8f10.x8efc33a82e1d8d84(this);
	}

	public void OpenBeside(WindowOpenMethod openMethod, ToolWindow existingWindow, DockSide side)
	{
		if (existingWindow == null)
		{
			throw new ArgumentNullException();
		}
		if (existingWindow != this)
		{
			if (existingWindow.DockSituation == DockSituation.None)
			{
				throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionWindowNotOpen);
			}
			Hide();
			existingWindow.WindowGroup.SplitForElement((FrameworkElement)(object)new WindowGroup(new ToolWindow[1] { this }), side);
			if (openMethod != WindowOpenMethod.Background)
			{
				x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
			}
		}
	}

	public void OpenWith(WindowOpenMethod openMethod, ToolWindow existingWindow)
	{
		if (existingWindow == null)
		{
			throw new ArgumentNullException();
		}
		if (existingWindow != this)
		{
			if (existingWindow.DockSituation == DockSituation.None)
			{
				throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionWindowNotOpen);
			}
			Hide();
			existingWindow.WindowGroup.Windows.Add(this);
			if (openMethod != WindowOpenMethod.Background)
			{
				x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
			}
		}
	}

	public bool Open()
	{
		return Open(WindowOpenMethod.OpenSelectActivate);
	}

	public bool Open(WindowOpenMethod openMethod)
	{
		x2eaab8f8c95b612d();
		bool result = true;
		if (DockSituation == DockSituation.None)
		{
			switch (Metadata.LastOpenDockSituation)
			{
			case DockSituation.Floating:
				Float(openMethod);
				return true;
			case DockSituation.Document:
				Document(openMethod);
				return true;
			case DockSituation.Docked:
				Dock(openMethod);
				return true;
			}
		}
		if (openMethod != WindowOpenMethod.Background)
		{
			x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
		}
		return result;
	}

	public void Dock(WindowOpenMethod openMethod, DockSide side)
	{
		x2eaab8f8c95b612d();
		if (DockSituation != DockSituation.Docked || Metadata.LastFixedDockSide != side)
		{
			xd679d9fc970c8f10.x8efc33a82e1d8d84(this);
			Metadata.LastFixedDockSide = side;
			Metadata.xe62a3d24e0fde928.x1acd7f00f3ce8dea = Guid.Empty;
			Metadata.xe62a3d24e0fde928.x61743036ad30763d = new int[0];
			Dock(openMethod);
		}
	}

	public void Dock(WindowOpenMethod openMethod)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		x2eaab8f8c95b612d();
		if (DockSituation == DockSituation.Docked)
		{
			return;
		}
		xd679d9fc970c8f10.x8efc33a82e1d8d84(this);
		WindowGroup windowGroup = xd679d9fc970c8f10.x759774c9bc2901ef(DockSite, DockSituation.Docked, Metadata.xe62a3d24e0fde928);
		if (windowGroup != null)
		{
			windowGroup.Windows.Insert(Math.Min(Metadata.xe62a3d24e0fde928.xeb60189193347805, windowGroup.Windows.Count), this);
			if (openMethod != WindowOpenMethod.Background)
			{
				x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
			}
			return;
		}
		x5678bb8d80c0f12e x5678bb8d80c0f12e2 = xd679d9fc970c8f10.x4689c8634e31fc55(DockSite, Metadata);
		windowGroup = new WindowGroup(new ToolWindow[1] { this });
		if (Metadata.xe62a3d24e0fde928.x1acd7f00f3ce8dea == Guid.Empty)
		{
			Metadata.xe62a3d24e0fde928.x1acd7f00f3ce8dea = Guid.NewGuid();
		}
		windowGroup.x0217cda8370c1f17 = Metadata.xe62a3d24e0fde928.x1acd7f00f3ce8dea;
		ProportionalPanel.SetWorkingSize((FrameworkElement)(object)windowGroup, Metadata.xe62a3d24e0fde928.x3a4e0c379519d4a2);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)x5678bb8d80c0f12e2.xd301f1060b3751dc).Items).Insert(x5678bb8d80c0f12e2.xd1bdf42207dd3638, (object)windowGroup);
		((UIElement)DockSite).UpdateLayout();
		if (openMethod != WindowOpenMethod.Background)
		{
			x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
		}
	}

	public void Document(WindowOpenMethod openMethod)
	{
		x2eaab8f8c95b612d();
		if (DockSite.DocumentContainer == null)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionDocumentContainerRequired);
		}
		if (DockSituation == DockSituation.Document)
		{
			return;
		}
		xd679d9fc970c8f10.x8efc33a82e1d8d84(this);
		WindowGroup windowGroup = xd679d9fc970c8f10.x759774c9bc2901ef(DockSite, DockSituation.Document, Metadata.x25e1dbd0e63329bf);
		if (windowGroup != null)
		{
			windowGroup.Windows.Insert(Math.Min(Metadata.x25e1dbd0e63329bf.xeb60189193347805, windowGroup.Windows.Count), this);
			if (openMethod != WindowOpenMethod.Background)
			{
				x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
			}
			return;
		}
		WindowGroup[] array = xd679d9fc970c8f10.x386f01b6cc4bfd98(DockSite.DocumentContainer);
		windowGroup = ((array.Length != 0) ? array[0] : null);
		if (windowGroup == null)
		{
			windowGroup = new WindowGroup();
			goto IL_00a9;
		}
		goto IL_00bf;
		IL_00bf:
		if (DockSite.DocumentContainer.WindowOpenPosition == DocumentContainerWindowOpenPosition.First)
		{
			windowGroup.Windows.Insert(0, this);
		}
		else
		{
			windowGroup.Windows.Add(this);
			if (false)
			{
				goto IL_00a9;
			}
		}
		if (openMethod != WindowOpenMethod.Background)
		{
			x6d1b64d6c637a91d(openMethod == WindowOpenMethod.OpenSelectActivate);
		}
		return;
		IL_00a9:
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)DockSite.DocumentContainer).Items).Add((object)windowGroup);
		goto IL_00bf;
	}

	internal void x6d1b64d6c637a91d(bool x53c0846b47593790)
	{
		if (x2df2648551d39285 != null)
		{
			if (x2df2648551d39285.SelectedWindow != this)
			{
				x2df2648551d39285.SelectedWindow = this;
				((UIElement)x2df2648551d39285).UpdateLayout();
			}
			if (x2df2648551d39285.IsCollapsed)
			{
				x2df2648551d39285.xb66903940c6487a2(this, x53c0846b47593790);
				return;
			}
		}
		if (x53c0846b47593790)
		{
			x5b7f6ddd07ded8cd();
		}
	}

	public override string ToString()
	{
		return ((object)this).ToString() + " \"" + Title + "\"";
	}

	internal bool x5b7f6ddd07ded8cd()
	{
		bool flag = false;
		if (DockSituation == DockSituation.Floating)
		{
			xd679d9fc970c8f10.x94eafc5f4a9a0734((FrameworkElement)(object)this)?.BringToFront();
		}
		((Control)this).IsTabStop = false;
		Control val = xd679d9fc970c8f10.xe168d5971a933ae9((UIElement)(object)this);
		if (val != null)
		{
			flag = val.Focus();
		}
		else
		{
			((Control)this).IsTabStop = true;
			flag = ((Control)this).Focus();
		}
		x63491667e252563e();
		if (x52cffb079963bcb2 != null)
		{
			xd679d9fc970c8f10.x59373a5957a83020((Control)(object)x52cffb079963bcb2);
		}
		return flag;
	}

	private void x63491667e252563e()
	{
		Metadata.LastFocused = DateTime.Now;
		if (DockSite != null)
		{
			DockSite.xeb53a27ff96ae489();
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (!e.Handled)
		{
			x5b7f6ddd07ded8cd();
		}
	}

	internal void x91d006a8299d7934(DockSite x7f72cb59f44fe44c, xaa3c066bb09ef43f x9c911703d455884e)
	{
		if (DockSite == null && x7f72cb59f44fe44c != null)
		{
			DockSite = x7f72cb59f44fe44c;
		}
		x4fb4df53e3213a5c(x9c911703d455884e);
	}

	internal void x4fb4df53e3213a5c(xaa3c066bb09ef43f x9c911703d455884e)
	{
		DockSituation dockSituation = DockSituation;
		x129cb2a2bdfd0ab2 x129cb2a2bdfd0ab3 = null;
		do
		{
			IL_0076:
			switch (x9c911703d455884e)
			{
			case xaa3c066bb09ef43f.xcaf0f31d9128e046:
			case xaa3c066bb09ef43f.x761695aec8511d22:
			case xaa3c066bb09ef43f.xa18d78abe52c222f:
			case xaa3c066bb09ef43f.xc37416c68fbf7598:
				DockSituation = DockSituation.Docked;
				Metadata.LastFixedDockSituation = DockSituation;
				if (3 != 0)
				{
					x129cb2a2bdfd0ab3 = Metadata.xe62a3d24e0fde928;
					xde5d789e31bccfbc();
				}
				break;
			case xaa3c066bb09ef43f.x58d2ccae3c5cfd08:
				DockSituation = DockSituation.Document;
				Metadata.LastFixedDockSituation = DockSituation;
				x129cb2a2bdfd0ab3 = Metadata.x25e1dbd0e63329bf;
				break;
			case xaa3c066bb09ef43f.x5d1aeeb0b6ebccac:
				DockSituation = DockSituation.Floating;
				x129cb2a2bdfd0ab3 = Metadata.xba74b873ae2f845a;
				x2dd28098811e20bd();
				break;
			default:
				DockSituation = DockSituation.None;
				break;
			}
			if (x129cb2a2bdfd0ab3 != null)
			{
				xfb1befd2f74fabcc(x129cb2a2bdfd0ab3);
			}
			if (DockSituation != DockSituation.None)
			{
				Metadata.LastOpenDockSituation = DockSituation;
			}
			if (DockSituation == dockSituation || xdbd2ef59366f91df != 0)
			{
				break;
			}
			if (DockSituation == DockSituation.None && DockSite != null)
			{
				if (false)
				{
					goto IL_0076;
				}
				if (-2 == 0)
				{
					break;
				}
				if (DockSite.LastActiveWindow == this)
				{
					DockSite.xeb53a27ff96ae489();
				}
			}
			OnDockSituationChanged(EventArgs.Empty);
		}
		while (false);
	}

	private void xde5d789e31bccfbc()
	{
		if (WindowGroup == null)
		{
			return;
		}
		DockedSplitContainer dockedSplitContainer = xd679d9fc970c8f10.x559d974f790f4e87(x2df2648551d39285);
		if (dockedSplitContainer == null)
		{
			return;
		}
		Metadata.LastFixedDockSide = dockedSplitContainer.Dock;
		Metadata.DockedContentSize = dockedSplitContainer.ContentSize;
		if ((object)((FrameworkElement)dockedSplitContainer).Parent == DockSite)
		{
			xdeadcc9941b6354e[] array = new xdeadcc9941b6354e[DockSite.xe8d20bb87729706c.Count];
			for (int i = 0; i < DockSite.xe8d20bb87729706c.Count; i++)
			{
				ref xdeadcc9941b6354e reference = ref array[i];
				reference = new xdeadcc9941b6354e
				{
					xec73a4c1711af3d9 = DockSite.xe8d20bb87729706c[i].Dock,
					xd1bdf42207dd3638 = i
				};
			}
			Metadata.x89d9f6f099893f30 = array;
		}
		if (DockSite != null)
		{
			SplitContainer[] array2 = DockSite.xd3d24eb44e5e585f(Metadata.LastFixedDockSide);
			Metadata.xe62a3d24e0fde928.xd25c313925dc7d4e = array2.Length;
			Metadata.xe62a3d24e0fde928.x71a5d248534c8557 = Array.IndexOf(array2, dockedSplitContainer);
		}
	}

	private void x2dd28098811e20bd()
	{
		xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = xd679d9fc970c8f10.x94eafc5f4a9a0734((FrameworkElement)(object)this);
		if (xa8c6fcd34ae0e2fe2 != null)
		{
			Metadata.xe54c39cad89808e2 = xa8c6fcd34ae0e2fe2.x0217cda8370c1f17;
		}
	}

	private void xfb1befd2f74fabcc(x129cb2a2bdfd0ab2 xfffbdea061bfa120)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (WindowGroup != null)
		{
			xfffbdea061bfa120.x1acd7f00f3ce8dea = WindowGroup.x0217cda8370c1f17;
			xfffbdea061bfa120.xeb60189193347805 = WindowGroup.Windows.IndexOf(this);
			xfffbdea061bfa120.x3a4e0c379519d4a2 = ProportionalPanel.GetWorkingSize((FrameworkElement)(object)WindowGroup);
			xfffbdea061bfa120.x61743036ad30763d = x97d3fb113221ab08(WindowGroup);
		}
	}

	private int[] x97d3fb113221ab08(WindowGroup x2df2648551d39285)
	{
		List<int> list = new List<int>();
		for (FrameworkElement val = (FrameworkElement)(object)x2df2648551d39285; val != null; val = (FrameworkElement)(object)(val.Parent as SplitContainer))
		{
			if (val.Parent is SplitContainer splitContainer)
			{
				list.Add(((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).IndexOf((object)val));
			}
		}
		list.Reverse();
		return list.ToArray();
	}

	protected internal virtual void OnDockSituationChanged(EventArgs e)
	{
		if (x52cffb079963bcb2 != null)
		{
			x52cffb079963bcb2.SetLocationVisualState();
		}
		xd679d9fc970c8f10.x1bfedb81111c56cf();
		try
		{
			if (x8e01005e38b88f59 != null)
			{
				x8e01005e38b88f59(this, e);
			}
		}
		finally
		{
			xd679d9fc970c8f10.x6a0b5cc1ee52d476();
		}
	}
}
