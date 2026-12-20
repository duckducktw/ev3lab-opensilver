using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Divelements.SandDock.Primitives;

[TemplateVisualState(GroupName = "DockSide", Name = "Right")]
[TemplateVisualState(GroupName = "DockSide", Name = "Bottom")]
[TemplateVisualState(GroupName = "DockSide", Name = "Left")]
[TemplateVisualState(GroupName = "DockSide", Name = "Top")]
public class UnpinnedTray : Control
{
	private DockSite x7f72cb59f44fe44c;

	private DockSide xc67c8a7775a13b36;

	private Panel x24109e4b8f285cf0;

	private Dictionary<WindowGroup, Panel> x912336fa5a41a757;

	private WindowGroup xf855f0d6e46d7cd6;

	private PopupWindowHost xc30d39f751401da5;

	private DispatcherTimer x2076b5c9f1eb82ef;

	private bool x5efe90d754601b85;

	private Storyboard xe92bdcbc6b023104;

	private ToolWindow x143dd346592a8ede;

	private bool x3fede136fade4325;

	private bool x36282b1dc14d7fcb;

	private Storyboard x8896b69cacefe5cb
	{
		get
		{
			return xe92bdcbc6b023104;
		}
		set
		{
			if (value != xe92bdcbc6b023104)
			{
				if (xe92bdcbc6b023104 != null)
				{
					((Timeline)xe92bdcbc6b023104).Completed -= xb67e60d5e478b652;
				}
				xe92bdcbc6b023104 = value;
				if (xe92bdcbc6b023104 != null)
				{
					((Timeline)xe92bdcbc6b023104).Completed += xb67e60d5e478b652;
				}
			}
		}
	}

	private bool x41b6f11561b31448
	{
		get
		{
			return x5efe90d754601b85;
		}
		set
		{
			if (value != x5efe90d754601b85)
			{
				x5efe90d754601b85 = value;
			}
		}
	}

	private WindowGroup x9d16564d12a2286b
	{
		get
		{
			return xf855f0d6e46d7cd6;
		}
		set
		{
			if (value != xf855f0d6e46d7cd6)
			{
				xf855f0d6e46d7cd6 = value;
				xc30d39f751401da5.WindowGroup = xf855f0d6e46d7cd6;
				if (xf855f0d6e46d7cd6 != null)
				{
					((UIElement)xc30d39f751401da5).Visibility = (Visibility)0;
					((UIElement)xc30d39f751401da5).UpdateLayout();
					x2076b5c9f1eb82ef.Start();
				}
				else
				{
					((DependencyObject)xc30d39f751401da5).ClearValue(UIElement.VisibilityProperty);
					x2076b5c9f1eb82ef.Stop();
				}
			}
		}
	}

	internal UnpinnedTray(DockSite dockSite, DockSide dock, PopupWindowHost popupWindowHost)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		x7f72cb59f44fe44c = dockSite;
		xc67c8a7775a13b36 = dock;
		xc30d39f751401da5 = popupWindowHost;
		base.DefaultStyleKey = typeof(UnpinnedTray);
		x912336fa5a41a757 = new Dictionary<WindowGroup, Panel>();
		x2076b5c9f1eb82ef = new DispatcherTimer();
		x2076b5c9f1eb82ef.Interval = TimeSpan.FromMilliseconds(200.0);
		x2076b5c9f1eb82ef.Tick += xeccc53b32ba6b859;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (x24109e4b8f285cf0 != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)x24109e4b8f285cf0.Children).Clear();
		}
		DependencyObject templateChild = base.GetTemplateChild("LayoutPanel");
		x24109e4b8f285cf0 = (Panel)(object)((templateChild is Panel) ? templateChild : null);
		if (x24109e4b8f285cf0 != null)
		{
			foreach (Panel value in x912336fa5a41a757.Values)
			{
				((PresentationFrameworkCollection<UIElement>)(object)x24109e4b8f285cf0.Children).Add((UIElement)(object)value);
			}
		}
		if (xc67c8a7775a13b36 == DockSide.Left)
		{
			VisualStateManager.GoToState((Control)(object)this, "Left", false);
		}
		else if (xc67c8a7775a13b36 == DockSide.Right)
		{
			VisualStateManager.GoToState((Control)(object)this, "Right", false);
		}
		else if (xc67c8a7775a13b36 == DockSide.Top)
		{
			VisualStateManager.GoToState((Control)(object)this, "Top", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Bottom", false);
		}
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		x41b6f11561b31448 = true;
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		x41b6f11561b31448 = false;
	}

	private void xeccc53b32ba6b859(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		if (!x41b6f11561b31448 && !xc30d39f751401da5.x41b6f11561b31448 && !xc30d39f751401da5.x1e1228f216d0de2b && (x8896b69cacefe5cb == null || !x36282b1dc14d7fcb) && !xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)xc30d39f751401da5))
		{
			x2076b5c9f1eb82ef.Stop();
			xbaed780003e504cf(x0b9c38731edfc369: false);
		}
	}

	private void xb67e60d5e478b652(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x8896b69cacefe5cb = null;
		((UIElement)xc30d39f751401da5).RenderTransform = null;
		((UIElement)xc30d39f751401da5).Projection = null;
		((UIElement)xc30d39f751401da5).Opacity = 1.0;
		if (x36282b1dc14d7fcb)
		{
			xbaed780003e504cf(x0b9c38731edfc369: true);
		}
		if (x143dd346592a8ede != null)
		{
			ToolWindow x76b3d9d2638e5ecd = x143dd346592a8ede;
			x143dd346592a8ede = null;
			x14a318f01ef2c711(x76b3d9d2638e5ecd, x3fede136fade4325);
		}
	}

	private DoubleAnimation x2210f59010c9420f(double x7f8a886f51b477eb, double x3ed4f4f0195b98d7, Duration xc032bdbfd3143d7d)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		DoubleAnimation val = new DoubleAnimation();
		val.From = x7f8a886f51b477eb;
		val.To = x3ed4f4f0195b98d7;
		((Timeline)val).Duration = xc032bdbfd3143d7d;
		return val;
	}

	private void x7ffddb14704f7c69(bool x5e31909294ddd6e5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		Storyboard val = new Storyboard();
		DoubleAnimation val2 = ((!x5e31909294ddd6e5) ? x2210f59010c9420f(0.0, 1.0, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.x4cee4d243a090514))) : x2210f59010c9420f(1.0, 0.0, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.xdc97d870097de38e))));
		((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val2);
		Storyboard.SetTargetProperty((Timeline)(object)val2, new PropertyPath(UIElement.OpacityProperty));
		Storyboard.SetTarget((Timeline)(object)val2, (DependencyObject)(object)xc30d39f751401da5);
		if (!x5e31909294ddd6e5)
		{
			CircleEase val3 = new CircleEase();
			((EasingFunctionBase)val3).EasingMode = (EasingMode)0;
			val2.EasingFunction = (IEasingFunction)(object)val3;
		}
		x8896b69cacefe5cb = val;
		((Timeline)x8896b69cacefe5cb).FillBehavior = (FillBehavior)1;
		x8896b69cacefe5cb.Begin();
	}

	private void x397318680bf7f600(bool x5e31909294ddd6e5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		Storyboard val = new Storyboard();
		PlaneProjection val2 = new PlaneProjection();
		((UIElement)xc30d39f751401da5).Projection = (Projection)(object)val2;
		DoubleAnimation val3 = null;
		switch (xc67c8a7775a13b36)
		{
		case DockSide.Left:
			val3 = x2210f59010c9420f((!x5e31909294ddd6e5) ? (-90) : 0, x5e31909294ddd6e5 ? (-90) : 0, new Duration(TimeSpan.FromMilliseconds((double)(x5e31909294ddd6e5 ? x7f72cb59f44fe44c.xdc97d870097de38e : x7f72cb59f44fe44c.x4cee4d243a090514))));
			Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(PlaneProjection.RotationYProperty));
			val2.CenterOfRotationX = 0.0;
			goto default;
		case DockSide.Top:
			val3 = x2210f59010c9420f((!x5e31909294ddd6e5) ? 90 : 0, x5e31909294ddd6e5 ? 90 : 0, new Duration(TimeSpan.FromMilliseconds((double)(x5e31909294ddd6e5 ? x7f72cb59f44fe44c.xdc97d870097de38e : x7f72cb59f44fe44c.x4cee4d243a090514))));
			Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(PlaneProjection.RotationXProperty));
			val2.CenterOfRotationY = 0.0;
			goto default;
		case DockSide.Bottom:
			val3 = x2210f59010c9420f((!x5e31909294ddd6e5) ? (-90) : 0, x5e31909294ddd6e5 ? (-90) : 0, new Duration(TimeSpan.FromMilliseconds((double)(x5e31909294ddd6e5 ? x7f72cb59f44fe44c.xdc97d870097de38e : x7f72cb59f44fe44c.x4cee4d243a090514))));
			Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(PlaneProjection.RotationXProperty));
			val2.CenterOfRotationY = 1.0;
			goto default;
		default:
			if (!x5e31909294ddd6e5)
			{
				DoubleAnimation val4 = val3;
				CircleEase val5 = new CircleEase();
				((EasingFunctionBase)val5).EasingMode = (EasingMode)0;
				val4.EasingFunction = (IEasingFunction)(object)val5;
			}
			Storyboard.SetTarget((Timeline)(object)val3, (DependencyObject)(object)val2);
			((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val3);
			if ((uint)((x5e31909294ddd6e5 ? 1 : 0) + (x5e31909294ddd6e5 ? 1 : 0)) <= uint.MaxValue)
			{
				x8896b69cacefe5cb = val;
				x8896b69cacefe5cb.Begin();
				break;
			}
			goto case DockSide.Right;
		case DockSide.Right:
			val3 = x2210f59010c9420f((!x5e31909294ddd6e5) ? 90 : 0, x5e31909294ddd6e5 ? 90 : 0, new Duration(TimeSpan.FromMilliseconds((double)(x5e31909294ddd6e5 ? x7f72cb59f44fe44c.xdc97d870097de38e : x7f72cb59f44fe44c.x4cee4d243a090514))));
			Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(PlaneProjection.RotationYProperty));
			val2.CenterOfRotationX = 1.0;
			goto default;
		}
	}

	private void x872ada8a67177a17(bool x5e31909294ddd6e5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		Storyboard val = new Storyboard();
		ScaleTransform val2 = new ScaleTransform();
		((UIElement)xc30d39f751401da5).RenderTransform = (Transform)(object)val2;
		DoubleAnimation val3 = ((!x5e31909294ddd6e5) ? x2210f59010c9420f(0.0, 1.0, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.x4cee4d243a090514))) : x2210f59010c9420f(1.0, 0.0, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.xdc97d870097de38e))));
		Storyboard.SetTarget((Timeline)(object)val3, (DependencyObject)(object)val2);
		switch (xc67c8a7775a13b36)
		{
		default:
			if (!x5e31909294ddd6e5)
			{
				CircleEase val4 = new CircleEase();
				((EasingFunctionBase)val4).EasingMode = (EasingMode)0;
				val3.EasingFunction = (IEasingFunction)(object)val4;
			}
			((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val3);
			x8896b69cacefe5cb = val;
			x8896b69cacefe5cb.Begin();
			if (0 == 0)
			{
				break;
			}
			goto case DockSide.Bottom;
		case DockSide.Left:
			Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(ScaleTransform.ScaleXProperty));
			goto default;
		case DockSide.Right:
			val2.CenterX = ((FrameworkElement)xc30d39f751401da5).ActualWidth;
			Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(ScaleTransform.ScaleXProperty));
			goto default;
		case DockSide.Top:
			Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(ScaleTransform.ScaleYProperty));
			goto default;
		case DockSide.Bottom:
			val2.CenterY = ((FrameworkElement)xc30d39f751401da5).ActualHeight;
			Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(ScaleTransform.ScaleYProperty));
			goto default;
		}
	}

	private void x1e44f625dac0cd46(bool x5e31909294ddd6e5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected Obj, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		Storyboard val = new Storyboard();
		TranslateTransform val2 = new TranslateTransform();
		while (true)
		{
			((UIElement)xc30d39f751401da5).RenderTransform = (Transform)(object)val2;
			DoubleAnimation val3;
			switch (xc67c8a7775a13b36)
			{
			case DockSide.Bottom:
				val3 = ((!x5e31909294ddd6e5) ? x2210f59010c9420f(((FrameworkElement)xc30d39f751401da5).ActualHeight, 0.0, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.x4cee4d243a090514))) : x2210f59010c9420f(0.0, ((FrameworkElement)xc30d39f751401da5).ActualHeight, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.xdc97d870097de38e))));
				Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(TranslateTransform.YProperty));
				goto IL_000b;
			case DockSide.Top:
				val3 = ((!x5e31909294ddd6e5) ? x2210f59010c9420f(0.0 - ((FrameworkElement)xc30d39f751401da5).ActualHeight, 0.0, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.x4cee4d243a090514))) : x2210f59010c9420f(0.0, 0.0 - ((FrameworkElement)xc30d39f751401da5).ActualHeight, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.xdc97d870097de38e))));
				Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(TranslateTransform.YProperty));
				goto IL_000b;
			default:
				val3 = ((!x5e31909294ddd6e5) ? x2210f59010c9420f(((FrameworkElement)xc30d39f751401da5).ActualWidth, 0.0, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.x4cee4d243a090514))) : x2210f59010c9420f(0.0, ((FrameworkElement)xc30d39f751401da5).ActualWidth, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.xdc97d870097de38e))));
				Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(TranslateTransform.XProperty));
				goto IL_000b;
			case DockSide.Left:
				{
					val3 = (x5e31909294ddd6e5 ? x2210f59010c9420f(0.0, 0.0 - ((FrameworkElement)xc30d39f751401da5).ActualWidth, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.xdc97d870097de38e))) : x2210f59010c9420f(0.0 - ((FrameworkElement)xc30d39f751401da5).ActualWidth, 0.0, new Duration(TimeSpan.FromMilliseconds((double)x7f72cb59f44fe44c.x4cee4d243a090514))));
					Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(TranslateTransform.XProperty));
					if ((uint)((x5e31909294ddd6e5 ? 1 : 0) - (x5e31909294ddd6e5 ? 1 : 0)) < 0u)
					{
						break;
					}
					goto IL_000b;
				}
				IL_000b:
				if (!x5e31909294ddd6e5)
				{
					DoubleAnimation val4 = val3;
					CircleEase val5 = new CircleEase();
					((EasingFunctionBase)val5).EasingMode = (EasingMode)0;
					val4.EasingFunction = (IEasingFunction)(object)val5;
				}
				((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val3);
				Storyboard.SetTarget((Timeline)(object)val3, (DependencyObject)(object)val2);
				x8896b69cacefe5cb = val;
				x8896b69cacefe5cb.Begin();
				return;
			}
		}
	}

	private void x53cde82d34a241f8(bool x5e31909294ddd6e5)
	{
		((UIElement)xc30d39f751401da5).RenderTransform = null;
		((UIElement)xc30d39f751401da5).Opacity = 1.0;
		if (x7f72cb59f44fe44c.AnimationType == PopupAnimationType.Slide)
		{
			x1e44f625dac0cd46(x5e31909294ddd6e5);
		}
		else if (x7f72cb59f44fe44c.AnimationType == PopupAnimationType.Scale)
		{
			x872ada8a67177a17(x5e31909294ddd6e5);
		}
		else if (x7f72cb59f44fe44c.AnimationType == PopupAnimationType.Fade)
		{
			x7ffddb14704f7c69(x5e31909294ddd6e5);
		}
		else if (x7f72cb59f44fe44c.AnimationType == PopupAnimationType.Perspective)
		{
			x397318680bf7f600(x5e31909294ddd6e5);
		}
		else if (x7f72cb59f44fe44c.AnimationType == PopupAnimationType.Combined)
		{
			x397318680bf7f600(x5e31909294ddd6e5);
			x7ffddb14704f7c69(x5e31909294ddd6e5);
		}
		else
		{
			x8896b69cacefe5cb = null;
		}
		x36282b1dc14d7fcb = x5e31909294ddd6e5;
		if (x7f72cb59f44fe44c.AnimationType == PopupAnimationType.None)
		{
			xb67e60d5e478b652(null, null);
		}
	}

	internal void xfdcb6ed179ea138f(WindowGroup x2df2648551d39285)
	{
		if (x9d16564d12a2286b == null)
		{
			x9d16564d12a2286b = x2df2648551d39285;
			xbaed780003e504cf(x0b9c38731edfc369: false);
		}
	}

	internal void x14a318f01ef2c711(ToolWindow x76b3d9d2638e5ecd, bool x53c0846b47593790)
	{
		WindowGroup windowGroup = x76b3d9d2638e5ecd.WindowGroup;
		if (windowGroup == null || !x912336fa5a41a757.ContainsKey(windowGroup))
		{
			return;
		}
		if (x9d16564d12a2286b != null && x9d16564d12a2286b.SelectedWindow == x76b3d9d2638e5ecd)
		{
			if (x53c0846b47593790)
			{
				x76b3d9d2638e5ecd.x5b7f6ddd07ded8cd();
			}
			return;
		}
		if (x9d16564d12a2286b != null && (x8896b69cacefe5cb == null || !x36282b1dc14d7fcb))
		{
			xbaed780003e504cf(x0b9c38731edfc369: true);
		}
		if (x8896b69cacefe5cb != null)
		{
			x143dd346592a8ede = x76b3d9d2638e5ecd;
			x3fede136fade4325 = x53c0846b47593790;
			return;
		}
		windowGroup.SelectedWindow = x76b3d9d2638e5ecd;
		((UIElement)windowGroup).UpdateLayout();
		x9d16564d12a2286b = windowGroup;
		if (x53c0846b47593790)
		{
			x76b3d9d2638e5ecd.x5b7f6ddd07ded8cd();
		}
		x53cde82d34a241f8(x5e31909294ddd6e5: false);
	}

	internal void xbaed780003e504cf(bool x0b9c38731edfc369)
	{
		if (x9d16564d12a2286b != null)
		{
			if (x0b9c38731edfc369)
			{
				x9d16564d12a2286b = null;
			}
			else
			{
				x53cde82d34a241f8(x5e31909294ddd6e5: true);
			}
		}
	}

	internal Panel xa80062fda80ae044(WindowGroup x2df2648551d39285)
	{
		if (x912336fa5a41a757.ContainsKey(x2df2648551d39285))
		{
			return x912336fa5a41a757[x2df2648551d39285];
		}
		x912336fa5a41a757[x2df2648551d39285] = xa309d34a14d0b085(x2df2648551d39285);
		if (x24109e4b8f285cf0 != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)x24109e4b8f285cf0.Children).Add((UIElement)(object)x912336fa5a41a757[x2df2648551d39285]);
		}
		return x912336fa5a41a757[x2df2648551d39285];
	}

	internal void xaf92e3c82f3efd70(WindowGroup x2df2648551d39285)
	{
		if (x24109e4b8f285cf0 != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)x24109e4b8f285cf0.Children).Remove((UIElement)(object)x912336fa5a41a757[x2df2648551d39285]);
		}
		x912336fa5a41a757.Remove(x2df2648551d39285);
		if (x9d16564d12a2286b == x2df2648551d39285)
		{
			xbaed780003e504cf(x0b9c38731edfc369: true);
		}
	}

	private Panel xa309d34a14d0b085(WindowGroup x2df2648551d39285)
	{
		return (Panel)(object)new xa16ba37904519aba(xc67c8a7775a13b36);
	}
}
