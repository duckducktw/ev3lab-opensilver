using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_DepthScale", Type = typeof(ScaleTransform))]
[TemplatePart(Name = "PART_Bubbles", Type = typeof(Bubbles))]
[DefaultProperty("FluidHeight")]
[TemplatePart(Name = "PART_DepthScale2", Type = typeof(ScaleTransform))]
public class GlassContainer : Control
{
	public static readonly DependencyProperty FluidHeightProperty;

	public static readonly DependencyProperty BubbleCountProperty;

	public static readonly DependencyProperty BubbleSizeProperty;

	public static readonly DependencyProperty BubbleGrowTimeProperty;

	public static readonly DependencyProperty BubbleRiseTimeProperty;

	public static readonly DependencyProperty DisplayBubblesProperty;

	public static readonly DependencyProperty BubbleBrushProperty;

	private Bubbles _privateBackingFieldForProperty_Bubbles;

	private ScaleTransform _privateBackingFieldForProperty_DepthScale;

	private ScaleTransform _privateBackingFieldForProperty_DepthScale2;

	[Category("Value")]
	public double FluidHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(FluidHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FluidHeightProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public int BubbleCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleCountProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public double BubbleSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BubbleSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleSizeProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public int BubbleGrowTime
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleGrowTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleGrowTimeProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public int BubbleRiseTime
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleRiseTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleRiseTimeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public bool DisplayBubbles
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DisplayBubblesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DisplayBubblesProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush BubbleBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BubbleBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleBrushProperty, (object)value);
		}
	}

	protected Bubbles Bubbles => _privateBackingFieldForProperty_Bubbles;

	protected ScaleTransform DepthScale => _privateBackingFieldForProperty_DepthScale;

	protected ScaleTransform DepthScale2 => _privateBackingFieldForProperty_DepthScale2;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static GlassContainer()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		BubbleCountProperty = DependencyProperty.Register("BubbleCount", typeof(int), typeof(GlassContainer), new PropertyMetadata((object)10));
		BubbleSizeProperty = DependencyProperty.Register("BubbleSize", typeof(double), typeof(GlassContainer), new PropertyMetadata((object)10.0));
		BubbleGrowTimeProperty = DependencyProperty.Register("BubbleGrowTime", typeof(int), typeof(GlassContainer), new PropertyMetadata((object)500));
		BubbleRiseTimeProperty = DependencyProperty.Register("BubbleRiseTime", typeof(int), typeof(GlassContainer), new PropertyMetadata((object)2000));
		DisplayBubblesProperty = DependencyProperty.Register("DisplayBubbles", typeof(bool), typeof(GlassContainer), new PropertyMetadata((object)true));
		BubbleBrushProperty = DependencyProperty.Register("BubbleBrush", typeof(Brush), typeof(GlassContainer), new PropertyMetadata((object)null));
		FluidHeightProperty = DependencyProperty.Register("FluidHeight", typeof(double), typeof(GlassContainer), new PropertyMetadata((object)0.0, (PropertyChangedCallback)FluidHeightChangedShim));
	}

	public GlassContainer()
	{
		base.DefaultStyleKey = typeof(GlassContainer);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = Bubbles;
		_privateBackingFieldForProperty_Bubbles = base.GetTemplateChild("PART_Bubbles") as Bubbles;
		_ = DepthScale;
		DependencyObject templateChild = base.GetTemplateChild("PART_DepthScale");
		_privateBackingFieldForProperty_DepthScale = (ScaleTransform)(object)((templateChild is ScaleTransform) ? templateChild : null);
		_ = DepthScale2;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_DepthScale2");
		_privateBackingFieldForProperty_DepthScale2 = (ScaleTransform)(object)((templateChild2 is ScaleTransform) ? templateChild2 : null);
		InitializeTemplateParts();
	}

	private static void FluidHeightChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GlassContainer glassContainer = (GlassContainer)(object)d;
		object newValue = e.NewValue;
		object obj = FluidHeightCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)glassContainer).SetValue(FluidHeightProperty, obj);
		}
		else
		{
			glassContainer.OnFluidHeightChanged();
		}
	}

	private void InitializeTemplateParts()
	{
		OnFluidHeightChanged();
	}

	private void OnFluidHeightChanged()
	{
		if (DepthScale != null)
		{
			DepthScale.ScaleY = FluidHeight;
		}
		if (DepthScale2 != null)
		{
			DepthScale2.ScaleY = FluidHeight;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sender", Justification = "Required parameters for callback")]
	private static object FluidHeightCoerce(DependencyObject sender, object value)
	{
		double num = (double)value;
		double num2 = num;
		if (num < 0.0)
		{
			num2 = 0.0;
		}
		else if (num > 1.0)
		{
			num2 = 1.0;
		}
		return num2;
	}
}
