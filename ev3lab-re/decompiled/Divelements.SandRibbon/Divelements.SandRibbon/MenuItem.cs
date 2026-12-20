using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "InteractionState", Name = "Disabled")]
[TemplateVisualState(GroupName = "PopupState", Name = "HasPopup")]
[TemplateVisualState(GroupName = "PopupState", Name = "NoPopup")]
[TemplateVisualState(GroupName = "InteractionState", Name = "Normal")]
[TemplateVisualState(GroupName = "CheckState", Name = "Checked")]
[TemplateVisualState(GroupName = "CheckState", Name = "Unchecked")]
[TemplateVisualState(GroupName = "InteractionState", Name = "Highlighted")]
public class MenuItem : RibbonControl, IRibbonPopupHost
{
	public static readonly DependencyProperty IsCheckedProperty;

	public static readonly DependencyProperty ImageProperty;

	public static readonly DependencyProperty TextProperty;

	private Highlighter x8bc13199655a66cc;

	private FrameworkElement x8f206f34897a7d65;

	private bool x5efe90d754601b85;

	private bool x448f372ec5fcdc09;

	private bool x1634974320922ecd;

	private RibbonPopup xd70b090e3181abff;

	private DispatcherTimer x1805aba7e524cd5e;

	public RibbonPopup Popup
	{
		get
		{
			return xd70b090e3181abff;
		}
		set
		{
			if (value != xd70b090e3181abff)
			{
				if (xd70b090e3181abff != null)
				{
					xd70b090e3181abff.x7f6185ee21056a36 = null;
				}
				xd70b090e3181abff = value;
				if (((ContentControl)this).Content != value)
				{
					((ContentControl)this).Content = value;
				}
				x08f177d8397affc2();
				if (xd70b090e3181abff != null)
				{
					xd70b090e3181abff.x7f6185ee21056a36 = (FrameworkElement)(object)this;
					xd70b090e3181abff.x0fafce58eb0494ae = xb7f2291f91189b00.xd5f2f8fda634e536;
				}
			}
		}
	}

	private bool xd11e48497dedee79
	{
		get
		{
			return x448f372ec5fcdc09;
		}
		set
		{
			if (value != x448f372ec5fcdc09)
			{
				x448f372ec5fcdc09 = value;
				xa28d039c1af38699();
			}
		}
	}

	public bool IsMouseOver
	{
		get
		{
			return x5efe90d754601b85;
		}
		private set
		{
			if (value != x5efe90d754601b85)
			{
				x5efe90d754601b85 = value;
				xa28d039c1af38699();
			}
		}
	}

	internal bool x10227885e4764dc3
	{
		get
		{
			return x1634974320922ecd;
		}
		set
		{
			if (value != x1634974320922ecd)
			{
				x1634974320922ecd = value;
				xa28d039c1af38699();
			}
		}
	}

	public bool IsChecked
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsCheckedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsCheckedProperty, (object)value);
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
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	static MenuItem()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(MenuItem), new PropertyMetadata((object)false, (PropertyChangedCallback)xbd5041fdab5dbb9b));
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(MenuItem), new PropertyMetadata((object)null, (PropertyChangedCallback)xa339a7c089e7917d));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(MenuItem), new PropertyMetadata((object)string.Empty));
	}

	public MenuItem()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(MenuItem);
		x1805aba7e524cd5e = new DispatcherTimer();
		x1805aba7e524cd5e.Interval = TimeSpan.FromMilliseconds(500.0);
		x1805aba7e524cd5e.Tick += xbc38861e715cf23d;
		((Control)this).IsEnabledChanged += x0c08914766ff435a;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		x8bc13199655a66cc = base.GetTemplateChild("Highlighter") as Highlighter;
		DependencyObject templateChild = base.GetTemplateChild("CheckMark");
		x8f206f34897a7d65 = (FrameworkElement)(object)((templateChild is FrameworkElement) ? templateChild : null);
		xa28d039c1af38699();
		x08f177d8397affc2();
		xcf0db8ba16c63541();
	}

	private void xcf0db8ba16c63541()
	{
		if (IsChecked)
		{
			VisualStateManager.GoToState((Control)(object)this, "Checked", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Unchecked", false);
		}
		if (x8f206f34897a7d65 != null)
		{
			((UIElement)x8f206f34897a7d65).Visibility = ((!IsChecked || Image != null) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void x08f177d8397affc2()
	{
		if (Popup != null)
		{
			VisualStateManager.GoToState((Control)(object)this, "HasPopup", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NoPopup", false);
		}
	}

	private void x0c08914766ff435a(object xe0292b9ed559da7d, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		xa28d039c1af38699();
	}

	private void xa28d039c1af38699()
	{
		if (x8bc13199655a66cc != null)
		{
			if (IsMouseOver || xd11e48497dedee79 || x10227885e4764dc3)
			{
				x8bc13199655a66cc.InteractionState = InteractionState.Hot;
			}
			else
			{
				x8bc13199655a66cc.InteractionState = InteractionState.Normal;
			}
		}
		if (!((Control)this).IsEnabled)
		{
			VisualStateManager.GoToState((Control)(object)this, "Disabled", true);
		}
		else if (IsMouseOver || xd11e48497dedee79 || x10227885e4764dc3)
		{
			VisualStateManager.GoToState((Control)(object)this, "Highlighted", true);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Normal", true);
		}
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		base.OnContentChanged(oldContent, newContent);
		if (newContent is RibbonPopup popup)
		{
			Popup = popup;
		}
		else
		{
			Popup = null;
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if (255 == 0)
		{
			goto IL_0092;
		}
		Control val = default;
		if ((int)e.Key != 16 || Popup == null)
		{
			if ((int)e.Key != 14)
			{
				goto IL_00f7;
			}
			RibbonPopup ribbonPopup = RibbonPopup.xea913c34fcf31308((UIElement)(object)this);
			if (ribbonPopup != null && ribbonPopup.x7f6185ee21056a36 is MenuItem)
			{
				x870fd9e9e2051cb5.x9834ddb0e0bd5996.x750e7b9237652fc1();
				e.Handled = true;
			}
		}
		else
		{
			e.Handled = true;
			if (Popup.IsOpen)
			{
				val = x3026cf77c8dbd10f.xe168d5971a933ae9((UIElement)(object)Popup, xf2aa6a83af71384e: false);
				goto IL_0092;
			}
			xe7f1ba969defd20b(xc8051b100df41d07: true);
		}
		goto IL_0016;
		IL_0092:
		if (val != null)
		{
			if (8 == 0)
			{
				goto IL_00f7;
			}
			val.Focus();
		}
		goto IL_0016;
		IL_00f7:
		if (!e.Handled && (int)e.Key == 3)
		{
			OnActivate(new ActivateEventArgs(ActivationMethod.Keyboard));
			e.Handled = true;
		}
		goto IL_0016;
		IL_0016:
		RibbonPopup ribbonPopup2 = RibbonPopup.xea913c34fcf31308((UIElement)(object)this);
		if (!e.Handled && ribbonPopup2 != null)
		{
			if ((int)e.Key == 17)
			{
				e.Handled = x0df1d1473db3ebae.x5733d59eab84bc62((UIElement)(object)ribbonPopup2);
				return;
			}
			if ((int)e.Key == 15)
			{
				e.Handled = x0df1d1473db3ebae.xe9353be3ab374c01((UIElement)(object)ribbonPopup2);
				return;
			}
			if ((int)e.Key == 16)
			{
				e.Handled = x0df1d1473db3ebae.xc12b9374d2082ce5((UIElement)(object)ribbonPopup2);
				return;
			}
			if ((int)e.Key == 14)
			{
				e.Handled = x0df1d1473db3ebae.xbd044d055be01202((UIElement)(object)ribbonPopup2);
				if (0 == 0)
				{
					return;
				}
				goto IL_0092;
			}
		}
	}

	protected virtual void TriggerLivePreview()
	{
		xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xf69dc13caec6ec0f((UIElement)(object)this, null);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		xd11e48497dedee79 = true;
		xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xf69dc13caec6ec0f((UIElement)(object)this, null);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		xd11e48497dedee79 = false;
		IsMouseOver = false;
		xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xc41542615cddb5dc();
	}

	private bool xe7f1ba969defd20b(bool xc8051b100df41d07)
	{
		if (Popup != null)
		{
			return x870fd9e9e2051cb5.x9834ddb0e0bd5996.xe7f1ba969defd20b(Popup, xc301afa072787492: false, xc8051b100df41d07 ? LaunchPopupFocusAction.FocusFirstItem : LaunchPopupFocusAction.FocusPopup);
		}
		return false;
	}

	protected override void OnActivate(ActivateEventArgs e)
	{
		if (Popup != null)
		{
			xe7f1ba969defd20b(e.ActivationMethod == ActivationMethod.Keyboard);
		}
		else
		{
			base.OnActivate(e);
		}
	}

	private void xbc38861e715cf23d(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x1805aba7e524cd5e.Stop();
		if (Popup != null)
		{
			xe7f1ba969defd20b(xc8051b100df41d07: false);
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		e.Handled = true;
		if (Popup != null)
		{
			xe7f1ba969defd20b(xc8051b100df41d07: false);
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		e.Handled = true;
		if (Popup == null)
		{
			OnActivate(new ActivateEventArgs(ActivationMethod.Mouse));
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		IsMouseOver = true;
		if (Popup == null || !Popup.IsOpen)
		{
			x37c5a2fced89ba7c();
		}
	}

	private void x37c5a2fced89ba7c()
	{
		if (!xd11e48497dedee79 && x870fd9e9e2051cb5.x9834ddb0e0bd5996.x8c84b6fad60c11f5)
		{
			RibbonPopup ribbonPopup = RibbonPopup.xea913c34fcf31308((UIElement)(object)this);
			if (ribbonPopup != null)
			{
				((Control)this).Focus();
			}
		}
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		IsMouseOver = true;
		x37c5a2fced89ba7c();
		if (Popup != null)
		{
			x1805aba7e524cd5e.Start();
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		IsMouseOver = false;
		x1805aba7e524cd5e.Stop();
		if (xd11e48497dedee79 && x870fd9e9e2051cb5.x9834ddb0e0bd5996.x8c84b6fad60c11f5)
		{
			RibbonPopup.xea913c34fcf31308((UIElement)(object)this)?.x30e5319feda27222();
		}
	}

	private static void xbd5041fdab5dbb9b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		MenuItem menuItem = (MenuItem)(object)x4bbc2c453c470189;
		menuItem.xcf0db8ba16c63541();
	}

	private static void xa339a7c089e7917d(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		MenuItem menuItem = (MenuItem)(object)x4bbc2c453c470189;
		if (menuItem.IsChecked)
		{
			menuItem.xcf0db8ba16c63541();
		}
	}
}
