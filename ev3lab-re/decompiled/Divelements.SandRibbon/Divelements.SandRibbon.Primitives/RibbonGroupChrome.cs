using System;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Divelements.SandRibbon.Primitives;

[TemplateVisualState(GroupName = "InteractionState", Name = "Pushed")]
[TemplateVisualState(GroupName = "InteractionState", Name = "MouseOver")]
[TemplateVisualState(GroupName = "SizeState", Name = "Collapsed")]
[TemplateVisualState(GroupName = "InteractionState", Name = "Normal")]
[TemplateVisualState(GroupName = "DialogLauncherState", Name = "HideDialogLauncher")]
[TemplateVisualState(GroupName = "SizeState", Name = "Expanded")]
[TemplateVisualState(GroupName = "DialogLauncherState", Name = "ShowDialogLauncher")]
public class RibbonGroupChrome : ContentControl
{
	public static readonly DependencyProperty ShowDialogLauncherProperty;

	public static readonly DependencyProperty HeaderProperty;

	private EventHandler x8716b3ca5aeff004;

	private Button xb109bd2ba4521d67;

	private bool x5efe90d754601b85;

	private bool x0710dfb4177fc0c6;

	private bool xefa90c03128e1e24;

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
				xfbdb66bdf70fc6c0(x1b44719614d9d99a: true);
			}
		}
	}

	public bool IsCollapsed
	{
		get
		{
			return x0710dfb4177fc0c6;
		}
		set
		{
			if (value != x0710dfb4177fc0c6)
			{
				x0710dfb4177fc0c6 = value;
				xa717d6e4d4fc8897();
			}
		}
	}

	public bool IsPushed
	{
		get
		{
			return xefa90c03128e1e24;
		}
		set
		{
			if (value != xefa90c03128e1e24)
			{
				xefa90c03128e1e24 = value;
				xfbdb66bdf70fc6c0(x1b44719614d9d99a: true);
			}
		}
	}

	[Category("Common Properties")]
	public bool ShowDialogLauncher
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowDialogLauncherProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowDialogLauncherProperty, (object)value);
		}
	}

	public string Header
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(HeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderProperty, (object)value);
		}
	}

	public event EventHandler LaunchDialog
	{
		add
		{
			EventHandler eventHandler = x8716b3ca5aeff004;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x8716b3ca5aeff004, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = x8716b3ca5aeff004;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x8716b3ca5aeff004, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static RibbonGroupChrome()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		ShowDialogLauncherProperty = DependencyProperty.Register("ShowDialogLauncher", typeof(bool), typeof(RibbonGroupChrome), new PropertyMetadata((object)false, (PropertyChangedCallback)xdae3724afe8818cc));
		HeaderProperty = DependencyProperty.Register("Header", typeof(string), typeof(RibbonGroupChrome), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x8919dbeb63d419a7));
	}

	public RibbonGroupChrome()
	{
		base.DefaultStyleKey = typeof(RibbonGroupChrome);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (xb109bd2ba4521d67 != null)
		{
			xb109bd2ba4521d67.Activate -= x27c385439237f5a9;
		}
		xb109bd2ba4521d67 = base.GetTemplateChild("DialogLauncher") as Button;
		if (xb109bd2ba4521d67 != null)
		{
			xb109bd2ba4521d67.Activate += x27c385439237f5a9;
		}
		xfbdb66bdf70fc6c0(x1b44719614d9d99a: false);
		x0793f49138f7bd1c();
		xa717d6e4d4fc8897();
	}

	private void x27c385439237f5a9(object xe0292b9ed559da7d, ActivateEventArgs xfbf34718e704c6bc)
	{
		OnLaunchDialog(xfbf34718e704c6bc);
	}

	protected virtual void OnLaunchDialog(EventArgs e)
	{
		if (x8716b3ca5aeff004 != null)
		{
			x8716b3ca5aeff004(this, e);
		}
	}

	private void xa717d6e4d4fc8897()
	{
		if (IsCollapsed)
		{
			VisualStateManager.GoToState((Control)(object)this, "Collapsed", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Expanded", false);
		}
	}

	private void xfbdb66bdf70fc6c0(bool x1b44719614d9d99a)
	{
		if (IsPushed)
		{
			VisualStateManager.GoToState((Control)(object)this, "Pushed", x1b44719614d9d99a);
		}
		else if (x41b6f11561b31448)
		{
			VisualStateManager.GoToState((Control)(object)this, "MouseOver", x1b44719614d9d99a);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Normal", x1b44719614d9d99a);
		}
	}

	private void x0793f49138f7bd1c()
	{
		if (ShowDialogLauncher)
		{
			VisualStateManager.GoToState((Control)(object)this, "ShowDialogLauncher", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "HideDialogLauncher", false);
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

	private static void xdae3724afe8818cc(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonGroupChrome ribbonGroupChrome = (RibbonGroupChrome)(object)x4bbc2c453c470189;
		ribbonGroupChrome.x0793f49138f7bd1c();
	}

	private static void x8919dbeb63d419a7(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		_ = (RibbonGroupChrome)(object)x4bbc2c453c470189;
	}
}
