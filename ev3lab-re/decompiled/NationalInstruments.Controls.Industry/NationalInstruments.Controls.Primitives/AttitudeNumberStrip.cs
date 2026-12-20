using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class AttitudeNumberStrip : Control
{
	private const int ActualValuesToRelativeHeightRatio = -80;

	private const double RelativeHeightCenterOffset = 0.5;

	public static readonly DependencyProperty SourceValueProperty;

	public static readonly DependencyProperty LowerBackgroundProperty;

	public static readonly DependencyProperty LowerForegroundProperty;

	private static readonly DependencyProperty CenterOffsetPropertyKey;

	internal static readonly DependencyProperty CenterOffsetProperty;

	public double CenterOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CenterOffsetProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(CenterOffsetPropertyKey, (object)value);
		}
	}

	public double SourceValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(SourceValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceValueProperty, (object)value);
		}
	}

	public Brush LowerBackground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(LowerBackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LowerBackgroundProperty, (object)value);
		}
	}

	public Brush LowerForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(LowerForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LowerForegroundProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static AttitudeNumberStrip()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		LowerBackgroundProperty = DependencyProperty.Register("LowerBackground", typeof(Brush), typeof(AttitudeNumberStrip), new PropertyMetadata((object)null));
		LowerForegroundProperty = DependencyProperty.Register("LowerForeground", typeof(Brush), typeof(AttitudeNumberStrip), new PropertyMetadata((object)null));
		CenterOffsetPropertyKey = DependencyProperty.Register("CenterOffset", typeof(double), typeof(AttitudeNumberStrip), new PropertyMetadata((object)0.0));
		CenterOffsetProperty = CenterOffsetPropertyKey;
		SourceValueProperty = DependencyProperty.Register("SourceValue", typeof(double), typeof(AttitudeNumberStrip), new PropertyMetadata((object)0.0, (PropertyChangedCallback)SourceValueChangedShim));
	}

	public AttitudeNumberStrip()
	{
		base.DefaultStyleKey = typeof(AttitudeNumberStrip);
		InitializeInstance();
	}

	private static void SourceValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AttitudeNumberStrip attitudeNumberStrip = (AttitudeNumberStrip)(object)d;
		attitudeNumberStrip.OnSourceValueChanged();
	}

	private void InitializeInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).SizeChanged += OnSizeChanged;
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AdjustClip(e.NewSize);
	}

	private void AdjustClip(Size clipSize)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		EllipseGeometry val = ((UIElement)this).Clip.AssertTypeOrNull<EllipseGeometry>(new string[0]);
		if (val == null)
		{
			val = (EllipseGeometry)(object)(((UIElement)this).Clip = (Geometry)new EllipseGeometry());
		}
		double num = clipSize.Width / 2.0;
		double num2 = clipSize.Height / 2.0;
		val.RadiusX = num;
		val.RadiusY = num2;
		val.Center = new Point(num, num2);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		CalculateOffset();
	}

	private void OnSourceValueChanged()
	{
		CalculateOffset();
	}

	private void CalculateOffset()
	{
		double sourceValue = SourceValue;
		if (sourceValue.IsSpecialValue())
		{
			CenterOffset = double.NaN;
		}
		else
		{
			CenterOffset = sourceValue / -80.0 + 0.5;
		}
	}
}
