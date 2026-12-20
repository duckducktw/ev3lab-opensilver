using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "ContextualState", Name = "Contextual")]
[TemplateVisualState(GroupName = "ContextualState", Name = "NotContextual")]
public class RibbonTab : ItemsControl
{
	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty IsContextualProperty;

	public static readonly DependencyProperty EditingContextProperty;

	public static readonly DependencyProperty IsSelectedProperty;

	private TabStripTab xe748cf7533c3400f;

	private Ribbon x7dbf5865e0ab6623;

	private string x764a8340a5ede53d = string.Empty;

	private Border x552d66ebb3090ff6;

	private Border x306d4255f775d1fa;

	[Category("Common")]
	[DefaultValue("")]
	public string EditingContextReference
	{
		get
		{
			return x764a8340a5ede53d;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			value = value.ToUpper();
			x764a8340a5ede53d = value;
			if (xcf8c46153207efe3 != null)
			{
				xcf8c46153207efe3.x845ea68eafd258e5();
			}
		}
	}

	internal Ribbon xcf8c46153207efe3
	{
		get
		{
			return x7dbf5865e0ab6623;
		}
		set
		{
			x7dbf5865e0ab6623 = value;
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

	internal TabStripTab x19b1a285c75eb4e0
	{
		get
		{
			return xe748cf7533c3400f;
		}
		set
		{
			if (value != xe748cf7533c3400f)
			{
				xe748cf7533c3400f = value;
				x30f9e6d4fdc4062f();
			}
		}
	}

	public EditingContext EditingContext
	{
		get
		{
			return (EditingContext)((DependencyObject)this).GetValue(EditingContextProperty);
		}
		internal set
		{
			((DependencyObject)this).SetValue(EditingContextProperty, (object)value);
		}
	}

	public bool IsContextual
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsContextualProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsContextualProperty, (object)value);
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

	static RibbonTab()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(RibbonTab), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x960926b0f5d831bc));
		IsContextualProperty = DependencyProperty.Register("IsContextual", typeof(bool), typeof(RibbonTab), new PropertyMetadata((object)false, (PropertyChangedCallback)x4bbf35c6d5e37826));
		EditingContextProperty = DependencyProperty.Register("EditingContext", typeof(EditingContext), typeof(RibbonTab), new PropertyMetadata((object)null, (PropertyChangedCallback)x625d3e3d3ad2651c));
		IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(RibbonTab), new PropertyMetadata((object)false, (PropertyChangedCallback)x145cb8eba952d57b));
	}

	public RibbonTab()
	{
		base.DefaultStyleKey = typeof(RibbonTab);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("OuterBorder");
		x552d66ebb3090ff6 = (Border)(object)((templateChild is Border) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("InnerBorder");
		x306d4255f775d1fa = (Border)(object)((templateChild2 is Border) ? templateChild2 : null);
		x73724637395ff5de();
	}

	private void x73724637395ff5de()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (IsContextual)
		{
			VisualStateManager.GoToState((Control)(object)this, "Contextual", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NotContextual", false);
		}
		if (x552d66ebb3090ff6 != null)
		{
			if (IsContextual)
			{
				x552d66ebb3090ff6.Background = xee09afad4c340c51(EditingContext.Color);
			}
			else
			{
				x552d66ebb3090ff6.Background = ((Control)this).Background;
			}
		}
	}

	internal void xc597c4041faa1200()
	{
		x73724637395ff5de();
	}

	private Brush xee09afad4c340c51(Color x6c50a99faab7d741)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		LinearGradientBrush val = new LinearGradientBrush();
		val.EndPoint = new Point(0.0, 1.0);
		GradientStopCollection gradientStops = ((GradientBrush)val).GradientStops;
		GradientStop val2 = new GradientStop();
		val2.Offset = -0.5;
		val2.Color = x6c50a99faab7d741;
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops).Add(val2);
		GradientStopCollection gradientStops2 = ((GradientBrush)val).GradientStops;
		GradientStop val3 = new GradientStop();
		val3.Offset = 0.2;
		val3.Color = ColorPicker.x74bdc417575c0599(x6c50a99faab7d741, Color.FromArgb(byte.MaxValue, (byte)254, (byte)254, (byte)254), 0.95f);
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops2).Add(val3);
		GradientStopCollection gradientStops3 = ((GradientBrush)val).GradientStops;
		GradientStop val4 = new GradientStop();
		val4.Offset = 0.2;
		val4.Color = ColorPicker.x74bdc417575c0599(x6c50a99faab7d741, Color.FromArgb(byte.MaxValue, (byte)250, (byte)250, (byte)250), 0.95f);
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops3).Add(val4);
		GradientStopCollection gradientStops4 = ((GradientBrush)val).GradientStops;
		GradientStop val5 = new GradientStop();
		val5.Offset = 0.4;
		val5.Color = Color.FromArgb(byte.MaxValue, (byte)248, (byte)248, (byte)248);
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops4).Add(val5);
		GradientStopCollection gradientStops5 = ((GradientBrush)val).GradientStops;
		GradientStop val6 = new GradientStop();
		val6.Offset = 0.95;
		val6.Color = Color.FromArgb(byte.MaxValue, (byte)254, (byte)254, (byte)254);
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops5).Add(val6);
		GradientStopCollection gradientStops6 = ((GradientBrush)val).GradientStops;
		GradientStop val7 = new GradientStop();
		val7.Offset = 1.0;
		val7.Color = Color.FromArgb(byte.MaxValue, (byte)229, (byte)229, (byte)229);
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops6).Add(val7);
		return (Brush)(object)val;
	}

	private void x30f9e6d4fdc4062f()
	{
		if (x19b1a285c75eb4e0 != null)
		{
			x19b1a285c75eb4e0.Text = Text;
			x19b1a285c75eb4e0.IsSelected = IsSelected;
			((UIElement)x19b1a285c75eb4e0).Visibility = ((EditingContext != null && !EditingContext.IsAvailable) ? Visibility.Collapsed : Visibility.Visible);
			DependencyObject parent = ((FrameworkElement)x19b1a285c75eb4e0).Parent;
			Panel val = (Panel)(object)((parent is Panel) ? parent : null);
			if (val != null)
			{
				((UIElement)val).InvalidateMeasure();
			}
			if (xcf8c46153207efe3 != null)
			{
				xcf8c46153207efe3.x370cc430e440c58b();
			}
		}
	}

	private void x390222353a4ca71a(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x30f9e6d4fdc4062f();
	}

	protected sealed override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new RibbonGroup();
	}

	protected sealed override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is RibbonGroup;
	}

	private static void x145cb8eba952d57b(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonTab ribbonTab = (RibbonTab)(object)x4bbc2c453c470189;
		ribbonTab.x30f9e6d4fdc4062f();
	}

	private static void x625d3e3d3ad2651c(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonTab ribbonTab = (RibbonTab)(object)x800a2ad83daa6425;
		EditingContext editingContext = (EditingContext)xfbf34718e704c6bc.OldValue;
		EditingContext editingContext2 = (EditingContext)xfbf34718e704c6bc.NewValue;
		if (editingContext != null)
		{
			editingContext.IsAvailableChanged -= ribbonTab.x390222353a4ca71a;
		}
		if (editingContext2 != null)
		{
			editingContext2.IsAvailableChanged += ribbonTab.x390222353a4ca71a;
		}
		ribbonTab.IsContextual = editingContext2 != null;
		ribbonTab.x30f9e6d4fdc4062f();
	}

	private static void x4bbf35c6d5e37826(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonTab ribbonTab = (RibbonTab)(object)x4bbc2c453c470189;
		ribbonTab.x73724637395ff5de();
	}

	private static void x960926b0f5d831bc(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonTab ribbonTab = (RibbonTab)(object)x4bbc2c453c470189;
		ribbonTab.x30f9e6d4fdc4062f();
	}
}
