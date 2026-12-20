using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Divelements.SandDock.InteractiveDocking;

namespace Divelements.SandDock.Primitives;

[TemplateVisualState(GroupName = "ImageState", Name = "HasImage")]
[TemplateVisualState(GroupName = "ImageState", Name = "NoImage")]
[TemplateVisualState(GroupName = "CommonStates", Name = "NotSelected")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Selected")]
[TemplateVisualState(GroupName = "CommonStates", Name = "MouseOver")]
[TemplateVisualState(GroupName = "AllowCloseState", Name = "AllowClose")]
[TemplateVisualState(GroupName = "AllowCloseState", Name = "DenyClose")]
public abstract class WindowTab : Control
{
	public static readonly DependencyProperty WindowProperty;

	public static readonly DependencyProperty IsSelectedProperty;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty ImageProperty;

	private bool x5efe90d754601b85;

	private bool xc8eedd8a6b0b8f11 = true;

	private DateTime x0e6b6dd6c88ef50c;

	private Point x9820a8b63818d22d = new Point(-1.0, -1.0);

	private DispatcherTimer x420067493d7ebb36;

	private Button x2e60aaa15fd6f539;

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
				x14afaf5465f39ca2();
			}
		}
	}

	public ImageSource Image
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageProperty, (object)value);
		}
	}

	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TextProperty);
		}
		internal set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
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
				SetCommonVisualState();
				if (value)
				{
					xc5466382afbbbcf6.Start();
				}
				else
				{
					xc5466382afbbbcf6.Stop();
				}
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSelectedProperty);
		}
		internal set
		{
			((DependencyObject)this).SetValue(IsSelectedProperty, (object)value);
		}
	}

	private DispatcherTimer xc5466382afbbbcf6
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			if (x420067493d7ebb36 == null)
			{
				x420067493d7ebb36 = new DispatcherTimer();
				x420067493d7ebb36.Interval = TimeSpan.FromMilliseconds(500.0);
				x420067493d7ebb36.Tick += xa614dc96fe288d95;
			}
			return x420067493d7ebb36;
		}
	}

	public ToolWindow Window
	{
		get
		{
			return (ToolWindow)((DependencyObject)this).GetValue(WindowProperty);
		}
		internal set
		{
			((DependencyObject)this).SetValue(WindowProperty, (object)value);
		}
	}

	static WindowTab()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		WindowProperty = DependencyProperty.Register("Window", typeof(ToolWindow), typeof(WindowTab), new PropertyMetadata((object)null, (PropertyChangedCallback)x7f8f4b9094788c8f));
		IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(WindowTab), new PropertyMetadata((object)false, (PropertyChangedCallback)x145cb8eba952d57b));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(WindowTab), new PropertyMetadata((object)string.Empty));
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(WindowTab), new PropertyMetadata((object)null, (PropertyChangedCallback)xa339a7c089e7917d));
	}

	protected WindowTab(ToolWindow window)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Window = window;
	}

	public override void OnApplyTemplate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (x2e60aaa15fd6f539 != null)
		{
			((ButtonBase)x2e60aaa15fd6f539).Click -= xdd48295b5bffb9a8;
		}
		DependencyObject templateChild = base.GetTemplateChild("CloseButton");
		x2e60aaa15fd6f539 = (Button)(object)((templateChild is Button) ? templateChild : null);
		if (x2e60aaa15fd6f539 != null)
		{
			((ButtonBase)x2e60aaa15fd6f539).Click += xdd48295b5bffb9a8;
		}
		SetCommonVisualState();
		SetLocationVisualState();
		x3f9b2b3ce85e6742();
		x14afaf5465f39ca2();
	}

	private void x14afaf5465f39ca2()
	{
		if (!AllowClose)
		{
			VisualStateManager.GoToState((Control)(object)this, "DenyClose", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "AllowClose", false);
		}
	}

	private void x3f9b2b3ce85e6742()
	{
		if (Image != null)
		{
			VisualStateManager.GoToState((Control)(object)this, "HasImage", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NoImage", false);
		}
	}

	private void xdd48295b5bffb9a8(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (Window != null)
		{
			Window.Close();
		}
	}

	protected internal abstract void SetLocationVisualState();

	protected internal virtual void SetCommonVisualState()
	{
		if (IsSelected)
		{
			VisualStateManager.GoToState((Control)(object)this, "Selected", false);
		}
		else if (x41b6f11561b31448)
		{
			VisualStateManager.GoToState((Control)(object)this, "MouseOver", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NotSelected", false);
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

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		if (x9820a8b63818d22d != new Point(-1.0, -1.0))
		{
			Rect val = new Rect(x9820a8b63818d22d.X - 4.0, x9820a8b63818d22d.Y - 4.0, 8.0, 8.0);
			if (!val.Contains(e.GetPosition((UIElement)(object)this)) && Window != null && Window.DockSite != null && !Window.WindowGroup.IsCollapsed)
			{
				DockingManager dockingManager = new DockingManager(Window.DockSite, Window);
				dockingManager.Start();
			}
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonDown(e);
		if (Window != null)
		{
			x9820a8b63818d22d = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
			if (DateTime.Now > x0e6b6dd6c88ef50c.AddMilliseconds(500.0))
			{
				Window.x6d1b64d6c637a91d(x53c0846b47593790: true);
				e.Handled = true;
				x0e6b6dd6c88ef50c = DateTime.Now;
			}
			else
			{
				Window.xc963cde607f738d0();
				e.Handled = true;
			}
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonUp(e);
		x9820a8b63818d22d = new Point(-1.0, -1.0);
	}

	private void xa614dc96fe288d95(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		xc5466382afbbbcf6.Stop();
		if (Window != null && !Window.IsPinned)
		{
			Window.Open(WindowOpenMethod.OpenSelect);
		}
	}

	private static void xa339a7c089e7917d(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowTab windowTab = (WindowTab)(object)x4bbc2c453c470189;
		windowTab.x3f9b2b3ce85e6742();
	}

	private static void x145cb8eba952d57b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowTab windowTab = (WindowTab)(object)x4bbc2c453c470189;
		if ((bool)xfbf34718e704c6bc.NewValue)
		{
			Canvas.SetZIndex((UIElement)(object)windowTab, 1);
		}
		else
		{
			Canvas.SetZIndex((UIElement)(object)windowTab, 0);
		}
		windowTab.SetCommonVisualState();
	}

	private static void x7f8f4b9094788c8f(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowTab windowTab = (WindowTab)(object)x4bbc2c453c470189;
		if (windowTab.Window == null)
		{
			((DependencyObject)windowTab).ClearValue(IsSelectedProperty);
		}
	}
}
