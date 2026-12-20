using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public sealed class Plot : RenderablePlot
{
	public static readonly DependencyProperty HorizontalScaleProperty;

	public static readonly DependencyProperty VerticalScaleProperty;

	public static readonly DependencyProperty AdjustHorizontalScaleProperty;

	public static readonly DependencyProperty AdjustVerticalScaleProperty;

	protected override bool AdjustVerticalScaleCore => AdjustVerticalScale;

	protected override bool AdjustHorizontalScaleCore => AdjustHorizontalScale;

	public ICartesianAxis HorizontalScale
	{
		get
		{
			return (ICartesianAxis)((DependencyObject)this).GetValue(HorizontalScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HorizontalScaleProperty, (object)value);
		}
	}

	public ICartesianAxis VerticalScale
	{
		get
		{
			return (ICartesianAxis)((DependencyObject)this).GetValue(VerticalScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalScaleProperty, (object)value);
		}
	}

	public bool AdjustHorizontalScale
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AdjustHorizontalScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AdjustHorizontalScaleProperty, (object)value);
		}
	}

	public bool AdjustVerticalScale
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AdjustVerticalScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AdjustVerticalScaleProperty, (object)value);
		}
	}

	public Plot()
	{
	}

	public Plot(object label)
	{
		Label = label;
	}

	public override string ToString()
	{
		return "{0}: HorizontalScale={1}, VerticalScale={2}".FormatWithCurrentCulture(base.ToString(), HorizontalScale, VerticalScale);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Plot()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		HorizontalScaleProperty = DependencyProperty.Register("HorizontalScale", typeof(ICartesianAxis), typeof(Plot), new PropertyMetadata((object)null));
		VerticalScaleProperty = DependencyProperty.Register("VerticalScale", typeof(ICartesianAxis), typeof(Plot), new PropertyMetadata((object)null));
		AdjustHorizontalScaleProperty = DependencyProperty.Register("AdjustHorizontalScale", typeof(bool), typeof(Plot), new PropertyMetadata((object)true));
		AdjustVerticalScaleProperty = DependencyProperty.Register("AdjustVerticalScale", typeof(bool), typeof(Plot), new PropertyMetadata((object)true));
	}
}
