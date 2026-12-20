using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Divelements.Licensing;
using Divelements.SandRibbon.Primitives;
using Divelements.Util;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "MinimizedState", Name = "Minimized")]
[ContentProperty("Tabs")]
[TemplateVisualState(GroupName = "MinimizedState", Name = "Normal")]
public class Ribbon : TypedItemsControl<RibbonTab>, IRibbonPopupHost, ICustomPopupPlacement, x1472d9de520d1111, xf2fcf01188d973ff, x5eb88e3b74b5e19d
{
	public static readonly DependencyProperty IsMinimizedProperty;

	public static readonly DependencyProperty SelectedTabProperty;

	public static readonly DependencyProperty ControlAreaHeightProperty;

	public static readonly DependencyProperty TabDividerBrushProperty;

	public static readonly DependencyProperty ApplicationNameProperty;

	public static readonly DependencyProperty TitleProperty;

	public static readonly DependencyProperty MinimizedPopupTemplateProperty;

	public static readonly DependencyProperty ApplicationPopupProperty;

	public static readonly DependencyProperty ApplicationButtonImageProperty;

	public static readonly DependencyProperty ToolBarProperty;

	public static readonly DependencyProperty ToolBarPositionProperty;

	private ContentPresenter x202a238bef8d3c25;

	private TabStrip x9d93df28f9fcdf95;

	private ApplicationButton x24d0f8ab5d5e09c6;

	private Button xe04d92f497b88a96;

	private TitleAligner x1d840f76d31542d3;

	private ContentPresenter x842d6ac8eb9e8084;

	private ContentPresenter xbbd55f69dfc5adea;

	private RibbonPopup x601bcce349c28590;

	private RibbonTab xd4cdb1e914d14b03;

	private RibbonTab x0be8ad6e72b4275a;

	private RibbonTab x8259e0b0babfd86e;

	private bool xb226bdd28818af3a = true;

	private bool x487b13521f11dd5b;

	private EditingContextCollection xc32bb4fc7bce2300;

	private xeacedae71c600f57 x23a49a1447874eab;

	private EventHandler xfd501d6426fd8c9c;

	private EventHandler<LivePreviewEventArgs> xcfcafcd1e90e85ff;

	private EventHandler x021ebbfd938e8594;

	RibbonPopup IRibbonPopupHost.Popup
	{
		get
		{
			return x20e5ab60e937a326;
		}
		set
		{
		}
	}

	bool IRibbonPopupHost.IsMouseOver => false;

	[Category("Common")]
	public EditingContextCollection EditingContexts => xc32bb4fc7bce2300;

	public QuickAccessToolBar ToolBar
	{
		get
		{
			return (QuickAccessToolBar)((DependencyObject)this).GetValue(ToolBarProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ToolBarProperty, (object)value);
		}
	}

	public ToolBarPosition ToolBarPosition
	{
		get
		{
			return (ToolBarPosition)((DependencyObject)this).GetValue(ToolBarPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ToolBarPositionProperty, (object)value);
		}
	}

	[Category("Common")]
	public ImageSource ApplicationButtonImage
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ApplicationButtonImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ApplicationButtonImageProperty, (object)value);
		}
	}

	public ApplicationPopup ApplicationPopup
	{
		get
		{
			return (ApplicationPopup)((DependencyObject)this).GetValue(ApplicationPopupProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ApplicationPopupProperty, (object)value);
		}
	}

	private RibbonTab x4fa71e255a53779c
	{
		get
		{
			return xd4cdb1e914d14b03;
		}
		set
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected Obj, but got Unknown
			if (value == xd4cdb1e914d14b03)
			{
				return;
			}
			if (xd4cdb1e914d14b03 != null)
			{
				if (xd4cdb1e914d14b03.x19b1a285c75eb4e0 != null)
				{
					xd4cdb1e914d14b03.x19b1a285c75eb4e0.x5183c0cb54d32ef3 = false;
				}
				Grid val = (Grid)((PresentationFrameworkCollection<object>)(object)((ItemsControl)x20e5ab60e937a326).Items)[0];
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Remove((UIElement)(object)xd4cdb1e914d14b03);
			}
			xd4cdb1e914d14b03 = value;
			if (xd4cdb1e914d14b03 != null)
			{
				if (xd4cdb1e914d14b03.x19b1a285c75eb4e0 != null)
				{
					xd4cdb1e914d14b03.x19b1a285c75eb4e0.x5183c0cb54d32ef3 = true;
				}
				Grid val2 = (Grid)((PresentationFrameworkCollection<object>)(object)((ItemsControl)x20e5ab60e937a326).Items)[0];
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Add((UIElement)(object)xd4cdb1e914d14b03);
				x0be8ad6e72b4275a = xd4cdb1e914d14b03;
			}
		}
	}

	[Category("Common")]
	public bool ShowHelp
	{
		get
		{
			return xb226bdd28818af3a;
		}
		set
		{
			xb226bdd28818af3a = value;
			if (xe04d92f497b88a96 != null)
			{
				((UIElement)xe04d92f497b88a96).Visibility = (!xb226bdd28818af3a ? Visibility.Collapsed : Visibility.Visible);
			}
		}
	}

	internal RibbonPopup x20e5ab60e937a326
	{
		get
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected Obj, but got Unknown
			if (x601bcce349c28590 == null)
			{
				x601bcce349c28590 = new RibbonPopup();
				x601bcce349c28590.x7f6185ee21056a36 = (FrameworkElement)(object)this;
				x601bcce349c28590.Opened += xc31679bbff417f34;
				x601bcce349c28590.Closed += x672506739064e9da;
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)x601bcce349c28590).Items).Add((object)new Grid());
				x601bcce349c28590.xbf67b2300c37ccd6 = (FrameworkElement)(object)this;
				x55cdfb9956dd89b9();
			}
			return x601bcce349c28590;
		}
	}

	public ControlTemplate MinimizedPopupTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ControlTemplate)((DependencyObject)this).GetValue(MinimizedPopupTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimizedPopupTemplateProperty, (object)value);
		}
	}

	[Category("Common")]
	public string ApplicationName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ApplicationNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ApplicationNameProperty, (object)value);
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

	[Category("Brushes")]
	public Brush TabDividerBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(TabDividerBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TabDividerBrushProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double ControlAreaHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ControlAreaHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ControlAreaHeightProperty, (object)value);
		}
	}

	public RibbonTab SelectedTab
	{
		get
		{
			return (RibbonTab)((DependencyObject)this).GetValue(SelectedTabProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedTabProperty, (object)value);
		}
	}

	public bool IsMinimized
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsMinimizedProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsMinimizedProperty, (object)value);
		}
	}

	public Collection<RibbonTab> Tabs => Children;

	public ApplicationButton ApplicationButton => x24d0f8ab5d5e09c6;

	public event EventHandler HelpRequested
	{
		add
		{
			EventHandler eventHandler = xfd501d6426fd8c9c;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xfd501d6426fd8c9c, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = xfd501d6426fd8c9c;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xfd501d6426fd8c9c, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<LivePreviewEventArgs> LivePreview
	{
		add
		{
			EventHandler<LivePreviewEventArgs> eventHandler = xcfcafcd1e90e85ff;
			EventHandler<LivePreviewEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<LivePreviewEventArgs> value2 = (EventHandler<LivePreviewEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xcfcafcd1e90e85ff, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<LivePreviewEventArgs> eventHandler = xcfcafcd1e90e85ff;
			EventHandler<LivePreviewEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<LivePreviewEventArgs> value2 = (EventHandler<LivePreviewEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xcfcafcd1e90e85ff, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler SelectedTabChanged
	{
		add
		{
			EventHandler eventHandler = x021ebbfd938e8594;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x021ebbfd938e8594, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = x021ebbfd938e8594;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x021ebbfd938e8594, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static Ribbon()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		IsMinimizedProperty = DependencyProperty.Register("IsMinimized", typeof(bool), typeof(Ribbon), new PropertyMetadata((object)true, (PropertyChangedCallback)x6bc78da925c3105c));
		SelectedTabProperty = DependencyProperty.Register("SelectedTab", typeof(RibbonTab), typeof(Ribbon), new PropertyMetadata((object)null, (PropertyChangedCallback)xc43337e6065c54e7));
		ControlAreaHeightProperty = DependencyProperty.Register("ControlAreaHeight", typeof(double), typeof(Ribbon), new PropertyMetadata((object)91.0));
		TabDividerBrushProperty = DependencyProperty.Register("TabDividerBrush", typeof(Brush), typeof(Ribbon), new PropertyMetadata((object)null, (PropertyChangedCallback)xef7ecc0a3fb29510));
		ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(Ribbon), new PropertyMetadata((object)string.Empty));
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(Ribbon), new PropertyMetadata((object)string.Empty));
		MinimizedPopupTemplateProperty = DependencyProperty.Register("MinimizedPopupTemplate", typeof(ControlTemplate), typeof(Ribbon), new PropertyMetadata((PropertyChangedCallback)null));
		ApplicationPopupProperty = DependencyProperty.Register("ApplicationPopup", typeof(ApplicationPopup), typeof(Ribbon), new PropertyMetadata((object)null, (PropertyChangedCallback)x58c2b3270c5f1f00));
		ApplicationButtonImageProperty = DependencyProperty.Register("ApplicationButtonImage", typeof(ImageSource), typeof(Ribbon), new PropertyMetadata((PropertyChangedCallback)null));
		ToolBarProperty = DependencyProperty.Register("ToolBar", typeof(QuickAccessToolBar), typeof(Ribbon), new PropertyMetadata((PropertyChangedCallback)xd08af75d89731c48));
		ToolBarPositionProperty = DependencyProperty.Register("ToolBarPosition", typeof(ToolBarPosition), typeof(Ribbon), new PropertyMetadata((object)ToolBarPosition.AboveRibbon, (PropertyChangedCallback)xe7bc8e5fb230ce15));
	}

	public Ribbon()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(Ribbon);
		((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)0;
		xc32bb4fc7bce2300 = new EditingContextCollection(this);
		((FrameworkElement)this).Loaded += x5b25d92845d46d28;
		x23a49a1447874eab = new xeacedae71c600f57((FrameworkElement)(object)this);
		x23a49a1447874eab.xc3cbb378030d9018 += x4b2024e81568f6a9;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (x202a238bef8d3c25 != null)
		{
			x202a238bef8d3c25.Content = null;
		}
		if (x24d0f8ab5d5e09c6 != null)
		{
			x24d0f8ab5d5e09c6.Popup = null;
		}
		if (xe04d92f497b88a96 != null)
		{
			xe04d92f497b88a96.Activate -= xefff1e52423d6d14;
		}
		if (x9d93df28f9fcdf95 != null)
		{
			x9d93df28f9fcdf95.xbe2a289f493df2e9();
			x9d93df28f9fcdf95.xcb17f3db2f6bdf3b -= x9cea0bfc7671e213;
		}
		if (x1d840f76d31542d3 != null)
		{
			if (0 == 0)
			{
			}
			x1d840f76d31542d3.x3d6273588d15c808 = new x094a1501bb843061[0];
			x1d840f76d31542d3.xcf8c46153207efe3 = null;
		}
		if (x842d6ac8eb9e8084 != null)
		{
			x842d6ac8eb9e8084.Content = null;
		}
		if (xbbd55f69dfc5adea != null)
		{
			xbbd55f69dfc5adea.Content = null;
		}
		DependencyObject templateChild = base.GetTemplateChild("SelectedTabPresenter");
		x202a238bef8d3c25 = (ContentPresenter)(object)((templateChild is ContentPresenter) ? templateChild : null);
		x9d93df28f9fcdf95 = base.GetTemplateChild("TabStrip") as TabStrip;
		x24d0f8ab5d5e09c6 = base.GetTemplateChild("ApplicationButton") as ApplicationButton;
		xe04d92f497b88a96 = base.GetTemplateChild("HelpButton") as Button;
		x1d840f76d31542d3 = base.GetTemplateChild("TitleAligner") as TitleAligner;
		DependencyObject templateChild2 = base.GetTemplateChild("BelowToolBarHost");
		x842d6ac8eb9e8084 = (ContentPresenter)(object)((templateChild2 is ContentPresenter) ? templateChild2 : null);
		DependencyObject templateChild3 = base.GetTemplateChild("AboveToolBarHost");
		xbbd55f69dfc5adea = (ContentPresenter)(object)((templateChild3 is ContentPresenter) ? templateChild3 : null);
		if (x202a238bef8d3c25 != null)
		{
			x202a238bef8d3c25.Content = SelectedTab;
		}
		if (x24d0f8ab5d5e09c6 != null)
		{
			x24d0f8ab5d5e09c6.Popup = ApplicationPopup;
		}
		if (xe04d92f497b88a96 != null)
		{
			xe04d92f497b88a96.Activate += xefff1e52423d6d14;
			((UIElement)xe04d92f497b88a96).Visibility = (!ShowHelp ? Visibility.Collapsed : Visibility.Visible);
		}
		if (x9d93df28f9fcdf95 != null)
		{
			x9d93df28f9fcdf95.xcb17f3db2f6bdf3b += x9cea0bfc7671e213;
			x9ae0f77847889d65();
		}
		if (x1d840f76d31542d3 != null)
		{
			x1d840f76d31542d3.xcf8c46153207efe3 = this;
		}
		xccc66260229c097f();
		xe1c55d3245ed9e11();
		xab3f38f2ab5e25e1();
		x751ff25d332ab666();
		xd1f173537e2c4eb4();
	}

	private void xccc66260229c097f()
	{
		if (xbbd55f69dfc5adea != null)
		{
			xbbd55f69dfc5adea.Content = null;
		}
		if (x842d6ac8eb9e8084 != null)
		{
			x842d6ac8eb9e8084.Content = null;
		}
		if (ToolBar != null)
		{
			if (xbbd55f69dfc5adea != null && ToolBarPosition == ToolBarPosition.AboveRibbon)
			{
				xbbd55f69dfc5adea.Content = ToolBar;
			}
			else if (x842d6ac8eb9e8084 != null && ToolBarPosition == ToolBarPosition.BelowRibbon)
			{
				x842d6ac8eb9e8084.Content = ToolBar;
			}
			ToolBar.x7cd007bb61746e99 = ((ToolBarPosition == ToolBarPosition.AboveRibbon) ? x099d1809deb6baa2.x9808a65cafb7d5bc : x099d1809deb6baa2.xa02bed3177fe4bf5);
		}
	}

	internal void x9ae0f77847889d65()
	{
		if (x9d93df28f9fcdf95 != null)
		{
			x9d93df28f9fcdf95.xbe2a289f493df2e9();
			RibbonTab[] array = new RibbonTab[Tabs.Count];
			Tabs.CopyTo(array, 0);
			Array.Sort(array, new x180843f16898f768());
			for (int i = 0; i < array.Length; i++)
			{
				x9d93df28f9fcdf95.xafb37a7c0f960994(i, array[i].x19b1a285c75eb4e0);
			}
		}
	}

	private void xab3f38f2ab5e25e1()
	{
		if (x1d840f76d31542d3 != null && x9d93df28f9fcdf95 != null)
		{
			x1d840f76d31542d3.x3d6273588d15c808 = x9d93df28f9fcdf95.x3d6273588d15c808;
		}
	}

	private void x9cea0bfc7671e213(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		xab3f38f2ab5e25e1();
	}

	private void xd1f173537e2c4eb4()
	{
	}

	private void x5b25d92845d46d28(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		UIElement rootVisual = Application.Current.RootVisual;
		Control val = (Control)(object)((rootVisual is Control) ? rootVisual : null);
		if (val != null)
		{
			((UIElement)val).KeyDown += x2aec25e356632801;
			((UIElement)val).KeyUp += x6bc81f5fa4d43ac2;
		}
	}

	private void x6bc81f5fa4d43ac2(object xe0292b9ed559da7d, KeyEventArgs xfbf34718e704c6bc)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xfbf34718e704c6bc.Key == 6 && x487b13521f11dd5b)
		{
			x487b13521f11dd5b = false;
		}
	}

	private void x2aec25e356632801(object xe0292b9ed559da7d, KeyEventArgs xfbf34718e704c6bc)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if ((int)xfbf34718e704c6bc.Key == 56 && (((int)Keyboard.Modifiers) & 2) == 2)
		{
			ToggleMinimize();
			xfbf34718e704c6bc.Handled = true;
		}
		if ((int)xfbf34718e704c6bc.Key == 6)
		{
			x487b13521f11dd5b = true;
			xfbf34718e704c6bc.Handled = true;
		}
	}

	protected internal virtual void OnLivePreview(LivePreviewEventArgs e)
	{
		if (xcfcafcd1e90e85ff != null)
		{
			xcfcafcd1e90e85ff(this, e);
		}
	}

	protected virtual void OnHelpRequested(EventArgs e)
	{
		if (xfd501d6426fd8c9c != null)
		{
			xfd501d6426fd8c9c(this, e);
		}
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Size result = base.ArrangeOverride(finalSize);
		if (x1d840f76d31542d3 != null)
		{
			TitleAligner titleAligner = x1d840f76d31542d3;
			Point val = ((UIElement)x1d840f76d31542d3).TransformToVisual((UIElement)(object)this).Transform(new Point(0.0, 0.0));
			titleAligner.xc8a7b7ce5c5279ee = val.X;
		}
		return result;
	}

	internal void xc597c4041faa1200(EditingContext xa803e024d9e5680b)
	{
		foreach (RibbonTab tab in Tabs)
		{
			if (tab.EditingContext == xa803e024d9e5680b)
			{
				tab.xc597c4041faa1200();
			}
		}
	}

	internal void xf81d8cf76774e95c()
	{
		x845ea68eafd258e5();
	}

	internal void x845ea68eafd258e5()
	{
		bool flag = false;
		foreach (RibbonTab tab in Tabs)
		{
			EditingContext editingContext = EditingContexts[tab.EditingContextReference];
			if (tab.EditingContext != editingContext)
			{
				tab.EditingContext = editingContext;
				flag = true;
			}
		}
		if (flag)
		{
			x9ae0f77847889d65();
		}
		xdcb107f6994cf0f4();
	}

	private void xdcb107f6994cf0f4()
	{
		if (SelectedTab != null && SelectedTab.EditingContext != null && !SelectedTab.EditingContext.IsAvailable)
		{
			SelectedTab = x94061a4d4bffd7e5();
		}
	}

	private void xefff1e52423d6d14(object xe0292b9ed559da7d, ActivateEventArgs xfbf34718e704c6bc)
	{
		OnHelpRequested(xfbf34718e704c6bc);
	}

	private void x751ff25d332ab666()
	{
		if (IsMinimized)
		{
			VisualStateManager.GoToState((Control)(object)this, "Minimized", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Normal", false);
		}
	}

	internal void x370cc430e440c58b()
	{
		if (x1d840f76d31542d3 != null)
		{
			((UIElement)x1d840f76d31542d3).InvalidateMeasure();
		}
	}

	internal GeneralTransform x3d7c94f1351bc45d(UIElement x4bbc2c453c470189)
	{
		if (x9d93df28f9fcdf95 != null)
		{
			return ((UIElement)x9d93df28f9fcdf95).TransformToVisual(x4bbc2c453c470189);
		}
		return ((UIElement)this).TransformToVisual(x4bbc2c453c470189);
	}

	private void x4b2024e81568f6a9(object xe0292b9ed559da7d, xeb676b76f29745d2 xfbf34718e704c6bc)
	{
		if (SelectedTab != null && !x870fd9e9e2051cb5.x9834ddb0e0bd5996.x8c84b6fad60c11f5)
		{
			xfbf34718e704c6bc.x67e72938a8724f86 = true;
			int num = Convert.ToInt32(xfbf34718e704c6bc.xc23e48392ede9acb) * -1;
			for (int i = 0; i < Math.Abs(num); i++)
			{
				x93fd460a92693e15(num > 0);
			}
		}
	}

	private void x93fd460a92693e15(bool xfedb3635e0d89070)
	{
		RibbonTab[] array = new RibbonTab[Tabs.Count];
		Tabs.CopyTo(array, 0);
		Array.Sort(array, new x180843f16898f768());
		int num = Array.IndexOf(array, SelectedTab);
		if (num == -1)
		{
			return;
		}
		while (true)
		{
			num = (xfedb3635e0d89070 ? (num + 1) : (num - 1));
			if (num >= array.Length || num < 0)
			{
				break;
			}
			if (array[num].EditingContext == null || array[num].EditingContext.IsAvailable)
			{
				SelectedTab = array[num];
				break;
			}
		}
	}

	private void x75d4144cc626f5ee()
	{
		if (x0be8ad6e72b4275a != null)
		{
			x2a8c78fe2b8bf886(x0be8ad6e72b4275a);
		}
	}

	void xf2fcf01188d973ff.xbed1e1d3216e647c()
	{
		//ILSpy generated this explicit interface implementation from .override directive in x75d4144cc626f5ee
		this.x75d4144cc626f5ee();
	}

	private void x23a0c559be795566(MouseEventArgs xfbf34718e704c6bc)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		RibbonTab ribbonTab = null;
		foreach (RibbonTab tab in Tabs)
		{
			if (tab.x19b1a285c75eb4e0 != null && (int)((UIElement)tab.x19b1a285c75eb4e0).Visibility == 0)
			{
				Size renderSize = ((UIElement)tab.x19b1a285c75eb4e0).RenderSize;
				double width = renderSize.Width;
				Size renderSize2 = ((UIElement)tab.x19b1a285c75eb4e0).RenderSize;
				Rect val = new Rect(0.0, 0.0, width, renderSize2.Height);
				if (val.Contains(xfbf34718e704c6bc.GetPosition((UIElement)(object)tab.x19b1a285c75eb4e0)))
				{
					ribbonTab = tab;
					break;
				}
			}
		}
		if (ribbonTab != null && ribbonTab != x0be8ad6e72b4275a)
		{
			ShowTab(ribbonTab, focus: false);
		}
	}

	void x5eb88e3b74b5e19d.x5717f71aef8b8e62(MouseEventArgs xfbf34718e704c6bc)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x23a0c559be795566
		this.x23a0c559be795566(xfbf34718e704c6bc);
	}

	private void x55cdfb9956dd89b9()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		string text = "<ItemsPanelTemplate xmlns='http://schemas.microsoft.com/client/2007' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'><Grid /></ItemsPanelTemplate>";
		((ItemsControl)x20e5ab60e937a326).ItemsPanel = (ItemsPanelTemplate)XamlReader.Load(text);
	}

	private void xc31679bbff417f34(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
	}

	private void x672506739064e9da(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x4fa71e255a53779c = null;
	}

	public void ShowTab(RibbonTab tab, bool focus)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (tab == null)
		{
			throw new ArgumentNullException("tab");
		}
		if (!Tabs.Contains(tab))
		{
			throw new ArgumentOutOfRangeException("tab");
		}
		if (tab.EditingContext != null && !tab.EditingContext.IsAvailable)
		{
			throw new InvalidOperationException();
		}
		if (SelectedTab == null)
		{
			x3026cf77c8dbd10f.x0b41aec5f81e0501();
			((FrameworkElement)(Grid)((PresentationFrameworkCollection<object>)(object)((ItemsControl)x20e5ab60e937a326).Items)[0]).Height = ControlAreaHeight;
			x4fa71e255a53779c = tab;
			((Control)x20e5ab60e937a326).Template = MinimizedPopupTemplate;
			x870fd9e9e2051cb5.x9834ddb0e0bd5996.xe7f1ba969defd20b(x20e5ab60e937a326, xc301afa072787492: true, focus ? LaunchPopupFocusAction.FocusFirstItem : LaunchPopupFocusAction.FocusPopup);
			x370cc430e440c58b();
			x8259e0b0babfd86e = tab;
		}
		else
		{
			SelectedTab = tab;
		}
	}

	private Rect x2d20692adc0ae47e(RibbonPopup x601bcce349c28590, UIElement x36225eca63fdb484, Size xe0fd761af10d10b8)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform val = ((UIElement)this).TransformToVisual(x36225eca63fdb484);
		Size renderSize = ((UIElement)this).RenderSize;
		Point val2 = val.Transform(new Point(1.0, renderSize.Height));
		double x = val2.X;
		GeneralTransform val3 = ((UIElement)this).TransformToVisual(x36225eca63fdb484);
		Size renderSize2 = ((UIElement)this).RenderSize;
		Point val4 = val3.Transform(new Point(1.0, renderSize2.Height - 2.0));
		double y = val4.Y;
		if (x4fa71e255a53779c != null && x4fa71e255a53779c.x19b1a285c75eb4e0 != null)
		{
			GeneralTransform val5 = ((UIElement)x4fa71e255a53779c.x19b1a285c75eb4e0).TransformToVisual(x36225eca63fdb484);
			Size renderSize3 = ((UIElement)x4fa71e255a53779c.x19b1a285c75eb4e0).RenderSize;
			Point val6 = val5.Transform(new Point(0.0, renderSize3.Height - 1.0));
			y = val6.Y;
		}
		return new Rect(new Point(x, y), new Size(((FrameworkElement)this).ActualWidth - 2.0, xe0fd761af10d10b8.Height));
	}

	Rect ICustomPopupPlacement.CalculatePlacementRect(RibbonPopup x601bcce349c28590, UIElement x36225eca63fdb484, Size xe0fd761af10d10b8)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x2d20692adc0ae47e
		return this.x2d20692adc0ae47e(x601bcce349c28590, x36225eca63fdb484, xe0fd761af10d10b8);
	}

	protected override void InsertItem(int index, RibbonTab item)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		item.xcf8c46153207efe3 = this;
		TabStripTab tabStripTab = new TabStripTab();
		tabStripTab.RibbonTab = item;
		item.x19b1a285c75eb4e0 = tabStripTab;
		x9ae0f77847889d65();
		x845ea68eafd258e5();
		if (SelectedTab == null)
		{
			SelectedTab = x94061a4d4bffd7e5();
		}
		Size renderSize = ((UIElement)this).RenderSize;
		if (renderSize.Width != 0.0 && SelectedTab != null)
		{
			RibbonTab selectedTab = SelectedTab;
			SelectedTab = null;
			SelectedTab = selectedTab;
		}
	}

	protected override void RemoveItem(int index, RibbonTab item)
	{
		x845ea68eafd258e5();
		if (SelectedTab == item)
		{
			SelectedTab = x94061a4d4bffd7e5();
		}
		item.xcf8c46153207efe3 = null;
		TabStripTab x19b1a285c75eb4e = item.x19b1a285c75eb4e0;
		item.x19b1a285c75eb4e0 = null;
		x19b1a285c75eb4e.RibbonTab = null;
		if (x9d93df28f9fcdf95 != null)
		{
			x9d93df28f9fcdf95.x650af1182ca8a54c(x19b1a285c75eb4e);
		}
	}

	private RibbonTab x94061a4d4bffd7e5()
	{
		foreach (RibbonTab tab in Tabs)
		{
			if (tab.EditingContext == null || tab.EditingContext.IsAvailable)
			{
				return tab;
			}
		}
		return null;
	}

	private static void xd08af75d89731c48(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Ribbon ribbon = (Ribbon)(object)x800a2ad83daa6425;
		QuickAccessToolBar quickAccessToolBar = (QuickAccessToolBar)xfbf34718e704c6bc.OldValue;
		QuickAccessToolBar quickAccessToolBar2 = (QuickAccessToolBar)xfbf34718e704c6bc.NewValue;
		if (quickAccessToolBar != null)
		{
			ribbon.RemoveAlternativeItem((UIElement)(object)quickAccessToolBar);
			quickAccessToolBar.x7cd007bb61746e99 = x099d1809deb6baa2.x1984d38eabc13ef8;
		}
		if (quickAccessToolBar2 != null)
		{
			ribbon.InsertAlternativeItem((UIElement)(object)quickAccessToolBar2);
		}
		ribbon.xccc66260229c097f();
	}

	private static void xe7bc8e5fb230ce15(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Ribbon ribbon = (Ribbon)(object)x4bbc2c453c470189;
		ribbon.xd1f173537e2c4eb4();
		ribbon.xccc66260229c097f();
	}

	private static void x58c2b3270c5f1f00(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Ribbon ribbon = (Ribbon)(object)x4bbc2c453c470189;
		ApplicationPopup applicationPopup = (ApplicationPopup)xfbf34718e704c6bc.OldValue;
		ApplicationPopup applicationPopup2 = (ApplicationPopup)xfbf34718e704c6bc.NewValue;
		if (applicationPopup != null)
		{
			ribbon.RemoveAlternativeItem((UIElement)(object)applicationPopup);
		}
		if (applicationPopup2 != null)
		{
			ribbon.InsertAlternativeItem((UIElement)(object)applicationPopup2);
		}
		if (ribbon.x24d0f8ab5d5e09c6 != null)
		{
			ribbon.x24d0f8ab5d5e09c6.Popup = applicationPopup2;
		}
	}

	private static void xef7ecc0a3fb29510(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Ribbon ribbon = (Ribbon)(object)x4bbc2c453c470189;
		ribbon.xe1c55d3245ed9e11();
	}

	private void xe1c55d3245ed9e11()
	{
		if (x9d93df28f9fcdf95 != null)
		{
			x9d93df28f9fcdf95.DividerBrush = TabDividerBrush;
		}
	}

	private static void xc43337e6065c54e7(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Ribbon ribbon = (Ribbon)(object)x4bbc2c453c470189;
		if (ribbon.SelectedTab != null && !ribbon.Tabs.Contains(ribbon.SelectedTab))
		{
			throw new InvalidOperationException();
		}
		if (ribbon.SelectedTab != null)
		{
			ribbon.SelectedTab.IsSelected = true;
		}
		if (xfbf34718e704c6bc.OldValue is RibbonTab ribbonTab)
		{
			ribbonTab.IsSelected = false;
		}
		if (ribbon.SelectedTab != null && ribbon.x4fa71e255a53779c == ribbon.SelectedTab)
		{
			x870fd9e9e2051cb5.x9834ddb0e0bd5996.xa3d67626f8dfea9e(x225aac3187b6dc21: false);
		}
		if (ribbon.x202a238bef8d3c25 != null)
		{
			ribbon.x202a238bef8d3c25.Content = ribbon.SelectedTab;
		}
		ribbon.IsMinimized = ribbon.SelectedTab == null;
		ribbon.OnSelectedTabChanged(EventArgs.Empty);
	}

	protected virtual void OnSelectedTabChanged(EventArgs e)
	{
		if (x021ebbfd938e8594 != null)
		{
			x021ebbfd938e8594(this, e);
		}
	}

	private static void x6bc78da925c3105c(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Ribbon ribbon = (Ribbon)(object)x4bbc2c453c470189;
		ribbon.x751ff25d332ab666();
	}

	public void ToggleMinimize()
	{
		if (SelectedTab != null)
		{
			x8259e0b0babfd86e = SelectedTab;
			SelectedTab = null;
		}
		else if (x8259e0b0babfd86e != null && Tabs.Contains(x8259e0b0babfd86e) && (x8259e0b0babfd86e.EditingContext == null || x8259e0b0babfd86e.EditingContext.IsAvailable))
		{
			SelectedTab = x8259e0b0babfd86e;
		}
		else
		{
			SelectedTab = x94061a4d4bffd7e5();
		}
	}

	internal void x2a8c78fe2b8bf886(RibbonTab x067d6ddeefb41622)
	{
		if (SelectedTab == x067d6ddeefb41622)
		{
			x8259e0b0babfd86e = SelectedTab;
			SelectedTab = null;
			return;
		}
		SelectedTab = x067d6ddeefb41622;
		if (x067d6ddeefb41622.IsContextual)
		{
			x370cc430e440c58b();
		}
	}

	internal static void xbef4bcbbda14cf39(UIElement xccb63ca5f63dc470)
	{
		if (x870fd9e9e2051cb5.x9834ddb0e0bd5996.x8c84b6fad60c11f5 && RibbonPopup.GetShouldDismissPopup(xccb63ca5f63dc470))
		{
			x870fd9e9e2051cb5.x9834ddb0e0bd5996.xa3d67626f8dfea9e(x225aac3187b6dc21: true);
		}
	}

	public static void ActivateProduct(string licenseKey)
	{
		x82d9ac98ca71b857.x8aad3d0d5bf60719(licenseKey);
	}

	private RibbonPopup x048f126e1332d09c(RibbonPopup xde860fba55c41d76)
	{
		if (IsMinimized && !(xde860fba55c41d76 is ApplicationPopup))
		{
			return x20e5ab60e937a326;
		}
		return null;
	}

	RibbonPopup x1472d9de520d1111.x4317de8e0a33f047(RibbonPopup xde860fba55c41d76)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x048f126e1332d09c
		return this.x048f126e1332d09c(xde860fba55c41d76);
	}
}
