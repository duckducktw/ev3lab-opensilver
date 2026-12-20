using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandRibbon.Primitives;

public class Highlighter : Control
{
	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly DependencyProperty InnerCornerRadiusProperty;

	public static readonly DependencyProperty HotBackgroundBrushProperty;

	public static readonly DependencyProperty HotOuterBorderBrushProperty;

	public static readonly DependencyProperty HotInnerBorderBrushProperty;

	public static readonly DependencyProperty PushedBackgroundBrushProperty;

	public static readonly DependencyProperty PushedOuterBorderBrushProperty;

	public static readonly DependencyProperty PushedInnerBorderBrushProperty;

	public static readonly DependencyProperty CheckedBackgroundBrushProperty;

	public static readonly DependencyProperty CheckedOuterBorderBrushProperty;

	public static readonly DependencyProperty CheckedInnerBorderBrushProperty;

	public static readonly DependencyProperty EffectiveBackgroundBrushProperty;

	public static readonly DependencyProperty EffectiveOuterBorderBrushProperty;

	public static readonly DependencyProperty EffectiveInnerBorderBrushProperty;

	public static readonly DependencyProperty InteractionStateProperty;

	public InteractionState InteractionState
	{
		get
		{
			return (InteractionState)((DependencyObject)this).GetValue(InteractionStateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionStateProperty, (object)value);
		}
	}

	public Brush HotBackgroundBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(HotBackgroundBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HotBackgroundBrushProperty, (object)value);
		}
	}

	public Brush HotOuterBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(HotOuterBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HotOuterBorderBrushProperty, (object)value);
		}
	}

	public Brush HotInnerBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(HotInnerBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HotInnerBorderBrushProperty, (object)value);
		}
	}

	public Brush PushedBackgroundBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(PushedBackgroundBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PushedBackgroundBrushProperty, (object)value);
		}
	}

	public Brush PushedOuterBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(PushedOuterBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PushedOuterBorderBrushProperty, (object)value);
		}
	}

	public Brush PushedInnerBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(PushedInnerBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PushedInnerBorderBrushProperty, (object)value);
		}
	}

	public Brush CheckedBackgroundBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(CheckedBackgroundBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CheckedBackgroundBrushProperty, (object)value);
		}
	}

	public Brush CheckedOuterBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(CheckedOuterBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CheckedOuterBorderBrushProperty, (object)value);
		}
	}

	public Brush CheckedInnerBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(CheckedInnerBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CheckedInnerBorderBrushProperty, (object)value);
		}
	}

	public Brush EffectiveBackgroundBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(EffectiveBackgroundBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EffectiveBackgroundBrushProperty, (object)value);
		}
	}

	public Brush EffectiveOuterBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(EffectiveOuterBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EffectiveOuterBorderBrushProperty, (object)value);
		}
	}

	public Brush EffectiveInnerBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(EffectiveInnerBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EffectiveInnerBorderBrushProperty, (object)value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (CornerRadius)((DependencyObject)this).GetValue(CornerRadiusProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(CornerRadiusProperty, (object)value);
		}
	}

	public CornerRadius InnerCornerRadius
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (CornerRadius)((DependencyObject)this).GetValue(InnerCornerRadiusProperty);
		}
		private set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(InnerCornerRadiusProperty, (object)value);
		}
	}

	static Highlighter()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected Obj, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected Obj, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected Obj, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Expected Obj, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected Obj, but got Unknown
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(Highlighter), new PropertyMetadata((object)new CornerRadius(0.0), (PropertyChangedCallback)x8b5a291427ca9fbe));
		InnerCornerRadiusProperty = DependencyProperty.Register("InnerCornerRadius", typeof(CornerRadius), typeof(Highlighter), new PropertyMetadata((object)new CornerRadius(0.0)));
		HotBackgroundBrushProperty = DependencyProperty.Register("HotBackgroundBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		HotOuterBorderBrushProperty = DependencyProperty.Register("HotOuterBorderBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		HotInnerBorderBrushProperty = DependencyProperty.Register("HotInnerBorderBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		PushedBackgroundBrushProperty = DependencyProperty.Register("PushedBackgroundBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		PushedOuterBorderBrushProperty = DependencyProperty.Register("PushedOuterBorderBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		PushedInnerBorderBrushProperty = DependencyProperty.Register("PushedInnerBorderBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		CheckedBackgroundBrushProperty = DependencyProperty.Register("CheckedBackgroundBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		CheckedOuterBorderBrushProperty = DependencyProperty.Register("CheckedOuterBorderBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		CheckedInnerBorderBrushProperty = DependencyProperty.Register("CheckedInnerBorderBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		EffectiveBackgroundBrushProperty = DependencyProperty.Register("EffectiveBackgroundBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		EffectiveOuterBorderBrushProperty = DependencyProperty.Register("EffectiveOuterBorderBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		EffectiveInnerBorderBrushProperty = DependencyProperty.Register("EffectiveInnerBorderBrush", typeof(Brush), typeof(Highlighter), new PropertyMetadata((PropertyChangedCallback)null));
		InteractionStateProperty = DependencyProperty.Register("InteractionState", typeof(InteractionState), typeof(Highlighter), new PropertyMetadata((object)InteractionState.Normal, (PropertyChangedCallback)x79734693afa693ec));
	}

	public Highlighter()
	{
		base.DefaultStyleKey = typeof(Highlighter);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		xfbdb66bdf70fc6c0();
	}

	private void xfbdb66bdf70fc6c0()
	{
		if (InteractionState == InteractionState.Checked)
		{
			EffectiveBackgroundBrush = CheckedBackgroundBrush;
			EffectiveOuterBorderBrush = CheckedOuterBorderBrush;
			EffectiveInnerBorderBrush = CheckedInnerBorderBrush;
		}
		else if (InteractionState == InteractionState.Pushed)
		{
			EffectiveBackgroundBrush = PushedBackgroundBrush;
			EffectiveOuterBorderBrush = PushedOuterBorderBrush;
			EffectiveInnerBorderBrush = PushedInnerBorderBrush;
		}
		else if (InteractionState == InteractionState.Hot)
		{
			EffectiveBackgroundBrush = HotBackgroundBrush;
			EffectiveOuterBorderBrush = HotOuterBorderBrush;
			EffectiveInnerBorderBrush = HotInnerBorderBrush;
		}
		else
		{
			EffectiveBackgroundBrush = ((Control)this).Background;
			EffectiveOuterBorderBrush = ((Control)this).BorderBrush;
			EffectiveInnerBorderBrush = null;
		}
	}

	private static void x79734693afa693ec(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Highlighter highlighter = (Highlighter)(object)x4bbc2c453c470189;
		highlighter.xfbdb66bdf70fc6c0();
	}

	private static void x8b5a291427ca9fbe(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		Highlighter highlighter = (Highlighter)(object)x4bbc2c453c470189;
		CornerRadius cornerRadius = highlighter.CornerRadius;
		double num = Math.Max(cornerRadius.TopLeft - 1.0, 0.0);
		CornerRadius cornerRadius2 = highlighter.CornerRadius;
		double num2 = Math.Max(cornerRadius2.TopRight - 1.0, 0.0);
		CornerRadius cornerRadius3 = highlighter.CornerRadius;
		double num3 = Math.Max(cornerRadius3.BottomRight - 1.0, 0.0);
		CornerRadius cornerRadius4 = highlighter.CornerRadius;
		highlighter.InnerCornerRadius = new CornerRadius(num, num2, num3, Math.Max(cornerRadius4.BottomLeft - 1.0, 0.0));
	}
}
