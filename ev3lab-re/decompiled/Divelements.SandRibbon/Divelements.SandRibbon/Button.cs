using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "SplitState", Name = "VSplitRight")]
[TemplateVisualState(GroupName = "SplitState", Name = "VSplitLeft")]
[TemplateVisualState(GroupName = "SplitState", Name = "NoSplit")]
[TemplateVisualState(GroupName = "SplitState", Name = "HSplitTop")]
[TemplateVisualState(GroupName = "ContentState", Name = "ContentOnly")]
[TemplateVisualState(GroupName = "ContentState", Name = "TextOnly")]
[TemplateVisualState(GroupName = "SplitState", Name = "HSplitBottom")]
[TemplateVisualState(GroupName = "InteractionState", Name = "Disabled")]
[TemplateVisualState(GroupName = "PopupState", Name = "HasPopup")]
[TemplateVisualState(GroupName = "PopupState", Name = "NoPopup")]
[TemplateVisualState(GroupName = "InteractionState", Name = "Pressed")]
[TemplateVisualState(GroupName = "ContentState", Name = "ContentTextRight")]
[TemplateVisualState(GroupName = "ContentState", Name = "ContentTextBottom")]
[TemplateVisualState(GroupName = "InteractionState", Name = "Normal")]
[TemplateVisualState(GroupName = "InteractionState", Name = "MouseOver")]
[TemplateVisualState(GroupName = "DropDownState", Name = "BottomDropDown")]
[TemplateVisualState(GroupName = "DropDownState", Name = "NoDropDown")]
[TemplateVisualState(GroupName = "DropDownState", Name = "SideDropDown")]
public class Button : RibbonControl, IVariantAwareControl, IRibbonPopupHost
{
	public static readonly DependencyProperty IsCheckedProperty;

	public static readonly DependencyProperty LargeImageProperty;

	public static readonly DependencyProperty SmallImageProperty;

	public static readonly DependencyProperty SizeProperty;

	public static readonly DependencyProperty CollapseToMediumProperty;

	public static readonly DependencyProperty CollapseToSmallProperty;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty DisplayTextProperty;

	public static readonly DependencyProperty DisplayText2Property;

	public static readonly DependencyProperty IsSplitProperty;

	private Highlighter x8bc13199655a66cc;

	private Image xd616c33107c262ec;

	private ContentPresenter xdb486b191df25082;

	private bool x5efe90d754601b85;

	private bool xefa90c03128e1e24;

	private bool x223f5986af319a89;

	private bool xe5a028b607e88f91;

	private bool xf9fa09dd5155adcf = true;

	private bool x24bb4558f40255e9 = true;

	private bool x448f372ec5fcdc09;

	private bool xfbaccbc31e2f2ae0;

	private ButtonSize xe4639232b62917b7 = ButtonSize.Medium;

	private RibbonGroupVariant x28b7cf2bb4684554;

	private AutoCheckMode x7e9bb25e406d5f2b;

	private RibbonPopup xd70b090e3181abff;

	[Category("Activation")]
	public bool IsSplit
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSplitProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSplitProperty, (object)value);
		}
	}

	public RibbonPopup Popup
	{
		get
		{
			return xd70b090e3181abff;
		}
		set
		{
			if (value == xd70b090e3181abff)
			{
				return;
			}
			if (xd70b090e3181abff != null)
			{
				if ((object)xd70b090e3181abff.x7f6185ee21056a36 == this)
				{
					xd70b090e3181abff.x7f6185ee21056a36 = null;
				}
				xd70b090e3181abff.Opened -= x7d6c7a6a5493fa9e;
				xd70b090e3181abff.Closed -= x7d6c7a6a5493fa9e;
				if (((ContentControl)this).Content == xd70b090e3181abff)
				{
					((ContentControl)this).Content = null;
				}
			}
			xd70b090e3181abff = value;
			if (xd70b090e3181abff != null)
			{
				if (xd70b090e3181abff.x7f6185ee21056a36 == null)
				{
					xd70b090e3181abff.x7f6185ee21056a36 = (FrameworkElement)(object)this;
				}
				xd70b090e3181abff.Opened += x7d6c7a6a5493fa9e;
				xd70b090e3181abff.Closed += x7d6c7a6a5493fa9e;
				if (((ContentControl)this).Content == null && ((FrameworkElement)xd70b090e3181abff).Parent == null)
				{
					((ContentControl)this).Content = xd70b090e3181abff;
				}
			}
			x08f177d8397affc2();
			x0f24f30f1def8221();
			x889ec73cb6731f26();
			x99b3b548c6406ea4();
		}
	}

	[Category("Activation")]
	public AutoCheckMode AutoCheck
	{
		get
		{
			return x7e9bb25e406d5f2b;
		}
		set
		{
			x7e9bb25e406d5f2b = value;
		}
	}

	[Category("Common")]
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

	public string DisplayText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(DisplayTextProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(DisplayTextProperty, (object)value);
		}
	}

	public string DisplayText2
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(DisplayText2Property);
		}
		private set
		{
			((DependencyObject)this).SetValue(DisplayText2Property, (object)value);
		}
	}

	private ButtonSize x33b9d351396f0e2f
	{
		get
		{
			return xe4639232b62917b7;
		}
		set
		{
			if (value != xe4639232b62917b7)
			{
				xe4639232b62917b7 = value;
				x723b5883ff53b67d();
				x6c784609a27d3e91();
				x6a113a6508ec8c43();
				x889ec73cb6731f26();
			}
		}
	}

	[Category("Common")]
	public ButtonSize Size
	{
		get
		{
			return (ButtonSize)((DependencyObject)this).GetValue(SizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SizeProperty, (object)value);
		}
	}

	[Category("Ribbon Resizing")]
	public CollapseThreshold CollapseToMedium
	{
		get
		{
			return (CollapseThreshold)((DependencyObject)this).GetValue(CollapseToMediumProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CollapseToMediumProperty, (object)value);
		}
	}

	[Category("Ribbon Resizing")]
	public CollapseThreshold CollapseToSmall
	{
		get
		{
			return (CollapseThreshold)((DependencyObject)this).GetValue(CollapseToSmallProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CollapseToSmallProperty, (object)value);
		}
	}

	[Category("Common")]
	public ImageSource LargeImage
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(LargeImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LargeImageProperty, (object)value);
		}
	}

	public bool ShowDropDown
	{
		get
		{
			return x24bb4558f40255e9;
		}
		set
		{
			if (value != x24bb4558f40255e9)
			{
				x24bb4558f40255e9 = value;
				x889ec73cb6731f26();
			}
		}
	}

	[Category("Layout")]
	public bool AutoSize
	{
		get
		{
			return xf9fa09dd5155adcf;
		}
		set
		{
			if (value != xf9fa09dd5155adcf)
			{
				xf9fa09dd5155adcf = value;
				x723b5883ff53b67d();
			}
		}
	}

	[Category("Common")]
	public ImageSource SmallImage
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(SmallImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SmallImageProperty, (object)value);
		}
	}

	[Category("Common")]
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

	private bool x4e82e904ca33354c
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
				xa28d039c1af38699();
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
				if (Popup != null && IsSplit)
				{
					x99b3b548c6406ea4();
				}
			}
		}
	}

	private bool xd4999df4d2d61768
	{
		get
		{
			return xfbaccbc31e2f2ae0;
		}
		set
		{
			if (value != xfbaccbc31e2f2ae0)
			{
				xfbaccbc31e2f2ae0 = value;
				x99b3b548c6406ea4();
			}
		}
	}

	private bool x595bcc795a35111b
	{
		get
		{
			return xe5a028b607e88f91;
		}
		set
		{
			if (value != xe5a028b607e88f91)
			{
				xe5a028b607e88f91 = value;
				xa28d039c1af38699();
				if (IsSplit)
				{
					x99b3b548c6406ea4();
				}
			}
		}
	}

	static Button()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected Obj, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected Obj, but got Unknown
		IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(Button), new PropertyMetadata((object)false, (PropertyChangedCallback)xbd5041fdab5dbb9b));
		LargeImageProperty = DependencyProperty.Register("LargeImage", typeof(ImageSource), typeof(Button), new PropertyMetadata((object)null, (PropertyChangedCallback)x55cb321daf7fa8ab));
		SmallImageProperty = DependencyProperty.Register("SmallImage", typeof(ImageSource), typeof(Button), new PropertyMetadata((object)null, (PropertyChangedCallback)x1003f5a7424bd67b));
		SizeProperty = DependencyProperty.Register("Size", typeof(ButtonSize), typeof(Button), new PropertyMetadata((object)ButtonSize.Medium, (PropertyChangedCallback)xeea3ca00ef734c53));
		CollapseToMediumProperty = DependencyProperty.Register("CollapseToMedium", typeof(CollapseThreshold), typeof(Button), new PropertyMetadata((object)CollapseThreshold.Never, (PropertyChangedCallback)x158d76186702f6bc));
		CollapseToSmallProperty = DependencyProperty.Register("CollapseToSmall", typeof(CollapseThreshold), typeof(Button), new PropertyMetadata((object)CollapseThreshold.Never, (PropertyChangedCallback)x89be6cde197d4d46));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(Button), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x960926b0f5d831bc));
		DisplayTextProperty = DependencyProperty.Register("DisplayText", typeof(string), typeof(Button), new PropertyMetadata((object)string.Empty));
		DisplayText2Property = DependencyProperty.Register("DisplayText2", typeof(string), typeof(Button), new PropertyMetadata((object)string.Empty));
		IsSplitProperty = DependencyProperty.Register("IsSplit", typeof(bool), typeof(Button), new PropertyMetadata((object)false, (PropertyChangedCallback)x67e1528c447d5b61));
	}

	public Button()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(Button);
		((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)0;
		((Control)this).IsEnabledChanged += x0c08914766ff435a;
		((UIElement)this).LostMouseCapture += x9d7ceda6e59df8ce;
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return (AutomationPeer)(object)new x9750813743eeee39(this);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (xdb486b191df25082 != null)
		{
			xdb486b191df25082.Content = null;
		}
		x8bc13199655a66cc = base.GetTemplateChild("Highlighter") as Highlighter;
		DependencyObject templateChild = base.GetTemplateChild("Image");
		xd616c33107c262ec = (Image)(object)((templateChild is Image) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("ContentPresenter");
		xdb486b191df25082 = (ContentPresenter)(object)((templateChild2 is ContentPresenter) ? templateChild2 : null);
		if (xdb486b191df25082 != null && ((ContentControl)this).Content != null && !(((ContentControl)this).Content is RibbonPopup))
		{
			xdb486b191df25082.Content = ((ContentControl)this).Content;
		}
		xa28d039c1af38699();
		x723b5883ff53b67d();
		x6a113a6508ec8c43();
		x08f177d8397affc2();
		x889ec73cb6731f26();
		x99b3b548c6406ea4();
		xd7de9312f3975dbb();
	}

	private void xd7de9312f3975dbb()
	{
		x6a113a6508ec8c43();
	}

	private void x99b3b548c6406ea4()
	{
		if (Popup != null && IsSplit && (IsMouseOver || x595bcc795a35111b))
		{
			if (xd4999df4d2d61768)
			{
				if (x33b9d351396f0e2f == ButtonSize.Medium || x33b9d351396f0e2f == ButtonSize.Small)
				{
					VisualStateManager.GoToState((Control)(object)this, "VSplitRight", false);
				}
				else
				{
					VisualStateManager.GoToState((Control)(object)this, "HSplitBottom", false);
				}
			}
			else if (x33b9d351396f0e2f == ButtonSize.Medium || x33b9d351396f0e2f == ButtonSize.Small)
			{
				VisualStateManager.GoToState((Control)(object)this, "VSplitLeft", false);
			}
			else
			{
				VisualStateManager.GoToState((Control)(object)this, "HSplitTop", false);
			}
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NoSplit", false);
		}
	}

	private void x889ec73cb6731f26()
	{
		if (Popup == null || !ShowDropDown)
		{
			VisualStateManager.GoToState((Control)(object)this, "NoDropDown", false);
		}
		else if (x33b9d351396f0e2f == ButtonSize.Medium || x33b9d351396f0e2f == ButtonSize.Small)
		{
			VisualStateManager.GoToState((Control)(object)this, "SideDropDown", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "BottomDropDown", false);
		}
	}

	private void x0f24f30f1def8221()
	{
		x595bcc795a35111b = Popup != null && Popup.IsOpen;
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

	private void x6a113a6508ec8c43()
	{
		bool flag = (((ContentControl)this).Content != null && ((ContentControl)this).Content != Popup) || SmallImage != null || LargeImage != null;
		bool flag2 = x33b9d351396f0e2f != ButtonSize.Small && DisplayText.Length != 0;
		if (flag && flag2)
		{
			if (x33b9d351396f0e2f == ButtonSize.Medium)
			{
				VisualStateManager.GoToState((Control)(object)this, "ContentTextSide", false);
			}
			else
			{
				VisualStateManager.GoToState((Control)(object)this, "ContentTextBottom", false);
			}
		}
		else if (flag2)
		{
			VisualStateManager.GoToState((Control)(object)this, "TextOnly", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "ContentOnly", false);
		}
	}

	private void x723b5883ff53b67d()
	{
		if (xd616c33107c262ec != null)
		{
			if (LargeImage == null && SmallImage == null)
			{
				xd616c33107c262ec.Source = null;
				((FrameworkElement)xd616c33107c262ec).Width = double.NaN;
				((FrameworkElement)xd616c33107c262ec).Height = double.NaN;
			}
			else if (!AutoSize)
			{
				xd616c33107c262ec.Source = ((SmallImage != null) ? SmallImage : LargeImage);
				((FrameworkElement)xd616c33107c262ec).Width = double.NaN;
				((FrameworkElement)xd616c33107c262ec).Height = double.NaN;
			}
			else if (x33b9d351396f0e2f == ButtonSize.Medium || x33b9d351396f0e2f == ButtonSize.Small)
			{
				xd616c33107c262ec.Source = ((SmallImage != null) ? SmallImage : LargeImage);
				((FrameworkElement)xd616c33107c262ec).Width = 16.0;
				((FrameworkElement)xd616c33107c262ec).Height = 16.0;
			}
			else
			{
				xd616c33107c262ec.Source = ((LargeImage != null) ? LargeImage : SmallImage);
				((FrameworkElement)xd616c33107c262ec).Width = 32.0;
				((FrameworkElement)xd616c33107c262ec).Height = 32.0;
			}
			((UIElement)xd616c33107c262ec).Visibility = (xd616c33107c262ec.Source == null ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void x0c08914766ff435a(object xe0292b9ed559da7d, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		if (!((Control)this).IsEnabled)
		{
			IsMouseOver = false;
		}
		xa28d039c1af38699();
	}

	private void xa28d039c1af38699()
	{
		if (x8bc13199655a66cc != null)
		{
			if (-1 == 0)
			{
				goto IL_0012;
			}
			if (!((Control)this).IsEnabled)
			{
				x8bc13199655a66cc.InteractionState = InteractionState.Disabled;
			}
			else if (x4e82e904ca33354c || x595bcc795a35111b)
			{
				x8bc13199655a66cc.InteractionState = InteractionState.Pushed;
			}
			else if (IsMouseOver || xd11e48497dedee79)
			{
				x8bc13199655a66cc.InteractionState = InteractionState.Hot;
			}
			else if (IsChecked)
			{
				x8bc13199655a66cc.InteractionState = InteractionState.Checked;
			}
			else
			{
				x8bc13199655a66cc.InteractionState = InteractionState.Normal;
			}
		}
		if (!((Control)this).IsEnabled)
		{
			VisualStateManager.GoToState((Control)(object)this, "Disabled", true);
			return;
		}
		if (x4e82e904ca33354c || x595bcc795a35111b)
		{
			VisualStateManager.GoToState((Control)(object)this, "Pressed", true);
			return;
		}
		if (!IsMouseOver)
		{
			goto IL_00ae;
		}
		goto IL_00b9;
		IL_00ae:
		if (!xd11e48497dedee79)
		{
			goto IL_0012;
		}
		goto IL_00b9;
		IL_00b9:
		VisualStateManager.GoToState((Control)(object)this, "MouseOver", true);
		if (0 == 0)
		{
			return;
		}
		goto IL_00ae;
		IL_0012:
		VisualStateManager.GoToState((Control)(object)this, "Normal", true);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if (!e.Handled && (int)e.Key == 3)
		{
			OnActivate(new ActivateEventArgs(ActivationMethod.Keyboard));
			e.Handled = true;
		}
		RibbonPopup ribbonPopup = RibbonPopup.xea913c34fcf31308((UIElement)(object)this);
		if (!e.Handled && ribbonPopup != null)
		{
			if ((int)e.Key == 17)
			{
				e.Handled = x0df1d1473db3ebae.x5733d59eab84bc62((UIElement)(object)ribbonPopup);
			}
			else if ((int)e.Key == 15)
			{
				e.Handled = x0df1d1473db3ebae.xe9353be3ab374c01((UIElement)(object)ribbonPopup);
			}
			else if ((int)e.Key == 16)
			{
				e.Handled = x0df1d1473db3ebae.xc12b9374d2082ce5((UIElement)(object)ribbonPopup);
			}
			else if ((int)e.Key == 14)
			{
				e.Handled = x0df1d1473db3ebae.xbd044d055be01202((UIElement)(object)ribbonPopup);
			}
		}
	}

	private void x39121a9171627b47(RibbonGroupVariant xfcc1227758b6239a)
	{
		x28b7cf2bb4684554 = xfcc1227758b6239a;
		x1a1a03e659d481e5();
	}

	void IVariantAwareControl.SetAmbientVariant(RibbonGroupVariant xfcc1227758b6239a)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x39121a9171627b47
		this.x39121a9171627b47(xfcc1227758b6239a);
	}

	private void x1a1a03e659d481e5()
	{
		ButtonSize buttonSize = Size;
		RibbonGroupVariant ribbonGroupVariant = x28b7cf2bb4684554;
		if (buttonSize == ButtonSize.Large && ((CollapseToMedium == CollapseThreshold.WhenGroupIsMedium && ribbonGroupVariant == RibbonGroupVariant.Medium) || (CollapseToMedium == CollapseThreshold.WhenGroupIsSmall && ribbonGroupVariant == RibbonGroupVariant.Small) || (CollapseToMedium == CollapseThreshold.WhenGroupIsMedium && ribbonGroupVariant == RibbonGroupVariant.Small && CollapseToSmall == CollapseThreshold.Never)))
		{
			buttonSize = ButtonSize.Medium;
		}
		if ((buttonSize == ButtonSize.Large || buttonSize == ButtonSize.Medium) && ((CollapseToSmall == CollapseThreshold.WhenGroupIsMedium && ribbonGroupVariant == RibbonGroupVariant.Medium) || (CollapseToSmall == CollapseThreshold.WhenGroupIsSmall && ribbonGroupVariant == RibbonGroupVariant.Small)))
		{
			buttonSize = ButtonSize.Small;
		}
		x33b9d351396f0e2f = buttonSize;
	}

	private void x6c784609a27d3e91()
	{
		string text = Text;
		int num = default;
		int num3 = default;
		do
		{
			if (x33b9d351396f0e2f == ButtonSize.Large && text.Length != 0 && text.IndexOf(Environment.NewLine) == -1)
			{
				num = text.LastIndexOf(' ', text.Length / 2);
				int num2 = text.IndexOf(' ', text.Length / 2);
				num3 = -1;
				if (num != -1 && num2 == -1)
				{
					num3 = num;
				}
				else if (num2 != -1 && num == -1)
				{
					num3 = num2;
				}
				else if (num != -1 && num2 != -1)
				{
					num3 = ((text.Length / 2 - num >= num2 - text.Length / 2) ? num2 : num);
				}
				if (num3 != -1)
				{
					DisplayText = text.Substring(0, num3);
					DisplayText2 = text.Substring(num3 + 1);
					break;
				}
			}
			else if (x33b9d351396f0e2f == ButtonSize.Medium || x33b9d351396f0e2f == ButtonSize.Small)
			{
				text = text.Replace(Environment.NewLine, string.Empty);
			}
			DisplayText = text;
			DisplayText2 = string.Empty;
		}
		while ((uint)(num - num3) > uint.MaxValue);
	}

	protected override void OnActivate(ActivateEventArgs e)
	{
		if (Popup != null && !IsSplit)
		{
			LaunchPopup((e.ActivationMethod == ActivationMethod.Keyboard) ? LaunchPopupFocusAction.FocusFirstItem : LaunchPopupFocusAction.FocusPopup);
			return;
		}
		if (AutoCheck == AutoCheckMode.Toggle)
		{
			IsChecked = !IsChecked;
		}
		else if (AutoCheck == AutoCheckMode.Radio)
		{
			x688980bf791587f1();
		}
		base.OnActivate(e);
	}

	protected virtual bool LaunchPopup(LaunchPopupFocusAction focusAction)
	{
		if (Popup != null)
		{
			return x870fd9e9e2051cb5.x9834ddb0e0bd5996.xe7f1ba969defd20b(Popup, xc301afa072787492: true, LaunchPopupFocusAction.FocusPopup);
		}
		return false;
	}

	private void x688980bf791587f1()
	{
		DependencyObject parent = ((FrameworkElement)this).Parent;
		ItemsControl val = (ItemsControl)(object)((parent is ItemsControl) ? parent : null);
		if (val != null)
		{
			foreach (object item in (PresentationFrameworkCollection<object>)(object)val.Items)
			{
				if (item is Button button)
				{
					button.IsChecked = false;
				}
			}
		}
		DependencyObject parent2 = ((FrameworkElement)this).Parent;
		Panel val2 = (Panel)(object)((parent2 is Panel) ? parent2 : null);
		if (val2 != null)
		{
			foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)val2.Children)
			{
				if (item2 is Button button2)
				{
					button2.IsChecked = false;
				}
			}
		}
		IsChecked = true;
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		base.OnContentChanged(oldContent, newContent);
		if (newContent is RibbonPopup popup)
		{
			Popup = popup;
			if (xdb486b191df25082 != null)
			{
				xdb486b191df25082.Content = null;
			}
		}
		else
		{
			Popup = null;
			if (xdb486b191df25082 != null)
			{
				xdb486b191df25082.Content = newContent;
			}
		}
		xd7de9312f3975dbb();
	}

	private void x7d6c7a6a5493fa9e(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x0f24f30f1def8221();
	}

	protected virtual void TriggerLivePreview()
	{
		xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xf69dc13caec6ec0f((UIElement)(object)this, null);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		xd11e48497dedee79 = true;
		TriggerLivePreview();
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		xd11e48497dedee79 = false;
		IsMouseOver = false;
		xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xc41542615cddb5dc();
		x3fc3f16636f445e9();
	}

	private void x9d7ceda6e59df8ce(object xe0292b9ed559da7d, MouseEventArgs xfbf34718e704c6bc)
	{
		x3fc3f16636f445e9();
		xa28d039c1af38699();
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		e.Handled = true;
		if (Popup != null && (!IsSplit || xd4999df4d2d61768))
		{
			LaunchPopup(LaunchPopupFocusAction.FocusPopup);
			return;
		}
		x4e82e904ca33354c = true;
		x223f5986af319a89 = ((UIElement)this).CaptureMouse();
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		bool flag = x4e82e904ca33354c;
		x3fc3f16636f445e9();
		x4e82e904ca33354c = false;
		if (flag)
		{
			e.Handled = true;
			OnActivate(new ActivateEventArgs(ActivationMethod.Mouse));
		}
	}

	private void x3fc3f16636f445e9()
	{
		((UIElement)this).ReleaseMouseCapture();
		x223f5986af319a89 = false;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Size renderSize = ((UIElement)this).RenderSize;
		double width = renderSize.Width;
		Size renderSize2 = ((UIElement)this).RenderSize;
		Rect val = new Rect(0.0, 0.0, width, renderSize2.Height);
		IsMouseOver = val.Contains(e.GetPosition((UIElement)(object)this));
		int num2;
		if (x223f5986af319a89)
		{
			Size renderSize3 = ((UIElement)this).RenderSize;
			double width2 = renderSize3.Width;
			Size renderSize4 = ((UIElement)this).RenderSize;
			Rect val2 = new Rect(0.0, 0.0, width2, renderSize4.Height);
			x4e82e904ca33354c = val2.Contains(e.GetPosition((UIElement)(object)this));
		}
		else if (Popup != null && IsSplit)
		{
			if (x33b9d351396f0e2f == ButtonSize.Medium || x33b9d351396f0e2f == ButtonSize.Small)
			{
				Size renderSize5 = ((UIElement)this).RenderSize;
				double num = renderSize5.Width - 12.0;
				Size renderSize6 = ((UIElement)this).RenderSize;
				Rect val3 = new Rect(num, 0.0, 12.0, renderSize6.Height);
				if (val3.Contains(e.GetPosition((UIElement)(object)this)))
				{
					num2 = 1;
					goto IL_017d;
				}
			}
			if (x33b9d351396f0e2f == ButtonSize.Large)
			{
				Size renderSize7 = ((UIElement)this).RenderSize;
				double num3 = renderSize7.Height - 29.0;
				Size renderSize8 = ((UIElement)this).RenderSize;
				Rect val4 = new Rect(0.0, num3, renderSize8.Width, 29.0);
				num2 = (val4.Contains(e.GetPosition((UIElement)(object)this)) ? 1 : 0);
			}
			else
			{
				num2 = 0;
			}
			goto IL_017d;
		}
		goto IL_0182;
		IL_017d:
		xd4999df4d2d61768 = (byte)num2 != 0;
		goto IL_0182;
		IL_0182:
		if (Popup == null || !Popup.IsOpen)
		{
			x37c5a2fced89ba7c();
		}
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		IsMouseOver = true;
		if (x223f5986af319a89)
		{
			x4e82e904ca33354c = true;
		}
		x37c5a2fced89ba7c();
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		IsMouseOver = false;
		if (xd11e48497dedee79 && x870fd9e9e2051cb5.x9834ddb0e0bd5996.x8c84b6fad60c11f5)
		{
			RibbonPopup.xea913c34fcf31308((UIElement)(object)this)?.x30e5319feda27222();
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

	private static void x67e1528c447d5b61(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Button button = (Button)(object)x4bbc2c453c470189;
		if (!button.IsSplit)
		{
			button.xd4999df4d2d61768 = false;
		}
		button.x99b3b548c6406ea4();
	}

	private static void x960926b0f5d831bc(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		if (xfbf34718e704c6bc.NewValue == null)
		{
			throw new ArgumentNullException();
		}
		Button button = (Button)(object)x4bbc2c453c470189;
		button.x6c784609a27d3e91();
		button.x6a113a6508ec8c43();
	}

	private static void xeea3ca00ef734c53(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Button button = (Button)(object)x800a2ad83daa6425;
		button.x1a1a03e659d481e5();
	}

	private static void x158d76186702f6bc(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Button button = (Button)(object)x800a2ad83daa6425;
		button.x1a1a03e659d481e5();
	}

	private static void x89be6cde197d4d46(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Button button = (Button)(object)x800a2ad83daa6425;
		button.x1a1a03e659d481e5();
	}

	private static void x55cb321daf7fa8ab(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Button button = (Button)(object)x4bbc2c453c470189;
		button.x723b5883ff53b67d();
		button.xd7de9312f3975dbb();
	}

	private static void x1003f5a7424bd67b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Button button = (Button)(object)x4bbc2c453c470189;
		button.x723b5883ff53b67d();
		button.xd7de9312f3975dbb();
	}

	private static void xbd5041fdab5dbb9b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Button button = (Button)(object)x4bbc2c453c470189;
		button.xa28d039c1af38699();
	}

	internal void x0aeb0f21e01d9348()
	{
		OnActivate(new ActivateEventArgs(ActivationMethod.Mouse));
	}
}
