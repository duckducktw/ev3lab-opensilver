using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "TrayState", Name = "InTray")]
[TemplateVisualState(GroupName = "GripperState", Name = "HideGripper")]
[TemplateVisualState(GroupName = "ChevronState", Name = "HideChevron")]
[TemplateVisualState(GroupName = "ChevronedItemsState", Name = "NoChevronedItems")]
[TemplateVisualState(GroupName = "ChevronState", Name = "ShowChevron")]
[TemplateVisualState(GroupName = "ChevronedItemsState", Name = "HasChevronedItems")]
[TemplateVisualState(GroupName = "GripperState", Name = "ShowGripper")]
[TemplateVisualState(GroupName = "TrayState", Name = "NotInTray")]
public class ToolBar : TypedItemsControl<UIElement>
{
	public static readonly DependencyProperty SeparatorStyleProperty;

	private MenuItem x73d4dd8cd2be8c9f;

	private MenuItem xb2ac646845827882;

	private RibbonPopup x0f0cc8872c4b6d05;

	private RibbonPopup x49814704bbbc2d9b;

	private Primitives.ToolBarPanel x5d32edd42a8c653d;

	private Panel x34e82f8b7fd3fafb;

	private Button x6f10764040f28725;

	private Button x538d7b80bbdaf0a0;

	private Splitter xf8d29dd66af26119;

	private bool xb25dfe83f2e163d1;

	private bool x1f05ed3568006032;

	private bool x917b34032bde2a8d = true;

	private bool xd46a4beb5b7e3886;

	private x61cd3386f6564bda x3f934ea3756f0256;

	public bool ShowChevron
	{
		get
		{
			return xd46a4beb5b7e3886;
		}
		set
		{
			if (value != xd46a4beb5b7e3886)
			{
				xd46a4beb5b7e3886 = value;
				xa6124305778d09a2();
			}
		}
	}

	public bool ShowGripper
	{
		get
		{
			return x917b34032bde2a8d;
		}
		set
		{
			if (value != x917b34032bde2a8d)
			{
				x917b34032bde2a8d = value;
				x3951c955ed408748();
			}
		}
	}

	internal bool xff23f6c46f2caa1b
	{
		get
		{
			return x1f05ed3568006032;
		}
		set
		{
			if (value != x1f05ed3568006032)
			{
				x1f05ed3568006032 = value;
				xe0664729fc9da51c();
				x3951c955ed408748();
			}
		}
	}

	internal virtual bool xf1462e76cf3f2e46 => true;

	public bool HasChevronedItems
	{
		get
		{
			return xb25dfe83f2e163d1;
		}
		set
		{
			if (value != xb25dfe83f2e163d1)
			{
				xb25dfe83f2e163d1 = value;
				x8be5ffbd44190b15();
				x0374c21141468059();
			}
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

	static ToolBar()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		SeparatorStyleProperty = DependencyProperty.Register("SeparatorStyle", typeof(Style), typeof(ToolBar), new PropertyMetadata((PropertyChangedCallback)null));
	}

	public ToolBar()
	{
		base.DefaultStyleKey = typeof(ToolBar);
		ToolBarTray.SetLine(this, 1);
	}

	public override void OnApplyTemplate()
	{
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Expected Obj, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected Obj, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected Obj, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected Obj, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (xf8d29dd66af26119 != null)
		{
			goto IL_0290;
		}
		goto IL_02ec;
		IL_0290:
		xf8d29dd66af26119.xe7b96db1194cce56 -= x822210246fed3aa8;
		xf8d29dd66af26119.DragStarted -= x83a4418ca8b0ecc4;
		xf8d29dd66af26119.DragDelta -= x8667d864b020baec;
		xf8d29dd66af26119.DragCompleted -= x41327816ada71864;
		goto IL_02ec;
		IL_02ec:
		if (x73d4dd8cd2be8c9f != null)
		{
			x73d4dd8cd2be8c9f.Activate -= x65202a91f94d3735;
		}
		if (xb2ac646845827882 != null)
		{
			xb2ac646845827882.Activate -= x972ca52692414b35;
		}
		if (x0f0cc8872c4b6d05 != null)
		{
			x0f0cc8872c4b6d05.BeforeOpen -= x973f63f4d2baffa2;
		}
		if (x5d32edd42a8c653d != null)
		{
			x5d32edd42a8c653d.x9ae6d8e6036b80a5 = null;
		}
		if (x34e82f8b7fd3fafb != null && x5d32edd42a8c653d != null)
		{
			x5d32edd42a8c653d.xd36dd6f3a3b55a3b = null;
		}
		x73d4dd8cd2be8c9f = base.GetTemplateChild("TogglePositionMenu") as MenuItem;
		xb2ac646845827882 = base.GetTemplateChild("ToggleMinimizationMenu") as MenuItem;
		x0f0cc8872c4b6d05 = base.GetTemplateChild("CustomizePopup") as RibbonPopup;
		if (0 == 0)
		{
			x49814704bbbc2d9b = base.GetTemplateChild("ChevronPopup") as RibbonPopup;
			x5d32edd42a8c653d = base.GetTemplateChild("Primitives.ToolBarPanel") as Primitives.ToolBarPanel;
			DependencyObject templateChild = base.GetTemplateChild("AlternatePanel");
			x34e82f8b7fd3fafb = (Panel)(object)((templateChild is Panel) ? templateChild : null);
			x6f10764040f28725 = base.GetTemplateChild("MainPopupButton") as Button;
			x538d7b80bbdaf0a0 = base.GetTemplateChild("AlternatePopupButton") as Button;
			xf8d29dd66af26119 = base.GetTemplateChild("Gripper") as Splitter;
			if (xf8d29dd66af26119 != null)
			{
				xf8d29dd66af26119.xe7b96db1194cce56 += x822210246fed3aa8;
				xf8d29dd66af26119.DragStarted += x83a4418ca8b0ecc4;
				xf8d29dd66af26119.DragDelta += x8667d864b020baec;
				xf8d29dd66af26119.DragCompleted += x41327816ada71864;
			}
			if (x73d4dd8cd2be8c9f != null)
			{
				x73d4dd8cd2be8c9f.Activate += x65202a91f94d3735;
			}
			if (xb2ac646845827882 != null)
			{
				xb2ac646845827882.Activate += x972ca52692414b35;
			}
			if (x0f0cc8872c4b6d05 != null)
			{
				x0f0cc8872c4b6d05.BeforeOpen += x973f63f4d2baffa2;
			}
			if (x5d32edd42a8c653d != null)
			{
				x5d32edd42a8c653d.x9ae6d8e6036b80a5 = this;
			}
			if (x5d32edd42a8c653d == null || x34e82f8b7fd3fafb == null)
			{
				goto IL_0040;
			}
		}
		x5d32edd42a8c653d.xd36dd6f3a3b55a3b = x34e82f8b7fd3fafb;
		goto IL_0040;
		IL_0040:
		if (x49814704bbbc2d9b != null)
		{
			xf385c9fc3174cc98();
		}
		x0374c21141468059();
		x8be5ffbd44190b15();
		xe0664729fc9da51c();
		if (true)
		{
			x3951c955ed408748();
			xa6124305778d09a2();
			return;
		}
		goto IL_0290;
	}

	private void xa6124305778d09a2()
	{
		if (ShowChevron)
		{
			VisualStateManager.GoToState((Control)(object)this, "ShowChevron", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "HideChevron", false);
		}
	}

	private void x3951c955ed408748()
	{
		if (xff23f6c46f2caa1b && ShowGripper)
		{
			VisualStateManager.GoToState((Control)(object)this, "ShowGripper", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "HideGripper", false);
		}
	}

	private void x41327816ada71864(object xe0292b9ed559da7d, DragCompletedEventArgs xfbf34718e704c6bc)
	{
		x3f934ea3756f0256 = null;
	}

	private void x8667d864b020baec(object xe0292b9ed559da7d, DragDeltaEventArgs xfbf34718e704c6bc)
	{
		x3f934ea3756f0256.x0d94893048ad64ba(xfbf34718e704c6bc.HorizontalChange, xfbf34718e704c6bc.VerticalChange);
	}

	private void x83a4418ca8b0ecc4(object xe0292b9ed559da7d, DragStartedEventArgs xfbf34718e704c6bc)
	{
	}

	private void x822210246fed3aa8(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		MouseEventArgs e = (MouseEventArgs)xfbf34718e704c6bc;
		xf8d29dd66af26119.x1f9e4fc6efbdfe39 = Application.Current.RootVisual;
		x3f934ea3756f0256 = new x61cd3386f6564bda(this, e.GetPosition((UIElement)null));
	}

	private void xe0664729fc9da51c()
	{
		if (xff23f6c46f2caa1b)
		{
			VisualStateManager.GoToState((Control)(object)this, "InTray", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NotInTray", false);
		}
	}

	private void x8be5ffbd44190b15()
	{
		if (HasChevronedItems)
		{
			VisualStateManager.GoToState((Control)(object)this, "HasChevronedItems", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NoChevronedItems", false);
		}
	}

	private void xf385c9fc3174cc98()
	{
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)x49814704bbbc2d9b);
		Panel val = (Panel)(object)((parent is Panel) ? parent : null);
		if (val != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove((UIElement)(object)x49814704bbbc2d9b);
		}
		if (VisualTreeHelper.GetParent((DependencyObject)(object)x49814704bbbc2d9b) != null)
		{
			throw new InvalidOperationException();
		}
	}

	private void x973f63f4d2baffa2(object xe0292b9ed559da7d, BeforeOpenEventArgs xfbf34718e704c6bc)
	{
		if (((FrameworkElement)this).Parent is Ribbon ribbon && xb2ac646845827882 != null)
		{
			xb2ac646845827882.IsChecked = ribbon.IsMinimized;
		}
	}

	private void x972ca52692414b35(object xe0292b9ed559da7d, ActivateEventArgs xfbf34718e704c6bc)
	{
		if (((FrameworkElement)this).Parent is Ribbon ribbon)
		{
			ribbon.ToggleMinimize();
		}
	}

	private void x65202a91f94d3735(object xe0292b9ed559da7d, ActivateEventArgs xfbf34718e704c6bc)
	{
		if (((FrameworkElement)this).Parent is Ribbon ribbon)
		{
			ribbon.ToolBarPosition = ((ribbon.ToolBarPosition == ToolBarPosition.AboveRibbon) ? ToolBarPosition.BelowRibbon : ToolBarPosition.AboveRibbon);
		}
	}

	private void x0374c21141468059()
	{
		if (x6f10764040f28725 != null)
		{
			x6f10764040f28725.Popup = null;
		}
		if (x538d7b80bbdaf0a0 != null)
		{
			x538d7b80bbdaf0a0.Popup = null;
		}
		if (HasChevronedItems)
		{
			if (x6f10764040f28725 != null)
			{
				x6f10764040f28725.Popup = x49814704bbbc2d9b;
			}
			if (x538d7b80bbdaf0a0 != null)
			{
				x538d7b80bbdaf0a0.Popup = x0f0cc8872c4b6d05;
			}
		}
		else
		{
			if (x538d7b80bbdaf0a0 != null)
			{
				x538d7b80bbdaf0a0.Popup = null;
			}
			if (x6f10764040f28725 != null)
			{
				x6f10764040f28725.Popup = x0f0cc8872c4b6d05;
			}
		}
	}

	protected override void InsertItem(int index, UIElement item)
	{
		base.PrepareContainerForItemOverride((DependencyObject)(object)item, (object)item);
		if (x5d32edd42a8c653d != null)
		{
			((UIElement)x5d32edd42a8c653d).InvalidateMeasure();
		}
	}

	protected override void RemoveItem(int index, UIElement item)
	{
		if (x5d32edd42a8c653d != null)
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)x5d32edd42a8c653d).Children).Contains(item))
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)x5d32edd42a8c653d).Children).Remove(item);
			}
			((UIElement)x5d32edd42a8c653d).InvalidateMeasure();
		}
		if (x34e82f8b7fd3fafb != null && ((PresentationFrameworkCollection<UIElement>)(object)x34e82f8b7fd3fafb.Children).Contains(item))
		{
			((PresentationFrameworkCollection<UIElement>)(object)x34e82f8b7fd3fafb.Children).Remove(item);
		}
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is UIElement;
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		if (element is Separator separator && ((FrameworkElement)separator).Style == null)
		{
			((FrameworkElement)separator).Style = SeparatorStyle;
		}
		if (element is Button button)
		{
			((Control)button).IsTabStop = false;
		}
	}
}
