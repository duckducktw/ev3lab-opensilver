using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "SizeState", Name = "Expanded")]
[TemplateVisualState(GroupName = "SizeState", Name = "Collapsed")]
public class RibbonGroup : ItemsControl, x1472d9de520d1111
{
	public static readonly DependencyProperty ActiveVariantProperty;

	public static readonly DependencyProperty HeaderProperty;

	public static readonly DependencyProperty ImageProperty;

	public static readonly DependencyProperty ShowDialogLauncherProperty;

	public static readonly DependencyProperty SeparatorStyleProperty;

	private EventHandler x8716b3ca5aeff004;

	private RibbonPopup x0f6fa2d798051dcb;

	private RibbonGroupChrome xcfd466a876a170da;

	private RibbonGroupChrome xa0a819272f6ae17f;

	private ItemsPresenter xf1a9f23e363b3e72;

	private TextBlock xf7be07851c8e00d1;

	private GroupVariantCollection x6141bd5549863001;

	private Dictionary<RibbonGroupVariant, double> x73088cfe3d24d3d4;

	[Category("Common")]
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

	[Category("Common")]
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

	[Category("Common")]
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

	public RibbonGroupVariant ActiveVariant
	{
		get
		{
			return (RibbonGroupVariant)((DependencyObject)this).GetValue(ActiveVariantProperty);
		}
		internal set
		{
			((DependencyObject)this).SetValue(ActiveVariantProperty, (object)value);
		}
	}

	[Category("Common")]
	public GroupVariantCollection Variants => x6141bd5549863001;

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

	static RibbonGroup()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		BitmapImage val = new BitmapImage(new Uri("/Divelements.SandRibbon;Component/Resources/defaultimage16.png", UriKind.Relative));
		ActiveVariantProperty = DependencyProperty.Register("ActiveVariant", typeof(RibbonGroupVariant), typeof(RibbonGroup), new PropertyMetadata((object)RibbonGroupVariant.Large, (PropertyChangedCallback)xe4a898cb2250202d));
		HeaderProperty = DependencyProperty.Register("Header", typeof(string), typeof(RibbonGroup), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x8919dbeb63d419a7));
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(RibbonGroup), new PropertyMetadata((object)val));
		ShowDialogLauncherProperty = DependencyProperty.Register("ShowDialogLauncher", typeof(bool), typeof(RibbonGroup), new PropertyMetadata((object)false, (PropertyChangedCallback)xdae3724afe8818cc));
		SeparatorStyleProperty = DependencyProperty.Register("SeparatorStyle", typeof(Style), typeof(RibbonGroup), new PropertyMetadata((PropertyChangedCallback)null));
	}

	public RibbonGroup()
	{
		base.DefaultStyleKey = typeof(RibbonGroup);
		x6141bd5549863001 = new GroupVariantCollection(this);
		x73088cfe3d24d3d4 = new Dictionary<RibbonGroupVariant, double>();
		x73088cfe3d24d3d4[RibbonGroupVariant.Large] = double.NaN;
		x73088cfe3d24d3d4[RibbonGroupVariant.Medium] = double.NaN;
		x73088cfe3d24d3d4[RibbonGroupVariant.Small] = double.NaN;
		x73088cfe3d24d3d4[RibbonGroupVariant.Collapsed] = double.NaN;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (-2 != 0)
		{
			if (x0f6fa2d798051dcb == null)
			{
				goto IL_003d;
			}
			x0f6fa2d798051dcb.Opened -= x7d6c7a6a5493fa9e;
			if (false)
			{
				return;
			}
		}
		x0f6fa2d798051dcb.Closed -= x7d6c7a6a5493fa9e;
		if (-2 != 0)
		{
			x0f6fa2d798051dcb.xbf67b2300c37ccd6 = null;
			goto IL_003d;
		}
		goto IL_00d3;
		IL_00d3:
		DependencyObject templateChild = base.GetTemplateChild("ItemsPresenter");
		xf1a9f23e363b3e72 = (ItemsPresenter)(object)((templateChild is ItemsPresenter) ? templateChild : null);
		x779ac3ee4bc6d0a2();
		if (x0f6fa2d798051dcb != null)
		{
			x0f6fa2d798051dcb.Opened += x7d6c7a6a5493fa9e;
			x0f6fa2d798051dcb.Closed += x7d6c7a6a5493fa9e;
			x0f6fa2d798051dcb.xbf67b2300c37ccd6 = (FrameworkElement)(object)this;
		}
		if (xcfd466a876a170da != null)
		{
			xcfd466a876a170da.LaunchDialog += x248a14e45abd1a6e;
		}
		if (xa0a819272f6ae17f != null)
		{
			xa0a819272f6ae17f.LaunchDialog += x248a14e45abd1a6e;
		}
		if (xf7be07851c8e00d1 != null)
		{
			xe18a40f3422477b4();
		}
		xa717d6e4d4fc8897();
		return;
		IL_003d:
		if (xcfd466a876a170da != null)
		{
			xcfd466a876a170da.LaunchDialog -= x248a14e45abd1a6e;
		}
		if (xa0a819272f6ae17f != null)
		{
			xa0a819272f6ae17f.LaunchDialog -= x248a14e45abd1a6e;
		}
		x0f6fa2d798051dcb = base.GetTemplateChild("Popup") as RibbonPopup;
		DependencyObject templateChild2 = base.GetTemplateChild("CollapsedTextBlock");
		xf7be07851c8e00d1 = (TextBlock)(object)((templateChild2 is TextBlock) ? templateChild2 : null);
		xcfd466a876a170da = base.GetTemplateChild("ExpandedChrome") as RibbonGroupChrome;
		xa0a819272f6ae17f = base.GetTemplateChild("CollapsedChrome") as RibbonGroupChrome;
		goto IL_00d3;
	}

	private static string x8dd551a172714f33(string x211d1fc19573f6d1)
	{
		int num = x211d1fc19573f6d1.LastIndexOf(' ', x211d1fc19573f6d1.Length / 2);
		int num2 = x211d1fc19573f6d1.IndexOf(' ', x211d1fc19573f6d1.Length / 2);
		int num3 = -1;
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
			num3 = ((x211d1fc19573f6d1.Length / 2 - num >= num2 - x211d1fc19573f6d1.Length / 2) ? num2 : num);
		}
		if (num3 != -1)
		{
			return x211d1fc19573f6d1.Substring(0, num3) + Environment.NewLine + x211d1fc19573f6d1.Substring(num3 + 1);
		}
		return x211d1fc19573f6d1;
	}

	private void xe18a40f3422477b4()
	{
		if (xf7be07851c8e00d1 != null)
		{
			xf7be07851c8e00d1.Text = x8dd551a172714f33(Header);
		}
	}

	private void x7d6c7a6a5493fa9e(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		if (xcfd466a876a170da != null)
		{
			xcfd466a876a170da.IsPushed = x0f6fa2d798051dcb.IsOpen;
		}
	}

	private void xa717d6e4d4fc8897()
	{
		if (ActiveVariant == RibbonGroupVariant.Collapsed)
		{
			VisualStateManager.GoToState((Control)(object)this, "Collapsed", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Expanded", false);
		}
		if (xcfd466a876a170da != null)
		{
			xcfd466a876a170da.IsCollapsed = ActiveVariant == RibbonGroupVariant.Collapsed;
		}
	}

	private void x779ac3ee4bc6d0a2()
	{
		if (xf1a9f23e363b3e72 == null)
		{
			return;
		}
		if (ActiveVariant == RibbonGroupVariant.Collapsed)
		{
			if (xcfd466a876a170da != null && ((ContentControl)xcfd466a876a170da).Content == xf1a9f23e363b3e72)
			{
				((ContentControl)xcfd466a876a170da).Content = null;
			}
			if (xa0a819272f6ae17f != null)
			{
				((ContentControl)xa0a819272f6ae17f).Content = xf1a9f23e363b3e72;
			}
		}
		else
		{
			if (xa0a819272f6ae17f != null && ((ContentControl)xa0a819272f6ae17f).Content == xf1a9f23e363b3e72)
			{
				((ContentControl)xa0a819272f6ae17f).Content = null;
			}
			if (xcfd466a876a170da != null)
			{
				((ContentControl)xcfd466a876a170da).Content = xf1a9f23e363b3e72;
			}
		}
	}

	private void xcb67ad1bbc252863()
	{
		x3bb3173ff9b6ab6b((UIElement)(object)this);
	}

	private void x3bb3173ff9b6ab6b(UIElement x4bbc2c453c470189)
	{
		ItemsControl val = (ItemsControl)(object)((x4bbc2c453c470189 is ItemsControl) ? x4bbc2c453c470189 : null);
		if (val != null)
		{
			foreach (object item in (PresentationFrameworkCollection<object>)(object)val.Items)
			{
				UIElement val2 = (UIElement)((item is UIElement) ? item : null);
				if (val2 != null)
				{
					x3bb3173ff9b6ab6b(val2);
				}
			}
		}
		Panel val3 = (Panel)(object)((x4bbc2c453c470189 is Panel) ? x4bbc2c453c470189 : null);
		if (val3 != null)
		{
			foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)val3.Children)
			{
				x3bb3173ff9b6ab6b(item2);
			}
		}
		if (x4bbc2c453c470189 is IVariantAwareControl variantAwareControl)
		{
			variantAwareControl.SetAmbientVariant(ActiveVariant);
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Size result = base.MeasureOverride(availableSize);
		x900f1af3f9cef5e5(result.Width);
		if (RibbonGroupPanel.x619c05a7c3d7bfc4)
		{
			RibbonGroupPanel.x619c05a7c3d7bfc4 = false;
			if (VisualTreeHelper.GetParent((DependencyObject)(object)this) is RibbonGroupPanel ribbonGroupPanel)
			{
				((UIElement)ribbonGroupPanel).InvalidateMeasure();
			}
		}
		return result;
	}

	internal double xa828953899532b6a(RibbonGroupVariant xfcc1227758b6239a)
	{
		return x73088cfe3d24d3d4[xfcc1227758b6239a];
	}

	private void x900f1af3f9cef5e5(double x9b0739496f8b5475)
	{
		if (x9b0739496f8b5475 != x73088cfe3d24d3d4[ActiveVariant])
		{
			x73088cfe3d24d3d4[ActiveVariant] = x9b0739496f8b5475;
		}
	}

	private void x248a14e45abd1a6e(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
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

	private void x27c385439237f5a9(object xe0292b9ed559da7d, ActivateEventArgs xfbf34718e704c6bc)
	{
		OnLaunchDialog(xfbf34718e704c6bc);
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		if (element is Separator separator && ((FrameworkElement)separator).Style == null)
		{
			((FrameworkElement)separator).Style = SeparatorStyle;
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (ActiveVariant == RibbonGroupVariant.Collapsed && x0f6fa2d798051dcb != null)
		{
			x870fd9e9e2051cb5.x9834ddb0e0bd5996.xe7f1ba969defd20b(x0f6fa2d798051dcb, xc301afa072787492: true, LaunchPopupFocusAction.FocusPopup);
			e.Handled = true;
		}
	}

	private static void xdae3724afe8818cc(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
	}

	private static void x8919dbeb63d419a7(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonGroup ribbonGroup = (RibbonGroup)(object)x4bbc2c453c470189;
		if (ribbonGroup.xf7be07851c8e00d1 != null)
		{
			ribbonGroup.xe18a40f3422477b4();
		}
	}

	private static void xe4a898cb2250202d(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonGroup ribbonGroup = (RibbonGroup)(object)x4bbc2c453c470189;
		ribbonGroup.x779ac3ee4bc6d0a2();
		ribbonGroup.xa717d6e4d4fc8897();
		((UIElement)ribbonGroup).InvalidateMeasure();
		ribbonGroup.xcb67ad1bbc252863();
	}

	private RibbonPopup x048f126e1332d09c(RibbonPopup xde860fba55c41d76)
	{
		if (ActiveVariant == RibbonGroupVariant.Collapsed)
		{
			return x0f6fa2d798051dcb;
		}
		return null;
	}

	RibbonPopup x1472d9de520d1111.x4317de8e0a33f047(RibbonPopup xde860fba55c41d76)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x048f126e1332d09c
		return this.x048f126e1332d09c(xde860fba55c41d76);
	}
}
