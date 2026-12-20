using System;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "ResizeState", Name = "ResizeBoth")]
[TemplateVisualState(GroupName = "ResizeState", Name = "ResizeVertical")]
[TemplateVisualState(GroupName = "ResizeState", Name = "NoResize")]
public class RibbonPopup : ItemsControl
{
	public static readonly DependencyProperty SeparatorStyleProperty;

	public static readonly DependencyProperty ShouldDismissPopupProperty;

	public static readonly DependencyProperty ResizeModeProperty;

	private FrameworkElement x0fc6b7206342f300;

	private xb7f2291f91189b00 x68b3383e4808a3c6 = xb7f2291f91189b00.x8283aa471a6e403a;

	private bool x12f8e3199076f578;

	private bool x79f25a531eefa481;

	private Control xed9e3ae01ca0869e;

	private FrameworkElement x60f167ea4f25a56f;

	private x5a5dcc307520b657 x994a9602357c9585;

	private EventHandler x01083155b71cc2ca;

	private EventHandler x289bf94a509dd84c;

	private EventHandler<BeforeOpenEventArgs> x0d4736de1cb7fd24;

	[Category("Common Properties")]
	public GalleryResizeMode ResizeMode
	{
		get
		{
			return (GalleryResizeMode)((DependencyObject)this).GetValue(ResizeModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ResizeModeProperty, (object)value);
		}
	}

	public Style SeparatorStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Style)((DependencyObject)this).GetValue(SeparatorStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SeparatorStyleProperty, (object)value);
		}
	}

	internal FrameworkElement xbf67b2300c37ccd6
	{
		get
		{
			return x60f167ea4f25a56f;
		}
		set
		{
			x60f167ea4f25a56f = value;
		}
	}

	internal Control x3fee0986be46023d
	{
		get
		{
			return xed9e3ae01ca0869e;
		}
		set
		{
			if (value != xed9e3ae01ca0869e)
			{
				if (xed9e3ae01ca0869e != null && xed9e3ae01ca0869e is MenuItem menuItem)
				{
					menuItem.x10227885e4764dc3 = false;
				}
				xed9e3ae01ca0869e = value;
				if (xed9e3ae01ca0869e != null && xed9e3ae01ca0869e is MenuItem menuItem2)
				{
					menuItem2.x10227885e4764dc3 = true;
				}
			}
		}
	}

	public bool IsOpen
	{
		get
		{
			return x79f25a531eefa481;
		}
		internal set
		{
			if (value != x79f25a531eefa481)
			{
				x79f25a531eefa481 = value;
				if (value)
				{
					OnOpened(EventArgs.Empty);
				}
				else
				{
					OnClosed(EventArgs.Empty);
				}
			}
		}
	}

	internal bool x0c052183fef7d337
	{
		get
		{
			return x12f8e3199076f578;
		}
		set
		{
			x12f8e3199076f578 = value;
		}
	}

	internal xb7f2291f91189b00 x0fafce58eb0494ae
	{
		get
		{
			return x68b3383e4808a3c6;
		}
		set
		{
			x68b3383e4808a3c6 = value;
		}
	}

	internal FrameworkElement x7f6185ee21056a36
	{
		get
		{
			return x0fc6b7206342f300;
		}
		set
		{
			if (value != x0fc6b7206342f300)
			{
				if (x0fc6b7206342f300 != null)
				{
					x0fc6b7206342f300.LayoutUpdated -= x7de3692a8f581ddd;
				}
				x0fc6b7206342f300 = value;
				if (x0fc6b7206342f300 != null)
				{
					x0fc6b7206342f300.LayoutUpdated += x7de3692a8f581ddd;
				}
				if (IsOpen)
				{
					x870fd9e9e2051cb5.x9834ddb0e0bd5996.xa3d67626f8dfea9e(x225aac3187b6dc21: false);
				}
			}
		}
	}

	public event EventHandler Opened
	{
		add
		{
			EventHandler eventHandler = x01083155b71cc2ca;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x01083155b71cc2ca, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = x01083155b71cc2ca;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x01083155b71cc2ca, value2, eventHandler2);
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

	public event EventHandler<BeforeOpenEventArgs> BeforeOpen
	{
		add
		{
			EventHandler<BeforeOpenEventArgs> eventHandler = x0d4736de1cb7fd24;
			EventHandler<BeforeOpenEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<BeforeOpenEventArgs> value2 = (EventHandler<BeforeOpenEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x0d4736de1cb7fd24, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<BeforeOpenEventArgs> eventHandler = x0d4736de1cb7fd24;
			EventHandler<BeforeOpenEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<BeforeOpenEventArgs> value2 = (EventHandler<BeforeOpenEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x0d4736de1cb7fd24, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static RibbonPopup()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		SeparatorStyleProperty = DependencyProperty.Register("SeparatorStyle", typeof(Style), typeof(RibbonPopup), new PropertyMetadata((PropertyChangedCallback)null));
		ShouldDismissPopupProperty = DependencyProperty.RegisterAttached("ShouldDismissPopup", typeof(bool), typeof(RibbonPopup), new PropertyMetadata((object)true));
		ResizeModeProperty = DependencyProperty.Register("ResizeMode", typeof(GalleryResizeMode), typeof(RibbonPopup), new PropertyMetadata((object)GalleryResizeMode.None, (PropertyChangedCallback)xa12607c6700a91e6));
	}

	public RibbonPopup()
	{
		base.DefaultStyleKey = typeof(RibbonPopup);
		x994a9602357c9585 = new x5a5dcc307520b657(this);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		x994a9602357c9585.xada728eaff923b85 = null;
		x994a9602357c9585.xada728eaff923b85 = base.GetTemplateChild("Thumb") as Splitter;
		xa2a2c9927526eeca();
	}

	private void xa2a2c9927526eeca()
	{
		if (ResizeMode == GalleryResizeMode.HorizontalAndVertical)
		{
			VisualStateManager.GoToState((Control)(object)this, "ResizeBoth", false);
		}
		else if (ResizeMode == GalleryResizeMode.Vertical)
		{
			VisualStateManager.GoToState((Control)(object)this, "ResizeVertical", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NoResize", false);
		}
	}

	protected internal virtual void OnBeforeOpen(BeforeOpenEventArgs e)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (x0d4736de1cb7fd24 != null)
		{
			x0d4736de1cb7fd24(this, e);
		}
		if (!e.Cancel)
		{
			FrameworkElement val = x7f6185ee21056a36;
			Control val2 = (Control)(object)((val is Control) ? val : null);
			if (val2 != null)
			{
				((Control)this).FontFamily = val2.FontFamily;
				((Control)this).FontWeight = val2.FontWeight;
				((Control)this).FontSize = val2.FontSize;
				((Control)this).FontStretch = val2.FontStretch;
				((Control)this).FontStyle = val2.FontStyle;
			}
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		e.Handled = true;
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		e.Handled = true;
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		if (element is Separator separator && ((FrameworkElement)separator).Style == null)
		{
			((FrameworkElement)separator).Style = SeparatorStyle;
		}
	}

	protected virtual void OnOpened(EventArgs e)
	{
		if (x01083155b71cc2ca != null)
		{
			x01083155b71cc2ca(this, e);
		}
	}

	protected virtual void OnClosed(EventArgs e)
	{
		if (x289bf94a509dd84c != null)
		{
			x289bf94a509dd84c(this, e);
		}
	}

	protected internal virtual bool CanShow()
	{
		return ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count != 0;
	}

	internal RibbonPopup x65c1261f23c205b0()
	{
		object obj;
		if (xbf67b2300c37ccd6 == null)
		{
			DependencyObject parent = ((FrameworkElement)this).Parent;
			obj = ((parent is FrameworkElement) ? parent : null);
		}
		else
		{
			obj = xbf67b2300c37ccd6;
		}
		FrameworkElement val = (FrameworkElement)obj;
		if (val == null)
		{
			val = x7f6185ee21056a36;
		}
		FrameworkElement val2 = val;
		while (val2 != null)
		{
			if (val2 is RibbonPopup result)
			{
				return result;
			}
			if (xbf67b2300c37ccd6 != val2 && val2 is x1472d9de520d1111 x1472d9de520d1112)
			{
				RibbonPopup ribbonPopup = x1472d9de520d1112.x4317de8e0a33f047(this);
				if (ribbonPopup != null)
				{
					return ribbonPopup;
				}
			}
			DependencyObject parent2 = val2.Parent;
			val2 = (FrameworkElement)(object)((parent2 is FrameworkElement) ? parent2 : null);
		}
		return null;
	}

	internal static RibbonPopup xea913c34fcf31308(UIElement x4bbc2c453c470189)
	{
		UIElement val = x4bbc2c453c470189;
		while (val != null)
		{
			if (val is RibbonPopup result)
			{
				return result;
			}
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return null;
	}

	internal bool x30e5319feda27222()
	{
		((Control)this).IsTabStop = true;
		x3fee0986be46023d = null;
		return ((Control)this).Focus();
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		if (e.OriginalSource == this)
		{
			((Control)this).IsTabStop = false;
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		object originalSource = e.OriginalSource;
		Control val = (Control)((originalSource is Control) ? originalSource : null);
		if (val != null && (object)val != this && xea913c34fcf31308((UIElement)(object)val) == this)
		{
			x3fee0986be46023d = val;
		}
	}

	private void x7de3692a8f581ddd(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (IsOpen && ((UIElement)x7f6185ee21056a36).RenderSize == new Size(0.0, 0.0) && x870fd9e9e2051cb5.x9834ddb0e0bd5996.x8c84b6fad60c11f5)
		{
			x870fd9e9e2051cb5.x9834ddb0e0bd5996.xa3d67626f8dfea9e(x225aac3187b6dc21: false);
		}
	}

	private static void xa12607c6700a91e6(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonPopup ribbonPopup = (RibbonPopup)(object)x4bbc2c453c470189;
		ribbonPopup.xa2a2c9927526eeca();
	}

	public static void CollapseAll()
	{
		x870fd9e9e2051cb5.x9834ddb0e0bd5996.xa3d67626f8dfea9e(x225aac3187b6dc21: false);
	}

	public static void SetShouldDismissPopup(UIElement element, bool value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(ShouldDismissPopupProperty, (object)value);
	}

	public static bool GetShouldDismissPopup(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (bool)((DependencyObject)element).GetValue(ShouldDismissPopupProperty);
	}
}
