using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Divelements.SandRibbon.Primitives;

[TemplateVisualState(GroupName = "InteractionState", Name = "MouseOver")]
[TemplateVisualState(GroupName = "InteractionState", Name = "Normal")]
[TemplateVisualState(GroupName = "InteractionState", Name = "SelectedMouseOver")]
[TemplateVisualState(GroupName = "InteractionState", Name = "Selected")]
public class TabStripTab : Control
{
	public static readonly DependencyProperty RibbonTabProperty;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty IsSelectedProperty;

	private double xf88c804368d3bdd3;

	private double x8a75e5ab17cd7240;

	private bool x5efe90d754601b85;

	private bool x41a39743a6d194f1;

	private bool x448f372ec5fcdc09;

	private DateTime x48b188c70d66fc90 = DateTime.MinValue;

	public bool IsSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSelectedProperty, (object)value);
		}
	}

	internal bool x5183c0cb54d32ef3
	{
		get
		{
			return x41a39743a6d194f1;
		}
		set
		{
			if (value != x41a39743a6d194f1)
			{
				x41a39743a6d194f1 = value;
				x3a7cd1ff031aefb4(x1b44719614d9d99a: true);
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
				x3a7cd1ff031aefb4(x1b44719614d9d99a: true);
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
				x3a7cd1ff031aefb4(x1b44719614d9d99a: true);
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

	public RibbonTab RibbonTab
	{
		get
		{
			return (RibbonTab)((DependencyObject)this).GetValue(RibbonTabProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RibbonTabProperty, (object)value);
		}
	}

	internal double x03bc338544fe4824
	{
		get
		{
			return x8a75e5ab17cd7240;
		}
		set
		{
			x8a75e5ab17cd7240 = value;
		}
	}

	internal double x7175d173330fa441
	{
		get
		{
			return xf88c804368d3bdd3;
		}
		set
		{
			xf88c804368d3bdd3 = value;
		}
	}

	static TabStripTab()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		RibbonTabProperty = DependencyProperty.Register("RibbonTab", typeof(RibbonTab), typeof(TabStripTab), new PropertyMetadata((object)null, (PropertyChangedCallback)xb14d4f0192c54396));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(TabStripTab), new PropertyMetadata((object)string.Empty));
		IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(TabStripTab), new PropertyMetadata((object)false, (PropertyChangedCallback)x145cb8eba952d57b));
	}

	public TabStripTab()
	{
		base.DefaultStyleKey = typeof(TabStripTab);
		((Control)this).IsTabStop = false;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		x3a7cd1ff031aefb4(x1b44719614d9d99a: false);
	}

	private void x3a7cd1ff031aefb4(bool x1b44719614d9d99a)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		x1b44719614d9d99a = false;
		if (IsSelected && (x41b6f11561b31448 || xd11e48497dedee79))
		{
			if (RibbonTab != null && RibbonTab.IsContextual)
			{
				xf29fd2bc1fff1fba(RibbonTab.EditingContext.Color, x753f06f9b5cd6e0d: true);
			}
			VisualStateManager.GoToState((Control)(object)this, "SelectedMouseOver", x1b44719614d9d99a);
		}
		else if (IsSelected || x5183c0cb54d32ef3)
		{
			if (RibbonTab != null && RibbonTab.IsContextual)
			{
				xf29fd2bc1fff1fba(RibbonTab.EditingContext.Color, x753f06f9b5cd6e0d: false);
			}
			VisualStateManager.GoToState((Control)(object)this, "Selected", x1b44719614d9d99a);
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

	private VisualState xcea639122ad06fe1(string x4672630ce691dc01, string xbaedb235e4ea768c)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		DependencyObject templateChild = base.GetTemplateChild("LeftShadow");
		Rectangle val = (Rectangle)(object)((templateChild is Rectangle) ? templateChild : null);
		if (val != null)
		{
			DependencyObject parent = ((FrameworkElement)val).Parent;
			IList visualStateGroups = VisualStateManager.GetVisualStateGroups((FrameworkElement)(object)((parent is FrameworkElement) ? parent : null));
			if (visualStateGroups != null)
			{
				foreach (VisualStateGroup item in visualStateGroups)
				{
					VisualStateGroup val2 = item;
					if (!(val2.Name == x4672630ce691dc01))
					{
						continue;
					}
					foreach (VisualState state in val2.States)
					{
						VisualState val3 = state;
						if (val3.Name == xbaedb235e4ea768c)
						{
							return val3;
						}
					}
				}
			}
		}
		return null;
	}

	private void xf29fd2bc1fff1fba(Color x6c50a99faab7d741, bool x753f06f9b5cd6e0d)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		VisualState val = xcea639122ad06fe1("InteractionState", x753f06f9b5cd6e0d ? "SelectedMouseOver" : "Selected");
		if (val != null)
		{
			Storyboard storyboard = val.Storyboard;
			if (x753f06f9b5cd6e0d)
			{
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[0]).To = Color.FromArgb(byte.MaxValue, (byte)217, (byte)185, (byte)127);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[1]).To = Color.FromArgb(byte.MaxValue, (byte)217, (byte)185, (byte)127);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[2]).To = Color.FromArgb(byte.MaxValue, (byte)220, (byte)186, (byte)128);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[3]).To = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)189);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[4]).To = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)189);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[5]).To = Color.FromArgb(byte.MaxValue, (byte)248, (byte)235, (byte)197);
			}
			else
			{
				Color x6d9a095d183b6b = Color.FromArgb(byte.MaxValue, (byte)194, (byte)194, (byte)194);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[0]).To = ColorPicker.x74bdc417575c0599(x6d9a095d183b6b, x6c50a99faab7d741, 0.1f);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[1]).To = ColorPicker.x74bdc417575c0599(x6d9a095d183b6b, x6c50a99faab7d741, 0.1f);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[2]).To = ColorPicker.x74bdc417575c0599(x6d9a095d183b6b, x6c50a99faab7d741, 0.1f);
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[3]).To = x6c50a99faab7d741;
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[4]).To = x6c50a99faab7d741;
				((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[5]).To = ColorPicker.x74bdc417575c0599(x6c50a99faab7d741, System.Windows.Media.Colors.White, 0.45f);
			}
			((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[6]).To = ColorPicker.x74bdc417575c0599(x6c50a99faab7d741, System.Windows.Media.Colors.White, 0.3f);
			((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[7]).To = ColorPicker.x74bdc417575c0599(x6c50a99faab7d741, System.Windows.Media.Colors.White, 0.5f);
			((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[8]).To = ColorPicker.x74bdc417575c0599(x6c50a99faab7d741, System.Windows.Media.Colors.White, 0.5f);
			((ColorAnimation)((PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)[9]).To = ColorPicker.x74bdc417575c0599(x6c50a99faab7d741, System.Windows.Media.Colors.White, 0.7f);
		}
	}

	internal virtual void x0576c9602c050944(ActivateEventArgs xfbf34718e704c6bc)
	{
		((RibbonTab != null) ? (((FrameworkElement)RibbonTab).Parent as Ribbon) : null)?.ShowTab(RibbonTab, xfbf34718e704c6bc.ActivationMethod == ActivationMethod.Keyboard);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (!e.Handled && RibbonTab != null && RibbonTab.xcf8c46153207efe3 != null)
		{
			if (DateTime.Now < x48b188c70d66fc90.AddMilliseconds(500.0))
			{
				RibbonTab.xcf8c46153207efe3.x2a8c78fe2b8bf886(RibbonTab);
				x48b188c70d66fc90 = DateTime.MinValue;
			}
			else
			{
				x0576c9602c050944(new ActivateEventArgs(ActivationMethod.Mouse));
				x48b188c70d66fc90 = DateTime.Now;
			}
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

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		xd11e48497dedee79 = true;
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		xd11e48497dedee79 = false;
	}

	private static void x145cb8eba952d57b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		TabStripTab tabStripTab = (TabStripTab)(object)x4bbc2c453c470189;
		tabStripTab.x3a7cd1ff031aefb4(x1b44719614d9d99a: false);
		((Control)tabStripTab).IsTabStop = tabStripTab.IsSelected;
	}

	private static void xb14d4f0192c54396(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		TabStripTab tabStripTab = (TabStripTab)(object)x4bbc2c453c470189;
		tabStripTab.x3a7cd1ff031aefb4(x1b44719614d9d99a: false);
	}
}
