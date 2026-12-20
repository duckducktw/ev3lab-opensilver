using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public class IntensityPlotRenderer : PlotRenderer
{
	private static DataRequirements _dataRequirements;

	public static readonly DependencyProperty ColorScaleProperty;

	public static readonly DependencyProperty DefaultHorizontalIntervalProperty;

	public static readonly DependencyProperty DefaultVerticalIntervalProperty;

	private bool _privateBackingFieldForProperty_ColorScale_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_DefaultHorizontalInterval_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_DefaultVerticalInterval_RevertingDependencyPropertyChange_SL;

	public ColorDataScale ColorScale
	{
		get
		{
			return (ColorDataScale)((DependencyObject)this).GetValue(ColorScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColorScaleProperty, (object)value);
		}
	}

	public object DefaultHorizontalInterval
	{
		get
		{
			return ((DependencyObject)this).GetValue(DefaultHorizontalIntervalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefaultHorizontalIntervalProperty, value);
		}
	}

	public object DefaultVerticalInterval
	{
		get
		{
			return ((DependencyObject)this).GetValue(DefaultVerticalIntervalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefaultVerticalIntervalProperty, value);
		}
	}

	public override SupportedRenderModes SupportedRenderModes => SupportedRenderModes.Raster;

	public override DataRequirements GetDataRequirements()
	{
		return _dataRequirements;
	}

	protected override void RenderLegendCore(LegendRenderArgs renderArgs)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		RenderTargetOptions legendOptions = GetLegendOptions(ColorScale.CalculateColorFromRelativeValue(0.0));
		RenderTargetOptions legendOptions2 = GetLegendOptions(ColorScale.CalculateColorFromRelativeValue(0.5));
		RenderTargetOptions legendOptions3 = GetLegendOptions(ColorScale.CalculateColorFromRelativeValue(1.0));
		renderArgs.RenderTarget.DrawShape(legendOptions, new Point(0.0, 0.0), PointShape.Rectangle, renderArgs.GlyphSize);
		renderArgs.RenderTarget.DrawShape(legendOptions2, new Point(1.0, 1.0), PointShape.Rectangle, renderArgs.GlyphSize);
		renderArgs.RenderTarget.DrawShape(legendOptions3, new Point(1.0, 0.0), PointShape.Rectangle, renderArgs.GlyphSize);
		renderArgs.RenderTarget.DrawShape(legendOptions3, new Point(0.0, 1.0), PointShape.Rectangle, renderArgs.GlyphSize);
	}

	protected override void RenderGraphCore(PlotRenderArgs renderArgs)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		renderArgs.RelativeData.GuardParam("renderArgs").IsInRange(renderArgs.RelativeData.Count > 2, "At least 3 dimensions are needed.", new object[0]);
		IRasterRenderTarget value = renderArgs.RenderTarget.GuardParam("renderArgs").Is<IRasterRenderTarget>().Value;
		int size = renderArgs.RelativeData.Size;
		int pixelWidth = value.PixelWidth;
		int pixelHeight = value.PixelHeight;
		if (pixelHeight > 1 && pixelWidth > 1 && size != 0)
		{
			ColorDataScale colorScale = ColorScale;
			Buffer<double> buffer = renderArgs.RelativeData[0];
			Buffer<double> buffer2 = renderArgs.RelativeData[1];
			Buffer<double> buffer3 = renderArgs.RelativeData[2];
			double halfInterval = GetHalfInterval(buffer, "Horizontal");
			double halfInterval2 = GetHalfInterval(buffer2, "Vertical");
			for (int i = 0; i < size; i++)
			{
				double num = buffer[i];
				double num2 = buffer2[i];
				double relativeValue = buffer3[i];
				int num3 = (int)Math.Floor((num - halfInterval) * (double)pixelWidth);
				int num4 = (int)Math.Ceiling((num + halfInterval) * (double)pixelWidth);
				int num5 = (int)Math.Floor((num2 - halfInterval2) * (double)pixelHeight);
				int num6 = (int)Math.Ceiling((num2 + halfInterval2) * (double)pixelHeight);
				Color color = colorScale.CalculateColorFromRelativeValue(relativeValue);
				value.DrawRectangle(color, num3, pixelHeight - num6, num4 - num3, num6 - num5);
			}
		}
	}

	private static void InitializeType()
	{
		_dataRequirements = new DataRequirements(DataCulling.PreservePoints, DataDecimation.CoLocated, new DataDimension(DataDimensionSource.FromProperty(DefaultHorizontalIntervalProperty, GetIndexDimensionSource), DataDimensionScale.IndependentScale), new DataDimension(DataDimensionSource.FromProperty(DefaultHorizontalIntervalProperty, GetIndexDimensionSource), DataDimensionScale.DependentScale), new DataDimension(DataDimensionSource.SampleData, DataDimensionScale.FromProperty(ColorScaleProperty, GetColorDimensionScale)));
	}

	private static DataDimensionSource GetIndexDimensionSource(object value, DataDimensionArgs args)
	{
		NamedValueTrait namedValueTrait = new NamedValueTrait("Interval", value);
		return DataDimensionSource.WithTraits(DataDimensionSource.IndexData, namedValueTrait);
	}

	private static DataDimensionScale GetColorDimensionScale(object value, DataDimensionArgs args)
	{
		ColorDataScale scale = value.AssertType<ColorDataScale>(new string[0]);
		return DataDimensionScale.FromScale(scale);
	}

	private static RenderTargetOptions GetLegendOptions(Color color)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		return new RenderTargetOptions(null, RenderTargetOption.CreateValue(RenderTargetOptionsProperty.Fill, (object)new SolidColorBrush(color)), RenderTargetOption.CreateValue(RenderTargetOptionsProperty.StrokeThickness, 0.0));
	}

	private static double GetHalfInterval(Buffer<double> values, string name)
	{
		RelativeIntervalTrait relativeIntervalTrait = values.Traits.GetTraits<RelativeIntervalTrait>().FirstOrDefault();
		relativeIntervalTrait.GuardValue(name).Satisfies(relativeIntervalTrait != null, name + " values did not contain required relative interval trait.", new object[0]);
		return Math.Abs(relativeIntervalTrait.RelativeInterval / 2.0);
	}

	private void OnColorScaleChanged(ColorDataScale oldScale, ColorDataScale newScale)
	{
		RenderInvalidatedEventArgs e = (object.ReferenceEquals(oldScale, newScale) ? RenderInvalidatedEventArgs.VisualChange : RenderInvalidatedEventArgs.VisualAndPositionalChange);
		OnInvalidated(e);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static IntensityPlotRenderer()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		ColorScaleProperty = DependencyProperty.Register("ColorScale", typeof(ColorDataScale), typeof(IntensityPlotRenderer), new PropertyMetadata((object)new ColorDataScale().SafeFreeze(), (PropertyChangedCallback)ColorScaleChangedShim));
		DefaultHorizontalIntervalProperty = DependencyProperty.Register("DefaultHorizontalInterval", typeof(object), typeof(IntensityPlotRenderer), new PropertyMetadata((object)1.0, (PropertyChangedCallback)DefaultHorizontalIntervalChangedShim));
		DefaultVerticalIntervalProperty = DependencyProperty.Register("DefaultVerticalInterval", typeof(object), typeof(IntensityPlotRenderer), new PropertyMetadata((object)1.0, (PropertyChangedCallback)DefaultVerticalIntervalChangedShim));
		InitializeType();
	}

	private static void ColorScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		IntensityPlotRenderer intensityPlotRenderer = (IntensityPlotRenderer)(object)d;
		if (!intensityPlotRenderer._privateBackingFieldForProperty_ColorScale_RevertingDependencyPropertyChange_SL)
		{
			if (intensityPlotRenderer.IsFrozen)
			{
				intensityPlotRenderer._privateBackingFieldForProperty_ColorScale_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)intensityPlotRenderer).SetValue(ColorScaleProperty, e.OldValue);
				intensityPlotRenderer._privateBackingFieldForProperty_ColorScale_RevertingDependencyPropertyChange_SL = false;
				intensityPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", intensityPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<ColorDataScale>(newValue))
			{
				intensityPlotRenderer._privateBackingFieldForProperty_ColorScale_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)intensityPlotRenderer).SetValue(ColorScaleProperty, e.OldValue);
				intensityPlotRenderer._privateBackingFieldForProperty_ColorScale_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'ColorScale'.", newValue);
			}
			e.OldValue.SafeSubpropertyChanged(intensityPlotRenderer.ColorScaleSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(intensityPlotRenderer.ColorScaleSubpropertyChanged_SL, subscribe: true);
			intensityPlotRenderer.OnColorScaleChanged((ColorDataScale)e.OldValue, (ColorDataScale)e.NewValue);
			intensityPlotRenderer.OnSubpropertyChanged();
		}
	}

	private void ColorScaleSubpropertyChanged_SL(object sender, EventArgs e)
	{
		ColorDataScale colorScale = ColorScale;
		OnColorScaleChanged(colorScale, colorScale);
		OnSubpropertyChanged();
	}

	private static void DefaultHorizontalIntervalChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		IntensityPlotRenderer intensityPlotRenderer = (IntensityPlotRenderer)(object)d;
		if (!intensityPlotRenderer._privateBackingFieldForProperty_DefaultHorizontalInterval_RevertingDependencyPropertyChange_SL)
		{
			if (intensityPlotRenderer.IsFrozen)
			{
				intensityPlotRenderer._privateBackingFieldForProperty_DefaultHorizontalInterval_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)intensityPlotRenderer).SetValue(DefaultHorizontalIntervalProperty, e.OldValue);
				intensityPlotRenderer._privateBackingFieldForProperty_DefaultHorizontalInterval_RevertingDependencyPropertyChange_SL = false;
				intensityPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", intensityPlotRenderer);
			}
			PlotRenderer.OnPositionalPropertyChanged((DependencyObject)(object)intensityPlotRenderer, e);
			intensityPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void DefaultVerticalIntervalChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		IntensityPlotRenderer intensityPlotRenderer = (IntensityPlotRenderer)(object)d;
		if (!intensityPlotRenderer._privateBackingFieldForProperty_DefaultVerticalInterval_RevertingDependencyPropertyChange_SL)
		{
			if (intensityPlotRenderer.IsFrozen)
			{
				intensityPlotRenderer._privateBackingFieldForProperty_DefaultVerticalInterval_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)intensityPlotRenderer).SetValue(DefaultVerticalIntervalProperty, e.OldValue);
				intensityPlotRenderer._privateBackingFieldForProperty_DefaultVerticalInterval_RevertingDependencyPropertyChange_SL = false;
				intensityPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", intensityPlotRenderer);
			}
			PlotRenderer.OnPositionalPropertyChanged((DependencyObject)(object)intensityPlotRenderer, e);
			intensityPlotRenderer.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		ColorScale.SafeFreeze();
	}
}
