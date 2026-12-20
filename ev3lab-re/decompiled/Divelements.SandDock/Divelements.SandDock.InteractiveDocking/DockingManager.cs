using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Divelements.SandDock.Primitives;

namespace Divelements.SandDock.InteractiveDocking;

public sealed class DockingManager
{
	private DockSite x7f72cb59f44fe44c;

	private bool xa962380f08300c5b;

	private bool x77fd0a4ebd4f0488;

	private ToolWindow x37edfcebcc27afb7;

	private WindowGroup xfd154bcd21f8881e;

	private Point xe4aec4924da44627;

	private WindowDragSourceType x18465aea2e3748d3;

	private xa8c6fcd34ae0e2fe x90b7873f2e7e44f6;

	private Size xca874006c41dfe29;

	private Rect x21ed2ecc088ef4e4;

	private ToolWindow[] x8fb2a5bf0df0416f;

	private WindowGroup[] x7cb100676a6d35c3;

	private DockingRules x7c92c43084985bae;

	private bool x7bff054be1315d44;

	private DockingOperationBase x98347fb858b62cb0;

	private bool x04722f8b1aeb722b;

	private DockingHint x59f2d1fbea6a675d;

	private DockingHint x23f56f30b1768080;

	private DockingHint xcf41e3cfab06539a;

	private DockingHint x7039a7bd6c85fa61;

	private DockingHint xa053ccd3e0595cd7;

	private Dictionary<WindowGroup, DockingHint> x21384c266de47295;

	private WindowGroup x91caa3fef49a06e2;

	private PositionPreview x8acdcff9753012d2;

	private Image x2cbb8290fd84a5a2;

	private FrameworkElement x9fde6943eed61cee;

	private EventHandler<DockingOperationCompletedEventArgs> x77cc4d5e9b875e63;

	private EventHandler<DockingOperationMoveEventArgs> x04396fbce28e89e9;

	public DockingRules Rules => x7c92c43084985bae;

	internal Cursor x2f05ec1decb4f496
	{
		get
		{
			return ((FrameworkElement)xfd154bcd21f8881e).Cursor;
		}
		set
		{
			((FrameworkElement)xfd154bcd21f8881e).Cursor = value;
		}
	}

	internal Rect xa24fdc2c2258b61a
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return x21ed2ecc088ef4e4;
		}
	}

	private WindowGroup xff42ce14673f2ea6
	{
		get
		{
			return x91caa3fef49a06e2;
		}
		set
		{
			if (value == x91caa3fef49a06e2)
			{
				return;
			}
			if (x91caa3fef49a06e2 != null)
			{
				x21384c266de47295[x91caa3fef49a06e2].x3452082a8fecf97d = false;
			}
			x91caa3fef49a06e2 = value;
			if (x91caa3fef49a06e2 != null)
			{
				if (!x21384c266de47295.TryGetValue(x91caa3fef49a06e2, out var value2))
				{
					bool flag = x91caa3fef49a06e2.SelectedWindow != null && x91caa3fef49a06e2.SelectedWindow.DockSituation == DockSituation.Document;
					value2 = new DockingHint(x7f72cb59f44fe44c, flag ? DockingHintType.DocumentWindowGroupMiddle : DockingHintType.ToolWindowGroupMiddle, x7c92c43084985bae, (UIElement)(object)x91caa3fef49a06e2);
					value2.xba4e4c184d813a0d = x91caa3fef49a06e2;
					value2.xd6b6ed77479ef68c();
					x21384c266de47295[x91caa3fef49a06e2] = value2;
				}
				value2.x3452082a8fecf97d = true;
			}
		}
	}

	private FrameworkElement xf58ff9ce0e24a20c
	{
		get
		{
			return x9fde6943eed61cee;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected Obj, but got Unknown
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			if (value != x9fde6943eed61cee)
			{
				if (x9fde6943eed61cee != null)
				{
					((UIElement)x9fde6943eed61cee).KeyDown -= x776f8978bd67c752;
					((UIElement)x9fde6943eed61cee).KeyUp -= x776f8978bd67c752;
				}
				x9fde6943eed61cee = value;
				if (x9fde6943eed61cee != null)
				{
					((UIElement)x9fde6943eed61cee).KeyDown += x776f8978bd67c752;
					((UIElement)x9fde6943eed61cee).KeyUp += x776f8978bd67c752;
				}
			}
		}
	}

	public event EventHandler<DockingOperationCompletedEventArgs> DockingOperationCompleted
	{
		add
		{
			EventHandler<DockingOperationCompletedEventArgs> eventHandler = x77cc4d5e9b875e63;
			EventHandler<DockingOperationCompletedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DockingOperationCompletedEventArgs> value2 = (EventHandler<DockingOperationCompletedEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x77cc4d5e9b875e63, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<DockingOperationCompletedEventArgs> eventHandler = x77cc4d5e9b875e63;
			EventHandler<DockingOperationCompletedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DockingOperationCompletedEventArgs> value2 = (EventHandler<DockingOperationCompletedEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x77cc4d5e9b875e63, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<DockingOperationMoveEventArgs> MoveWindow
	{
		add
		{
			EventHandler<DockingOperationMoveEventArgs> eventHandler = x04396fbce28e89e9;
			EventHandler<DockingOperationMoveEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DockingOperationMoveEventArgs> value2 = (EventHandler<DockingOperationMoveEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x04396fbce28e89e9, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<DockingOperationMoveEventArgs> eventHandler = x04396fbce28e89e9;
			EventHandler<DockingOperationMoveEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DockingOperationMoveEventArgs> value2 = (EventHandler<DockingOperationMoveEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x04396fbce28e89e9, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	private DockingManager(DockSite dockSite)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (dockSite == null)
		{
			throw new ArgumentNullException("dockSite");
		}
		x7f72cb59f44fe44c = dockSite;
		x7c92c43084985bae = new DockingRules();
		x59f2d1fbea6a675d = new DockingHint(dockSite, DockingHintType.WindowMiddle, x7c92c43084985bae, (UIElement)(object)((dockSite.VisualContent != null) ? ((DockSite)(object)dockSite.VisualContent) : dockSite));
		x23f56f30b1768080 = new DockingHint(dockSite, DockingHintType.LeftWindowEdge, x7c92c43084985bae, (UIElement)(object)dockSite);
		xcf41e3cfab06539a = new DockingHint(dockSite, DockingHintType.RightWindowEdge, x7c92c43084985bae, (UIElement)(object)dockSite);
		x7039a7bd6c85fa61 = new DockingHint(dockSite, DockingHintType.TopWindowEdge, x7c92c43084985bae, (UIElement)(object)dockSite);
		xa053ccd3e0595cd7 = new DockingHint(dockSite, DockingHintType.BottomWindowEdge, x7c92c43084985bae, (UIElement)(object)dockSite);
		x2cbb8290fd84a5a2 = new Image();
		x2cbb8290fd84a5a2.Source = (ImageSource)new BitmapImage(new Uri("/Divelements.SandDock;Component/Resources/nodrop.png", UriKind.Relative));
		((UIElement)x2cbb8290fd84a5a2).Visibility = (Visibility)1;
		Canvas.SetZIndex((UIElement)(object)x2cbb8290fd84a5a2, 999);
		x21ed2ecc088ef4e4 = dockSite.x6440a25c6ad098c3;
		if (dockSite.DocumentContainer != null)
		{
			x21ed2ecc088ef4e4 = new Rect(((UIElement)dockSite.DocumentContainer).TransformToVisual((UIElement)(object)dockSite).Transform(new Point(0.0, 0.0)), new Size(((FrameworkElement)dockSite.DocumentContainer).ActualWidth, ((FrameworkElement)dockSite.DocumentContainer).ActualHeight));
		}
	}

	internal DockingManager(DockSite dockSite, WindowDragSourceType sourceType, ToolWindow window)
		: this(dockSite)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		x18465aea2e3748d3 = sourceType;
		x7c92c43084985bae.AllowDockLeft = true;
		x7c92c43084985bae.AllowDockRight = true;
		x7c92c43084985bae.AllowDockTop = true;
		x7c92c43084985bae.AllowDockBottom = true;
		x7c92c43084985bae.AllowTab = true;
		x7c92c43084985bae.AllowMerge = true;
		x7c92c43084985bae.AllowFloat = false;
		x37edfcebcc27afb7 = window;
		xca874006c41dfe29 = x37edfcebcc27afb7.FloatingSize;
		xfd154bcd21f8881e = window.WindowGroup;
		x77fd0a4ebd4f0488 = true;
		x7bff054be1315d44 = true;
	}

	internal DockingManager(DockSite dockSite, ToolWindow window)
		: this(dockSite)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		x7c92c43084985bae.xd5da23b762ce52a2(new DockingRules[1] { window.DockingRules });
		x37edfcebcc27afb7 = window;
		xca874006c41dfe29 = x37edfcebcc27afb7.FloatingSize;
		xfd154bcd21f8881e = window.WindowGroup;
		x8fb2a5bf0df0416f = new ToolWindow[1] { window };
		x18465aea2e3748d3 = WindowDragSourceType.WindowTab;
	}

	internal DockingManager(DockSite dockSite, WindowGroup windowGroup)
		: this(dockSite)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		DockingRules[] array = new DockingRules[windowGroup.Windows.Count];
		for (int i = 0; i < windowGroup.Windows.Count; i++)
		{
			array[i] = windowGroup.Windows[i].DockingRules;
		}
		x7c92c43084985bae.xd5da23b762ce52a2(array);
		if (!dockSite.xaf585445e9d9b68b && windowGroup.Windows.Count > 1)
		{
			x7c92c43084985bae.AllowFloat = false;
		}
		x37edfcebcc27afb7 = windowGroup.SelectedWindow;
		xca874006c41dfe29 = x37edfcebcc27afb7.FloatingSize;
		xfd154bcd21f8881e = windowGroup;
		x8fb2a5bf0df0416f = new ToolWindow[windowGroup.Windows.Count];
		windowGroup.Windows.CopyTo(x8fb2a5bf0df0416f, 0);
		x18465aea2e3748d3 = WindowDragSourceType.WindowGroupTitleBar;
	}

	internal DockingManager(DockSite dockSite, xa8c6fcd34ae0e2fe floatingWindow, Point originalDragPoint)
		: this(dockSite)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		xe4aec4924da44627 = originalDragPoint;
		x90b7873f2e7e44f6 = floatingWindow;
		List<DockingRules> list = new List<DockingRules>();
		x8fb2a5bf0df0416f = xd679d9fc970c8f10.x19fa3ae70a75ea3c(floatingWindow.x3b0ca20fdaf55c00);
		WindowGroup[] array = xd679d9fc970c8f10.x386f01b6cc4bfd98(floatingWindow.x3b0ca20fdaf55c00);
		foreach (WindowGroup windowGroup in array)
		{
			foreach (ToolWindow window in windowGroup.Windows)
			{
				if (x37edfcebcc27afb7 == null && windowGroup.SelectedWindow == window)
				{
					x37edfcebcc27afb7 = window;
					xca874006c41dfe29 = x37edfcebcc27afb7.FloatingSize;
					xfd154bcd21f8881e = window.WindowGroup;
				}
				list.Add(window.DockingRules);
			}
		}
		x7c92c43084985bae.xd5da23b762ce52a2(list.ToArray());
		xca874006c41dfe29 = floatingWindow.xb1090c5821a633b5;
		x18465aea2e3748d3 = WindowDragSourceType.FloatingWindowTitleBar;
	}

	private void x8dbbb2896a8436c0(DockingOperationCompletedEventArgs xfbf34718e704c6bc)
	{
		if (x77cc4d5e9b875e63 != null)
		{
			x77cc4d5e9b875e63(this, xfbf34718e704c6bc);
		}
	}

	private void xad7c5bed217f4380(DockingOperationMoveEventArgs xfbf34718e704c6bc)
	{
		if (x04396fbce28e89e9 != null)
		{
			x04396fbce28e89e9(this, xfbf34718e704c6bc);
		}
	}

	private bool x56e32cafd2bf10af()
	{
		List<WindowGroup> list = new List<WindowGroup>();
		foreach (ToolWindow allWindow in x7f72cb59f44fe44c.GetAllWindows())
		{
			if (allWindow.DockSituation != DockSituation.None)
			{
				WindowGroup windowGroup = allWindow.WindowGroup;
				if (windowGroup != null && !list.Contains(windowGroup) && x2748749aac82fd93(windowGroup))
				{
					list.Add(windowGroup);
				}
			}
		}
		x7cb100676a6d35c3 = list.ToArray();
		int[] array = new int[x7cb100676a6d35c3.Length];
		for (int i = 0; i < x7cb100676a6d35c3.Length; i++)
		{
			array[i] = ((x7cb100676a6d35c3[i].SelectedWindow.DockSituation != DockSituation.Floating) ? 1 : 0);
		}
		Array.Sort(array, x7cb100676a6d35c3);
		return true;
	}

	private bool x2748749aac82fd93(WindowGroup x2df2648551d39285)
	{
		if (x2df2648551d39285.Windows.Count == 0)
		{
			if (0 == 0)
			{
				return false;
			}
		}
		else
		{
			if (x2df2648551d39285.IsCollapsed)
			{
				return false;
			}
			if (x18465aea2e3748d3 == WindowDragSourceType.WindowGroupTitleBar && x2df2648551d39285 == xfd154bcd21f8881e)
			{
				return false;
			}
			if (x18465aea2e3748d3 == WindowDragSourceType.WindowTab && x2df2648551d39285 == xfd154bcd21f8881e && xfd154bcd21f8881e.Windows.Count == 1)
			{
				return false;
			}
			if (x18465aea2e3748d3 == WindowDragSourceType.FloatingWindowTitleBar && x5a6ed049c00a5fa7(x2df2648551d39285, xfd154bcd21f8881e))
			{
				return false;
			}
			if (x2df2648551d39285.SelectedWindow.DockSituation != DockSituation.Docked)
			{
				if (x2df2648551d39285.SelectedWindow.DockSituation == DockSituation.Document)
				{
					goto IL_00a5;
				}
				goto IL_00b4;
			}
			if (false)
			{
				goto IL_0195;
			}
		}
		if ((!x7c92c43084985bae.AllowDockLeft && x2df2648551d39285.SelectedWindow.Metadata.LastFixedDockSide == DockSide.Left) || (!x7c92c43084985bae.AllowDockRight && x2df2648551d39285.SelectedWindow.Metadata.LastFixedDockSide == DockSide.Right) || (!x7c92c43084985bae.AllowDockTop && x2df2648551d39285.SelectedWindow.Metadata.LastFixedDockSide == DockSide.Top) || (!x7c92c43084985bae.AllowDockBottom && x2df2648551d39285.SelectedWindow.Metadata.LastFixedDockSide == DockSide.Bottom))
		{
			return false;
		}
		goto IL_00b4;
		IL_00b4:
		if (x37edfcebcc27afb7.DockSituation == DockSituation.Docked && x2df2648551d39285.SelectedWindow.DockSituation == DockSituation.Document)
		{
			return false;
		}
		if (x37edfcebcc27afb7.DockSituation == DockSituation.Document && x2df2648551d39285.SelectedWindow.DockSituation == DockSituation.Docked && !x7bff054be1315d44)
		{
			return false;
		}
		if (x2df2648551d39285.SelectedWindow.DockSituation == DockSituation.Floating)
		{
			if (false)
			{
				goto IL_00a5;
			}
			if (!x7f72cb59f44fe44c.xaf585445e9d9b68b)
			{
				return false;
			}
		}
		goto IL_0195;
		IL_00a5:
		if (!x7c92c43084985bae.AllowTab)
		{
			return false;
		}
		goto IL_00b4;
		IL_0195:
		return true;
	}

	private bool x5a6ed049c00a5fa7(WindowGroup x2df2648551d39285, WindowGroup xfd154bcd21f8881e)
	{
		return xd679d9fc970c8f10.x94eafc5f4a9a0734((FrameworkElement)(object)x2df2648551d39285) == xd679d9fc970c8f10.x94eafc5f4a9a0734((FrameworkElement)(object)xfd154bcd21f8881e);
	}

	private void xeb89af5061730a4a(FrameworkElement x4bbc2c453c470189, Rect xda73fcb97c77d998, x4025ca48d3c65c4e x520d41bf4dc059d1)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (x8acdcff9753012d2 != null && (object)x8acdcff9753012d2.DisplayElement != x4bbc2c453c470189)
		{
			x3322b9ee1ea9ab48();
		}
		if (x8acdcff9753012d2 == null)
		{
			x8acdcff9753012d2 = new PositionPreview(x7f72cb59f44fe44c, (UIElement)(object)x4bbc2c453c470189);
			x8acdcff9753012d2.xd6b6ed77479ef68c();
		}
		if (x520d41bf4dc059d1 == x4025ca48d3c65c4e.x0c60a6a0825c8336)
		{
			Point val = ((UIElement)x7f72cb59f44fe44c.FloatingCanvas).TransformToVisual((UIElement)(object)x7f72cb59f44fe44c).Transform(new Point(xda73fcb97c77d998.X, xda73fcb97c77d998.Y));
			xda73fcb97c77d998.X = val.X;
			xda73fcb97c77d998.Y = val.Y;
		}
		x8acdcff9753012d2.x6ae4612a8469678e = xda73fcb97c77d998;
		if (x520d41bf4dc059d1 == x4025ca48d3c65c4e.x0c60a6a0825c8336 || x520d41bf4dc059d1 == x4025ca48d3c65c4e.xba4e4c184d813a0d)
		{
			x8acdcff9753012d2.HintType = PositionPreviewHintType.Solid;
		}
		else
		{
			x8acdcff9753012d2.HintType = PositionPreviewHintType.TabBottom;
		}
		if (x90b7873f2e7e44f6 != null)
		{
			((UIElement)x90b7873f2e7e44f6).Opacity = 0.2;
		}
	}

	private void x3322b9ee1ea9ab48()
	{
		if (x8acdcff9753012d2 != null)
		{
			x8acdcff9753012d2.x52b190e626f65140();
			x8acdcff9753012d2 = null;
		}
		if (x90b7873f2e7e44f6 != null)
		{
			((UIElement)x90b7873f2e7e44f6).Opacity = 1.0;
		}
	}

	public bool Start()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		if (xa962380f08300c5b)
		{
			goto IL_008a;
		}
		if (!x56e32cafd2bf10af())
		{
			return false;
		}
		if (!x77fd0a4ebd4f0488 && !((UIElement)xfd154bcd21f8881e).CaptureMouse())
		{
			return false;
		}
		((UIElement)xfd154bcd21f8881e).LostMouseCapture += xeea1635a0ab1285a;
		((UIElement)xfd154bcd21f8881e).MouseMove += x2c5d1da1234c3a6a;
		((UIElement)xfd154bcd21f8881e).MouseLeftButtonUp += xbf1526c05253a47c;
		object focusedElement = FocusManager.GetFocusedElement();
		xf58ff9ce0e24a20c = (FrameworkElement)((focusedElement is FrameworkElement) ? focusedElement : null);
		x21384c266de47295 = new Dictionary<WindowGroup, DockingHint>();
		DockingHint[] array = new DockingHint[5] { x59f2d1fbea6a675d, x23f56f30b1768080, xcf41e3cfab06539a, x7039a7bd6c85fa61, xa053ccd3e0595cd7 };
		int num = default;
		if ((uint)(num + num) <= uint.MaxValue)
		{
			for (num = 0; num < array.Length; num++)
			{
				DockingHint dockingHint = array[num];
				dockingHint.xd6b6ed77479ef68c();
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)x7f72cb59f44fe44c.xbf44d83cbb952b71).Children).Add((UIElement)(object)x2cbb8290fd84a5a2);
			xd679d9fc970c8f10.x1bfedb81111c56cf();
			try
			{
				x7f72cb59f44fe44c.OnDockingStarted(new DockingStartedEventArgs(x18465aea2e3748d3, x7c92c43084985bae));
			}
			finally
			{
				xd679d9fc970c8f10.x6a0b5cc1ee52d476();
			}
			xa962380f08300c5b = true;
			if ((num & 0) != 0)
			{
				goto IL_008a;
			}
		}
		return true;
		IL_008a:
		return false;
	}

	private void x776f8978bd67c752(object xe0292b9ed559da7d, KeyEventArgs xfbf34718e704c6bc)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if ((int)xfbf34718e704c6bc.Key == 5)
		{
			xfbf34718e704c6bc.Handled = true;
		}
		else if ((int)xfbf34718e704c6bc.Key == 8)
		{
			xfbf34718e704c6bc.Handled = true;
			xac2b8ecd963a9a83();
		}
	}

	private void xac2b8ecd963a9a83()
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		if (!xa962380f08300c5b)
		{
			int num = default;
			if ((uint)(num - num) >= 0u)
			{
				return;
			}
		}
		else
		{
			foreach (DockingHint value in x21384c266de47295.Values)
			{
				value.x52b190e626f65140();
			}
			DockingHint[] array = new DockingHint[5] { x59f2d1fbea6a675d, x23f56f30b1768080, xcf41e3cfab06539a, x7039a7bd6c85fa61, xa053ccd3e0595cd7 };
			int num = 0;
			while (num < array.Length)
			{
				DockingHint dockingHint = array[num];
				if (4 != 0)
				{
					dockingHint.x52b190e626f65140();
					num++;
					continue;
				}
				goto IL_0039;
			}
			x3322b9ee1ea9ab48();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)x7f72cb59f44fe44c.xbf44d83cbb952b71).Children).Remove((UIElement)(object)x2cbb8290fd84a5a2);
			((UIElement)xfd154bcd21f8881e).LostMouseCapture -= xeea1635a0ab1285a;
			((UIElement)xfd154bcd21f8881e).MouseMove -= x2c5d1da1234c3a6a;
			((UIElement)xfd154bcd21f8881e).MouseLeftButtonUp -= xbf1526c05253a47c;
			if (false)
			{
				return;
			}
		}
		xf58ff9ce0e24a20c = null;
		((UIElement)xfd154bcd21f8881e).ReleaseMouseCapture();
		xa962380f08300c5b = false;
		goto IL_0039;
		IL_0039:
		x7f72cb59f44fe44c.OnDockingStopped(EventArgs.Empty);
		if (2147483648u != 0)
		{
		}
	}

	private void xeea1635a0ab1285a(object xe0292b9ed559da7d, MouseEventArgs xfbf34718e704c6bc)
	{
		x6a9100fef0e69c23();
	}

	internal void x6a9100fef0e69c23()
	{
		xac2b8ecd963a9a83();
	}

	private void x2c5d1da1234c3a6a(object xe0292b9ed559da7d, MouseEventArgs xfbf34718e704c6bc)
	{
		x2774b44324f91bca(new x49f2d44527a78c38(xfbf34718e704c6bc));
	}

	internal void x2774b44324f91bca(x49f2d44527a78c38 xfbf34718e704c6bc)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Image val = x2cbb8290fd84a5a2;
		Point position = xfbf34718e704c6bc.GetPosition((UIElement)(object)x7f72cb59f44fe44c.xbf44d83cbb952b71);
		Canvas.SetLeft((UIElement)(object)val, position.X + 14.0);
		Image val2 = x2cbb8290fd84a5a2;
		Point position2 = xfbf34718e704c6bc.GetPosition((UIElement)(object)x7f72cb59f44fe44c.xbf44d83cbb952b71);
		Canvas.SetTop((UIElement)(object)val2, position2.Y + 18.0);
		x0241a4621c4f15a3(xfbf34718e704c6bc);
		xc5a140008c7e32aa(xfbf34718e704c6bc);
		x89aeffb9ed58341e();
	}

	private void xbf1526c05253a47c(object xe0292b9ed559da7d, MouseButtonEventArgs xfbf34718e704c6bc)
	{
		x49d53e49ac86c323();
	}

	internal void x49d53e49ac86c323()
	{
		xac2b8ecd963a9a83();
		if (x98347fb858b62cb0 != null)
		{
			if (!x77fd0a4ebd4f0488)
			{
				xb70c070873e33f1a();
				x37edfcebcc27afb7.x6d1b64d6c637a91d(x53c0846b47593790: true);
			}
			else
			{
				x8dbbb2896a8436c0(new DockingOperationCompletedEventArgs(x98347fb858b62cb0));
			}
			x98347fb858b62cb0 = null;
		}
	}

	private void xb70c070873e33f1a()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (x18465aea2e3748d3 == WindowDragSourceType.FloatingWindowTitleBar && x98347fb858b62cb0 is FloatOperation floatOperation)
		{
			xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = x90b7873f2e7e44f6;
			Rect bounds = floatOperation.Bounds;
			double x = bounds.X;
			Rect bounds2 = floatOperation.Bounds;
			xa8c6fcd34ae0e2fe2.x12992900724b93dc = new Point(x, bounds2.Y);
			return;
		}
		using (new ToolWindow.xd5caeca4b1872a1a(x8fb2a5bf0df0416f))
		{
			FrameworkElement val = x80ad233b170daa28(x98347fb858b62cb0.x279bb9926f160988);
			if (val is WindowGroup x45e7b4f4ed4ddeb)
			{
				x98347fb858b62cb0.xb82fe19b24eb0010(x45e7b4f4ed4ddeb);
			}
			if (val is SplitContainer xb400351c70c4d6d)
			{
				x98347fb858b62cb0.x84795d7d5447dcfc(xb400351c70c4d6d);
			}
			((UIElement)x7f72cb59f44fe44c).UpdateLayout();
		}
	}

	private FrameworkElement x80ad233b170daa28(DockSituation x0bb106bdd34c41ce)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ToolWindow[] array = default;
		if (x18465aea2e3748d3 == WindowDragSourceType.WindowTab)
		{
			xd679d9fc970c8f10.x8efc33a82e1d8d84(x37edfcebcc27afb7);
			array = new ToolWindow[1];
		}
		else
		{
			if (x18465aea2e3748d3 == WindowDragSourceType.WindowGroupTitleBar)
			{
				xd679d9fc970c8f10.xaf92e3c82f3efd70(xfd154bcd21f8881e);
				return (FrameworkElement)(object)xfd154bcd21f8881e;
			}
			if (x18465aea2e3748d3 != WindowDragSourceType.FloatingWindowTitleBar)
			{
				throw new NotSupportedException();
			}
			SplitContainer splitContainer = new SplitContainer();
			FrameworkElement[] array2 = new FrameworkElement[((PresentationFrameworkCollection<object>)(object)((ItemsControl)x90b7873f2e7e44f6.x3b0ca20fdaf55c00).Items).Count];
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)x90b7873f2e7e44f6.x3b0ca20fdaf55c00).Items).CopyTo((object[])array2, 0);
			int num = default;
			if ((uint)(num - num) >= 0u)
			{
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)x90b7873f2e7e44f6.x3b0ca20fdaf55c00).Items).Clear();
				FrameworkElement[] array3 = array2;
				foreach (FrameworkElement val in array3)
				{
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Add((object)val);
				}
				x90b7873f2e7e44f6.Close();
				return (FrameworkElement)(object)splitContainer;
			}
		}
		array[0] = x37edfcebcc27afb7;
		WindowGroup windowGroup = new WindowGroup(array);
		ProportionalPanel.SetWorkingSize((FrameworkElement)(object)windowGroup, ProportionalPanel.GetWorkingSize((FrameworkElement)(object)xfd154bcd21f8881e));
		return (FrameworkElement)(object)windowGroup;
	}

	private void x89aeffb9ed58341e()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement x4bbc2c453c;
		Rect xda73fcb97c77d;
		x4025ca48d3c65c4e x520d41bf4dc059d;
		if (x98347fb858b62cb0 == null)
		{
			x3322b9ee1ea9ab48();
		}
		else if (x98347fb858b62cb0.x07fc84161e9632ab(x37edfcebcc27afb7, out x4bbc2c453c, out xda73fcb97c77d, out x520d41bf4dc059d))
		{
			xeb89af5061730a4a(x4bbc2c453c, xda73fcb97c77d, x520d41bf4dc059d);
		}
		else
		{
			x3322b9ee1ea9ab48();
		}
	}

	private void xc5a140008c7e32aa(x49f2d44527a78c38 xfbf34718e704c6bc)
	{
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Invalid comparison between Unknown and I4
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		DockingOperationBase dockingOperationBase = null;
		int num = default;
		while (true)
		{
			if ((((int)Keyboard.Modifiers) & 2) != 2)
			{
				if (dockingOperationBase == null && x23f56f30b1768080.x3452082a8fecf97d)
				{
					dockingOperationBase = x23f56f30b1768080.xc5a140008c7e32aa(xfbf34718e704c6bc);
				}
				if (dockingOperationBase == null && xcf41e3cfab06539a.x3452082a8fecf97d)
				{
					dockingOperationBase = xcf41e3cfab06539a.xc5a140008c7e32aa(xfbf34718e704c6bc);
				}
				if (dockingOperationBase == null && x7039a7bd6c85fa61.x3452082a8fecf97d)
				{
					dockingOperationBase = x7039a7bd6c85fa61.xc5a140008c7e32aa(xfbf34718e704c6bc);
				}
				if (dockingOperationBase == null && xa053ccd3e0595cd7.x3452082a8fecf97d)
				{
					dockingOperationBase = xa053ccd3e0595cd7.xc5a140008c7e32aa(xfbf34718e704c6bc);
				}
				if (dockingOperationBase == null && x59f2d1fbea6a675d.x3452082a8fecf97d)
				{
					dockingOperationBase = x59f2d1fbea6a675d.xc5a140008c7e32aa(xfbf34718e704c6bc);
				}
				if (xff42ce14673f2ea6 != null && dockingOperationBase == null)
				{
					goto IL_00a3;
				}
				goto IL_00bb;
			}
			goto IL_00e4;
			IL_00e4:
			if (dockingOperationBase != null || !x7c92c43084985bae.AllowFloat || !x04722f8b1aeb722b)
			{
				break;
			}
			Point position = xfbf34718e704c6bc.GetPosition((UIElement)(object)x7f72cb59f44fe44c);
			if (x18465aea2e3748d3 == WindowDragSourceType.FloatingWindowTitleBar)
			{
				position.X -= xe4aec4924da44627.X;
				position.Y -= xe4aec4924da44627.Y;
				if (false)
				{
					goto IL_00a3;
				}
			}
			else
			{
				double x = position.X;
				Size floatingSize = x37edfcebcc27afb7.FloatingSize;
				position.X = x - floatingSize.Width / 2.0;
				position.Y -= 5.0;
			}
			Point val = ((UIElement)x7f72cb59f44fe44c).TransformToVisual((UIElement)(object)x7f72cb59f44fe44c.FloatingCanvas).Transform(position);
			if ((uint)(num + num) >= 0u)
			{
				dockingOperationBase = new FloatOperation(x7f72cb59f44fe44c, new Rect(val, xca874006c41dfe29), x90b7873f2e7e44f6 != null);
				break;
			}
			continue;
			IL_00a3:
			dockingOperationBase = x21384c266de47295[xff42ce14673f2ea6].xc5a140008c7e32aa(xfbf34718e704c6bc);
			goto IL_00bb;
			IL_00bb:
			if (xff42ce14673f2ea6 != null && dockingOperationBase == null)
			{
				num = xff42ce14673f2ea6.x32cbe9ad3cb9d485(xfbf34718e704c6bc);
				if (num != -1)
				{
					dockingOperationBase = new JoinWindowGroupOperation(xff42ce14673f2ea6, num);
				}
			}
			goto IL_00e4;
		}
		x98347fb858b62cb0 = dockingOperationBase;
		bool flag = x18465aea2e3748d3 == WindowDragSourceType.WindowTab && xfd154bcd21f8881e.x32cbe9ad3cb9d485(xfbf34718e704c6bc) != -1;
		if (x98347fb858b62cb0 != null || flag)
		{
			((UIElement)x2cbb8290fd84a5a2).Visibility = (Visibility)1;
		}
		else
		{
			((UIElement)x2cbb8290fd84a5a2).Visibility = (Visibility)0;
		}
	}

	private void x0241a4621c4f15a3(x49f2d44527a78c38 xfbf34718e704c6bc)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		x04722f8b1aeb722b = true;
		int num = default;
		if ((uint)(num + num) > uint.MaxValue)
		{
			goto IL_0221;
		}
		if (x18465aea2e3748d3 == WindowDragSourceType.WindowTab)
		{
			num = xfd154bcd21f8881e.x32cbe9ad3cb9d485(xfbf34718e704c6bc);
			if (num != -1)
			{
				if (xfd154bcd21f8881e.Windows.Contains(x37edfcebcc27afb7) && xfd154bcd21f8881e.Windows.IndexOf(x37edfcebcc27afb7) < num)
				{
					num--;
				}
				if (xfd154bcd21f8881e.Windows.IndexOf(x37edfcebcc27afb7) != num)
				{
					if (!x77fd0a4ebd4f0488)
					{
						using (new ToolWindow.xd5caeca4b1872a1a(x37edfcebcc27afb7))
						{
							xfd154bcd21f8881e.Windows.Remove(x37edfcebcc27afb7);
							xfd154bcd21f8881e.Windows.Insert(num, x37edfcebcc27afb7);
						}
						goto IL_0221;
					}
					xad7c5bed217f4380(new DockingOperationMoveEventArgs(num));
				}
				goto IL_0249;
			}
		}
		goto IL_0250;
		IL_0221:
		xfd154bcd21f8881e.SelectedWindow = x37edfcebcc27afb7;
		((UIElement)xfd154bcd21f8881e).UpdateLayout();
		x37edfcebcc27afb7.x5b7f6ddd07ded8cd();
		goto IL_0249;
		IL_0215:
		DockingHint dockingHint;
		int x3452082a8fecf97d;
		dockingHint.x3452082a8fecf97d = (byte)x3452082a8fecf97d != 0;
		if (uint.MaxValue != 0)
		{
			return;
		}
		goto IL_0221;
		IL_0249:
		x04722f8b1aeb722b = false;
		goto IL_0250;
		IL_0250:
		if (x18465aea2e3748d3 == WindowDragSourceType.WindowGroupTitleBar && xfd154bcd21f8881e.xbbcc37c87e05da77(xfbf34718e704c6bc))
		{
			x04722f8b1aeb722b = false;
		}
		int num2;
		if (x04722f8b1aeb722b)
		{
			Size renderSize = ((UIElement)x7f72cb59f44fe44c).RenderSize;
			double width = renderSize.Width;
			Size renderSize2 = ((UIElement)x7f72cb59f44fe44c).RenderSize;
			Rect val = new Rect(0.0, 0.0, width, renderSize2.Height);
			num2 = (val.Contains(xfbf34718e704c6bc.GetPosition((UIElement)(object)x7f72cb59f44fe44c)) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		bool flag = (byte)num2 != 0;
		int num3 = default;
		if ((num3 | 3) != 0)
		{
			x23f56f30b1768080.x3452082a8fecf97d = flag && x7c92c43084985bae.AllowDockLeft;
			xcf41e3cfab06539a.x3452082a8fecf97d = flag && x7c92c43084985bae.AllowDockRight;
		}
		x7039a7bd6c85fa61.x3452082a8fecf97d = flag && x7c92c43084985bae.AllowDockTop;
		xa053ccd3e0595cd7.x3452082a8fecf97d = flag && x7c92c43084985bae.AllowDockBottom;
		WindowGroup windowGroup = null;
		WindowGroup[] array = x7cb100676a6d35c3;
		foreach (WindowGroup windowGroup2 in array)
		{
			if (x04722f8b1aeb722b)
			{
				Size renderSize3 = ((UIElement)windowGroup2).RenderSize;
				double width2 = renderSize3.Width;
				Size renderSize4 = ((UIElement)windowGroup2).RenderSize;
				Rect val2 = new Rect(0.0, 0.0, width2, renderSize4.Height);
				if (val2.Contains(xfbf34718e704c6bc.GetPosition((UIElement)(object)windowGroup2)))
				{
					windowGroup = windowGroup2;
					break;
				}
			}
		}
		xff42ce14673f2ea6 = windowGroup;
		dockingHint = x59f2d1fbea6a675d;
		if (x04722f8b1aeb722b && xff42ce14673f2ea6 == null && x37edfcebcc27afb7.DockSituation != DockSituation.Document)
		{
			Rect val3 = xa24fdc2c2258b61a;
			if (val3.Contains(xfbf34718e704c6bc.GetPosition((UIElement)(object)x7f72cb59f44fe44c)))
			{
				x3452082a8fecf97d = ((Rules.AllowDockBottom || Rules.AllowDockLeft || Rules.AllowDockRight || Rules.AllowDockTop || Rules.AllowTab) ? 1 : 0);
				goto IL_0215;
			}
		}
		x3452082a8fecf97d = 0;
		goto IL_0215;
	}
}
