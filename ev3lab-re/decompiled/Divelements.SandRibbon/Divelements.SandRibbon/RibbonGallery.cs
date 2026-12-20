using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "CollapsedState", Name = "Expanded")]
[TemplateVisualState(GroupName = "PopupItemsState", Name = "NoPopupItems")]
[TemplateVisualState(GroupName = "CollapsedState", Name = "Collapsed")]
[TemplateVisualState(GroupName = "PopupItemsState", Name = "HasPopupItems")]
public class RibbonGallery : Gallery, IVariantAwareControl, IRibbonPopupHost, ICustomPopupPlacement
{
	public static readonly DependencyProperty CondenseProperty;

	public static readonly DependencyProperty IsCondensedProperty;

	public static readonly DependencyProperty ImageProperty;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty PopupViewportWidthProperty;

	public static readonly DependencyProperty PopupViewportHeightProperty;

	private static readonly DependencyProperty xf651a0bd29838af1;

	public static readonly DependencyProperty PopupItemsProperty;

	public static readonly DependencyProperty ResizeModeProperty;

	private RibbonGroupVariant x28b7cf2bb4684554;

	private RibbonPopup xd70b090e3181abff;

	private bool x6852fbb7b8edcec1;

	private ScrollBar x0d5bdc4abab4c781;

	private Button x8207bd803b78b6d9;

	private Button xe64de0f4a551e9d6;

	private Button x01ba38213f9548f6;

	private Button xecc9f72361c2538e;

	private Border x59f352778ae7d549;

	private Border xcc03a58b47b483e2;

	private ItemsPresenter xf1a9f23e363b3e72;

	private ScrollViewer x14fde03960ea28bd;

	RibbonPopup IRibbonPopupHost.Popup
	{
		get
		{
			return Popup;
		}
		set
		{
		}
	}

	bool IRibbonPopupHost.IsMouseOver => false;

	private ScrollBar x639c8f713452b1b0
	{
		get
		{
			return x0d5bdc4abab4c781;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			if (value != x0d5bdc4abab4c781)
			{
				if (x0d5bdc4abab4c781 != null)
				{
					x0d5bdc4abab4c781.Scroll -= x13d49ed3c45f6243;
				}
				x0d5bdc4abab4c781 = value;
				if (x0d5bdc4abab4c781 != null)
				{
					x0d5bdc4abab4c781.Scroll += x13d49ed3c45f6243;
				}
			}
		}
	}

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

	public ObservableCollection<UIElement> PopupItems
	{
		get
		{
			return (ObservableCollection<UIElement>)((DependencyObject)this).GetValue(PopupItemsProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(PopupItemsProperty, (object)value);
		}
	}

	private double xbe05710fe20798c1
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(xf651a0bd29838af1);
		}
		set
		{
			((DependencyObject)this).SetValue(xf651a0bd29838af1, (object)value);
		}
	}

	private bool x2deab93c5482af05
	{
		get
		{
			return x6852fbb7b8edcec1;
		}
		set
		{
			if (value != x6852fbb7b8edcec1)
			{
				xb776cc730358f05c();
				x6852fbb7b8edcec1 = value;
				x222ab8e143704c2b();
			}
		}
	}

	private RibbonPopup Popup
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
					xd70b090e3181abff.BeforeOpen -= x973f63f4d2baffa2;
					xd70b090e3181abff.Closed -= x672506739064e9da;
					xd70b090e3181abff.x7f6185ee21056a36 = null;
					xd70b090e3181abff.xbf67b2300c37ccd6 = null;
				}
				xd70b090e3181abff = value;
				if (xd70b090e3181abff != null)
				{
					xd70b090e3181abff.BeforeOpen += x973f63f4d2baffa2;
					xd70b090e3181abff.Closed += x672506739064e9da;
					xd70b090e3181abff.x7f6185ee21056a36 = (FrameworkElement)(object)this;
					xd70b090e3181abff.xbf67b2300c37ccd6 = (FrameworkElement)(object)this;
				}
			}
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

	public bool IsCondensed
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsCondensedProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsCondensedProperty, (object)value);
		}
	}

	[Category("Ribbon Resizing")]
	public CollapseThreshold Condense
	{
		get
		{
			return (CollapseThreshold)((DependencyObject)this).GetValue(CondenseProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CondenseProperty, (object)value);
		}
	}

	public double PopupViewportWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PopupViewportWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PopupViewportWidthProperty, (object)value);
		}
	}

	public double PopupViewportHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PopupViewportHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PopupViewportHeightProperty, (object)value);
		}
	}

	static RibbonGallery()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		BitmapImage val = new BitmapImage(new Uri("/Divelements.SandRibbon;Component/Resources/defaultimage32.png", UriKind.Relative));
		CondenseProperty = DependencyProperty.Register("Condense", typeof(CollapseThreshold), typeof(RibbonGallery), new PropertyMetadata((object)CollapseThreshold.WhenGroupIsMedium, (PropertyChangedCallback)x49eafc218b36a471));
		IsCondensedProperty = DependencyProperty.Register("IsCondensed", typeof(bool), typeof(RibbonGallery), new PropertyMetadata((object)false, (PropertyChangedCallback)x27bb3087f1da6631));
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(RibbonGallery), new PropertyMetadata((object)val));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(RibbonGallery), new PropertyMetadata((object)string.Empty));
		PopupViewportWidthProperty = DependencyProperty.Register("PopupViewportWidth", typeof(double), typeof(RibbonGallery), new PropertyMetadata((object)217.0));
		PopupViewportHeightProperty = DependencyProperty.Register("PopupViewportHeight", typeof(double), typeof(RibbonGallery), new PropertyMetadata((object)200.0));
		xf651a0bd29838af1 = DependencyProperty.Register("Dummy", typeof(double), typeof(RibbonGallery), new PropertyMetadata((PropertyChangedCallback)x97eeae4212d501da));
		PopupItemsProperty = DependencyProperty.Register("PopupItems", typeof(ObservableCollection<UIElement>), typeof(RibbonGallery), new PropertyMetadata((object)new ObservableCollection<UIElement>()));
		ResizeModeProperty = DependencyProperty.Register("ResizeMode", typeof(GalleryResizeMode), typeof(RibbonGallery), new PropertyMetadata((object)GalleryResizeMode.Vertical));
	}

	public RibbonGallery()
	{
		base.DefaultStyleKey = typeof(RibbonGallery);
		ViewportWidth = 217.0;
		ViewportHeight = 58.0;
		((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)1;
		PopupItems.CollectionChanged += xa474304d58ccd2fe;
	}

	private void xa474304d58ccd2fe(object xe0292b9ed559da7d, NotifyCollectionChangedEventArgs xfbf34718e704c6bc)
	{
		xa091452153b180fe();
	}

	public override void OnApplyTemplate()
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		do
		{
			IL_014b:
			Popup = null;
			if (x8207bd803b78b6d9 != null)
			{
				x8207bd803b78b6d9.Popup = null;
			}
			if (xe64de0f4a551e9d6 != null)
			{
				if (2 == 0)
				{
					goto IL_00e5;
				}
				xe64de0f4a551e9d6.Popup = null;
			}
			if (x01ba38213f9548f6 != null)
			{
				x01ba38213f9548f6.Activate -= x2a6489b66380fa04;
			}
			if (xecc9f72361c2538e != null)
			{
				xecc9f72361c2538e.Activate -= x2a6489b66380fa04;
			}
			if (x14fde03960ea28bd != null)
			{
				((FrameworkElement)x14fde03960ea28bd).Loaded -= xce61fe2357aab114;
			}
			x8207bd803b78b6d9 = base.GetTemplateChild("CollapsedButton") as Button;
			xe64de0f4a551e9d6 = base.GetTemplateChild("PopupButton") as Button;
			DependencyObject templateChild = base.GetTemplateChild("InRibbonHost");
			x59f352778ae7d549 = (Border)(object)((templateChild is Border) ? templateChild : null);
			DependencyObject templateChild2 = base.GetTemplateChild("PopupHost");
			xcc03a58b47b483e2 = (Border)(object)((templateChild2 is Border) ? templateChild2 : null);
			DependencyObject templateChild3 = base.GetTemplateChild("ItemsPresenter");
			xf1a9f23e363b3e72 = (ItemsPresenter)(object)((templateChild3 is ItemsPresenter) ? templateChild3 : null);
			DependencyObject templateChild4 = base.GetTemplateChild("ScrollViewer");
			x14fde03960ea28bd = (ScrollViewer)(object)((templateChild4 is ScrollViewer) ? templateChild4 : null);
			x01ba38213f9548f6 = base.GetTemplateChild("ScrollUpButton") as Button;
			xecc9f72361c2538e = base.GetTemplateChild("ScrollDownButton") as Button;
			if (x8207bd803b78b6d9 != null)
			{
				goto IL_00e5;
			}
			goto IL_0104;
			IL_00e5:
			RibbonPopup popup = x8207bd803b78b6d9.Popup;
			x8207bd803b78b6d9.Popup = null;
			Popup = popup;
			goto IL_0104;
			IL_0104:
			if (x01ba38213f9548f6 != null)
			{
				x01ba38213f9548f6.Activate += x2a6489b66380fa04;
			}
			if (xecc9f72361c2538e != null)
			{
				xecc9f72361c2538e.Activate += x2a6489b66380fa04;
				if (false)
				{
					goto IL_014b;
				}
			}
			if (x14fde03960ea28bd != null)
			{
				((FrameworkElement)x14fde03960ea28bd).Loaded += xce61fe2357aab114;
			}
			x6ac14a6181fe5083();
			xb776cc730358f05c();
			x222ab8e143704c2b();
			xfc6a4887ba730335();
			x040ac0d2e2a30a6b();
			xa091452153b180fe();
		}
		while (false);
	}

	private void xce61fe2357aab114(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		xfc6a4887ba730335();
	}

	private void xfc6a4887ba730335()
	{
		if (x14fde03960ea28bd != null)
		{
			UIElement val = xda2fe809b5d26ca8((UIElement)(object)x14fde03960ea28bd, typeof(ScrollBar), "VerticalScrollBar");
			x639c8f713452b1b0 = (ScrollBar)(object)((val is ScrollBar) ? val : null);
		}
		else
		{
			x639c8f713452b1b0 = null;
		}
	}

	private void x13d49ed3c45f6243(object xe0292b9ed559da7d, ScrollEventArgs xfbf34718e704c6bc)
	{
	}

	private void xa091452153b180fe()
	{
		if (PopupItems.Count != 0)
		{
			VisualStateManager.GoToState((Control)(object)this, "HasPopupItems", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NoPopupItems", false);
		}
	}

	private void x2a6489b66380fa04(object xe0292b9ed559da7d, ActivateEventArgs xfbf34718e704c6bc)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		if (x14fde03960ea28bd != null)
		{
			double num = (double.IsNaN(ItemHeight) ? x14fde03960ea28bd.ViewportHeight : ItemHeight);
			Storyboard val = new Storyboard();
			DoubleAnimation val2 = new DoubleAnimation();
			val2.From = x14fde03960ea28bd.VerticalOffset;
			((Timeline)val2).Duration = new Duration(TimeSpan.FromMilliseconds(200.0));
			Storyboard.SetTarget((Timeline)(object)val2, (DependencyObject)(object)this);
			Storyboard.SetTargetProperty((Timeline)(object)val2, new PropertyPath(xf651a0bd29838af1));
			((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val2);
			if (xe0292b9ed559da7d == x01ba38213f9548f6)
			{
				val2.To = Math.Max(x14fde03960ea28bd.VerticalOffset - num, 0.0);
			}
			else if (xe0292b9ed559da7d == xecc9f72361c2538e)
			{
				val2.To = x14fde03960ea28bd.VerticalOffset + num;
			}
			val.Begin();
		}
	}

	private static UIElement xda2fe809b5d26ca8(UIElement xb6a159a84cb992d6, Type x43163d22e8cd5a71, string xc15bd84e01929885)
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount((DependencyObject)(object)xb6a159a84cb992d6); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)xb6a159a84cb992d6, i);
			UIElement val = (UIElement)(object)((child is UIElement) ? child : null);
			if (val != null)
			{
				UIElement val2 = xda2fe809b5d26ca8(val, x43163d22e8cd5a71, xc15bd84e01929885);
				if (val2 != null)
				{
					return val2;
				}
				FrameworkElement val3 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
				if (val3 != null && x43163d22e8cd5a71.IsAssignableFrom(((object)val3).GetType()) && val3.Name == xc15bd84e01929885)
				{
					return (UIElement)(object)val3;
				}
			}
		}
		return null;
	}

	private void x6ac14a6181fe5083()
	{
		if (x8207bd803b78b6d9 != null)
		{
			x8207bd803b78b6d9.Popup = null;
		}
		if (xe64de0f4a551e9d6 != null)
		{
			xe64de0f4a551e9d6.Popup = null;
		}
		if (IsCondensed && x8207bd803b78b6d9 != null)
		{
			x8207bd803b78b6d9.Popup = Popup;
		}
		else if (!IsCondensed && xe64de0f4a551e9d6 != null)
		{
			xe64de0f4a551e9d6.Popup = Popup;
		}
	}

	private void x040ac0d2e2a30a6b()
	{
		if (IsCondensed)
		{
			VisualStateManager.GoToState((Control)(object)this, "Collapsed", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Expanded", false);
		}
	}

	private void x39121a9171627b47(RibbonGroupVariant xfcc1227758b6239a)
	{
		x28b7cf2bb4684554 = xfcc1227758b6239a;
		xc06be46be80305cc();
	}

	void IVariantAwareControl.SetAmbientVariant(RibbonGroupVariant xfcc1227758b6239a)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x39121a9171627b47
		this.x39121a9171627b47(xfcc1227758b6239a);
	}

	private void xc06be46be80305cc()
	{
		IsCondensed = (Condense == CollapseThreshold.WhenGroupIsMedium && (x28b7cf2bb4684554 == RibbonGroupVariant.Medium || x28b7cf2bb4684554 == RibbonGroupVariant.Small)) || (Condense == CollapseThreshold.WhenGroupIsSmall && x28b7cf2bb4684554 == RibbonGroupVariant.Small);
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GalleryButton galleryButton = (GalleryButton)(object)element;
		((Control)galleryButton).Padding = new Thickness(4.0);
		base.PrepareContainerForItemOverride(element, item);
	}

	private void xb776cc730358f05c()
	{
		if (xf1a9f23e363b3e72 != null)
		{
			if (x59f352778ae7d549 != null && (object)x59f352778ae7d549.Child == xf1a9f23e363b3e72)
			{
				x59f352778ae7d549.Child = null;
			}
			if (xcc03a58b47b483e2 != null && (object)xcc03a58b47b483e2.Child == xf1a9f23e363b3e72)
			{
				xcc03a58b47b483e2.Child = null;
			}
		}
	}

	private void x222ab8e143704c2b()
	{
		if (xf1a9f23e363b3e72 != null)
		{
			if (x6852fbb7b8edcec1 && xcc03a58b47b483e2 != null)
			{
				xcc03a58b47b483e2.Child = (UIElement)(object)xf1a9f23e363b3e72;
			}
			else if (!x6852fbb7b8edcec1 && x59f352778ae7d549 != null)
			{
				x59f352778ae7d549.Child = (UIElement)(object)xf1a9f23e363b3e72;
			}
		}
	}

	private Rect x2d20692adc0ae47e(RibbonPopup x601bcce349c28590, UIElement x36225eca63fdb484, Size xe0fd761af10d10b8)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (IsCondensed)
		{
			GeneralTransform val = ((UIElement)this).TransformToVisual(x36225eca63fdb484);
			Size renderSize = ((UIElement)this).RenderSize;
			Point val2 = val.Transform(new Point(0.0, renderSize.Height));
			double x = val2.X;
			double y = val2.Y;
			double width = xe0fd761af10d10b8.Width;
			double height = xe0fd761af10d10b8.Height;
			Size renderSize2 = x36225eca63fdb484.RenderSize;
			return new Rect(x, y, width, Math.Min(height, renderSize2.Height - val2.Y));
		}
		Point val3 = ((UIElement)this).TransformToVisual(x36225eca63fdb484).Transform(new Point(-1.0, -1.0));
		double x2 = val3.X;
		double y2 = val3.Y;
		double width2 = xe0fd761af10d10b8.Width;
		double height2 = xe0fd761af10d10b8.Height;
		Size renderSize3 = x36225eca63fdb484.RenderSize;
		return new Rect(x2, y2, width2, Math.Min(height2, renderSize3.Height - val3.Y));
	}

	Rect ICustomPopupPlacement.CalculatePlacementRect(RibbonPopup x601bcce349c28590, UIElement x36225eca63fdb484, Size xe0fd761af10d10b8)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x2d20692adc0ae47e
		return this.x2d20692adc0ae47e(x601bcce349c28590, x36225eca63fdb484, xe0fd761af10d10b8);
	}

	private void x973f63f4d2baffa2(object xe0292b9ed559da7d, BeforeOpenEventArgs xfbf34718e704c6bc)
	{
		MinimumViewportWidth = ViewportWidth;
		x2deab93c5482af05 = true;
	}

	private void x672506739064e9da(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x2deab93c5482af05 = false;
	}

	private static void x97eeae4212d501da(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonGallery ribbonGallery = (RibbonGallery)(object)x4bbc2c453c470189;
		if (ribbonGallery.x14fde03960ea28bd != null)
		{
			ribbonGallery.x14fde03960ea28bd.ScrollToVerticalOffset((double)xfbf34718e704c6bc.NewValue);
		}
	}

	private static void xbd11a513099aa263(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonGallery x7f6185ee21056a = (RibbonGallery)(object)x4bbc2c453c470189;
		RibbonPopup ribbonPopup = (RibbonPopup)xfbf34718e704c6bc.OldValue;
		RibbonPopup ribbonPopup2 = (RibbonPopup)xfbf34718e704c6bc.NewValue;
		if (ribbonPopup != null)
		{
			ribbonPopup.x7f6185ee21056a36 = null;
		}
		if (ribbonPopup2 != null)
		{
			ribbonPopup2.x7f6185ee21056a36 = (FrameworkElement)(object)x7f6185ee21056a;
		}
	}

	private static void x27bb3087f1da6631(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonGallery ribbonGallery = (RibbonGallery)(object)x4bbc2c453c470189;
		ribbonGallery.x040ac0d2e2a30a6b();
		ribbonGallery.x6ac14a6181fe5083();
	}

	private static void x49eafc218b36a471(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonGallery ribbonGallery = (RibbonGallery)(object)x800a2ad83daa6425;
		ribbonGallery.xc06be46be80305cc();
	}
}
