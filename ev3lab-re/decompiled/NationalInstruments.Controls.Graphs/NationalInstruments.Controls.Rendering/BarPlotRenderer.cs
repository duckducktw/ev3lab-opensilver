using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public sealed class BarPlotRenderer : PlotRenderer
{
	private static readonly RenderTargetOptionsCreator _visualOptionsCreator;

	private static DataRequirements _dataRequirements;

	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty StrokeDashArrayProperty;

	public static readonly DependencyProperty StrokeDashCapProperty;

	public static readonly DependencyProperty StrokeEndLineCapProperty;

	public static readonly DependencyProperty StrokeStartLineCapProperty;

	public static readonly DependencyProperty StrokeLineJoinProperty;

	public static readonly DependencyProperty StrokeDashOffsetProperty;

	public static readonly DependencyProperty StrokeMiterLimitProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty BarWidthProperty;

	public static readonly DependencyProperty FillBaselineProperty;

	private RenderTargetOptions _privateBackingFieldForProperty_Options;

	private bool _privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_BarWidth_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL;

	public Brush Fill
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillProperty, (object)value);
		}
	}

	public Brush Stroke
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(StrokeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Matches existing Stroke property pattern.")]
	public DoubleCollection StrokeDashArray
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DoubleCollection)((DependencyObject)this).GetValue(StrokeDashArrayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeDashArrayProperty, (object)value);
		}
	}

	public PenLineCap StrokeDashCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeDashCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeDashCapProperty, (object)value);
		}
	}

	public PenLineCap StrokeEndLineCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeEndLineCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeEndLineCapProperty, (object)value);
		}
	}

	public PenLineCap StrokeStartLineCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeStartLineCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeStartLineCapProperty, (object)value);
		}
	}

	public PenLineJoin StrokeLineJoin
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineJoin)((DependencyObject)this).GetValue(StrokeLineJoinProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeLineJoinProperty, (object)value);
		}
	}

	public double StrokeDashOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeDashOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeDashOffsetProperty, (object)value);
		}
	}

	public double StrokeMiterLimit
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeMiterLimitProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeMiterLimitProperty, (object)value);
		}
	}

	public double StrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeThicknessProperty, (object)value);
		}
	}

	public double BarWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BarWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BarWidthProperty, (object)value);
		}
	}

	public FillBaseline FillBaseline
	{
		get
		{
			return (FillBaseline)((DependencyObject)this).GetValue(FillBaselineProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillBaselineProperty, (object)value);
		}
	}

	private RenderTargetOptions Options
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_Options, null))
			{
				Options = _visualOptionsCreator.CreateOptions((DependencyObject)(object)this);
			}
			return _privateBackingFieldForProperty_Options;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_Options, value))
			{
				_privateBackingFieldForProperty_Options = value;
			}
		}
	}

	public override SupportedRenderModes SupportedRenderModes => SupportedRenderModes.VectorAndRaster;

	public override DataRequirements GetDataRequirements()
	{
		return _dataRequirements;
	}

	protected override void RenderLegendCore(LegendRenderArgs renderArgs)
	{
		RenderInternal(renderArgs.RenderTarget, FillBaseline.GetExampleData(PlotRenderer.DefaultLegendData));
	}

	protected override void RenderGraphCore(PlotRenderArgs renderArgs)
	{
		RenderInternal(renderArgs.RenderTarget, renderArgs.RelativeData);
	}

	private void RenderInternal(IRenderTarget target, RelativeDataCollection data)
	{
		bool flag = (Stroke == null || StrokeThickness == 0.0) && Fill == null;
		if (BarWidth == 0.0 || flag)
		{
			return;
		}
		Buffer<double> buffer = data[0];
		Buffer<double> buffer2 = data[1];
		Buffer<double> buffer3 = data[2];
		double num = GetRelativeBarWidth(buffer) * BarWidth / 2.0;
		int size = data.Size;
		List<double> list = new List<double>(size * 5);
		List<double> list2 = new List<double>(size * 5);
		for (int i = 0; i < size; i++)
		{
			double num2 = buffer[i];
			double num3 = buffer2[i];
			double num4 = buffer3[i];
			if (!double.IsNaN(num2) && !double.IsNaN(num3) && !double.IsNaN(num4))
			{
				double item = num2 - num;
				double item2 = num2 + num;
				list.Add(item);
				list2.Add(num4);
				list.Add(item);
				list2.Add(num3);
				list.Add(item2);
				list2.Add(num3);
				list.Add(item2);
				list2.Add(num4);
				list.Add(double.NaN);
				list2.Add(double.NaN);
			}
		}
		Buffer<double> xRelativeValues = list.ToBuffer(buffer);
		Buffer<double> yRelativeValues = list2.ToBuffer(buffer2);
		target.DrawArea(Options, xRelativeValues, yRelativeValues);
	}

	private static void InitializeType()
	{
		_visualOptionsCreator.AddSetting(RenderTargetOptionsSetting.FillRule, (object)(FillRule)1).AddProperty(RenderTargetOptionsProperty.Fill, FillProperty).AddProperty(RenderTargetOptionsProperty.Stroke, StrokeProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashArray, StrokeDashArrayProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashCap, StrokeDashCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashOffset, StrokeDashOffsetProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeEndLineCap, StrokeEndLineCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeLineJoin, StrokeLineJoinProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeMiterLimit, StrokeMiterLimitProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeStartLineCap, StrokeStartLineCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, StrokeThicknessProperty);
		_dataRequirements = new DataRequirements(DataCulling.PreserveJointedAreas, DataDecimation.CoLocated, new DataDimension(DataDimensionSource.IndexData, DataDimensionScale.IndependentScale), new DataDimension(DataDimensionSource.SampleData, DataDimensionScale.DependentScale), new DataDimension(DataDimensionSource.FromProperty(FillBaselineProperty, GetBaselineDimensionSource), DataDimensionScale.DependentScale));
	}

	private static double GetRelativeBarWidth(Buffer<double> values)
	{
		using (IEnumerator<RelativeIntervalTrait> enumerator = values.Traits.GetTraits<RelativeIntervalTrait>(TraitScope.BufferScope).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				RelativeIntervalTrait current = enumerator.Current;
				return Math.Abs(current.RelativeInterval);
			}
		}
		double num = double.PositiveInfinity;
		for (int i = 1; i < values.Size; i++)
		{
			num = Math.Min(num, Math.Abs(values[i] - values[i - 1]));
			if (num == 0.0)
			{
				break;
			}
		}
		return num;
	}

	private static DataDimensionSource GetBaselineDimensionSource(object value, DataDimensionArgs args)
	{
		FillBaseline fillBaseline = value.AssertType<FillBaseline>(new string[0]);
		return fillBaseline.GetDataSource();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static BarPlotRenderer()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_003e: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_007c: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected Obj, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected Obj, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected Obj, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected Obj, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected Obj, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected Obj, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected Obj, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected Obj, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected Obj, but got Unknown
		_visualOptionsCreator = new RenderTargetOptionsCreator();
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(BarPlotRenderer), new PropertyMetadata((object)new SolidColorBrush(Colors.Green), (PropertyChangedCallback)FillChangedShim));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(BarPlotRenderer), new PropertyMetadata((object)new SolidColorBrush(Colors.Black), (PropertyChangedCallback)StrokeChangedShim));
		StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(BarPlotRenderer), new PropertyMetadata((object)null, (PropertyChangedCallback)StrokeDashArrayChangedShim));
		StrokeDashCapProperty = DependencyProperty.Register("StrokeDashCap", typeof(PenLineCap), typeof(BarPlotRenderer), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeDashCapChangedShim));
		StrokeEndLineCapProperty = DependencyProperty.Register("StrokeEndLineCap", typeof(PenLineCap), typeof(BarPlotRenderer), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeEndLineCapChangedShim));
		StrokeStartLineCapProperty = DependencyProperty.Register("StrokeStartLineCap", typeof(PenLineCap), typeof(BarPlotRenderer), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeStartLineCapChangedShim));
		StrokeLineJoinProperty = DependencyProperty.Register("StrokeLineJoin", typeof(PenLineJoin), typeof(BarPlotRenderer), new PropertyMetadata((object)(PenLineJoin)0, (PropertyChangedCallback)StrokeLineJoinChangedShim));
		StrokeDashOffsetProperty = DependencyProperty.Register("StrokeDashOffset", typeof(double), typeof(BarPlotRenderer), new PropertyMetadata((object)0.0, (PropertyChangedCallback)StrokeDashOffsetChangedShim));
		StrokeMiterLimitProperty = DependencyProperty.Register("StrokeMiterLimit", typeof(double), typeof(BarPlotRenderer), new PropertyMetadata((object)10.0, (PropertyChangedCallback)StrokeMiterLimitChangedShim));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(BarPlotRenderer), new PropertyMetadata((object)1.0, (PropertyChangedCallback)StrokeThicknessChangedShim));
		BarWidthProperty = DependencyProperty.Register("BarWidth", typeof(double), typeof(BarPlotRenderer), new PropertyMetadata((object)0.75, (PropertyChangedCallback)BarWidthChangedShim));
		FillBaselineProperty = DependencyProperty.Register("FillBaseline", typeof(FillBaseline), typeof(BarPlotRenderer), new PropertyMetadata((object)FillBaseline.NegativeInfinity, (PropertyChangedCallback)FillBaselineChangedShim));
		InitializeType();
	}

	private static void FillChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(FillProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(barPlotRenderer.FillSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(barPlotRenderer.FillSubpropertyChanged_SL, subscribe: true);
			PlotRenderer.OnNullableBoundVisualPropertyChanged((DependencyObject)(object)barPlotRenderer, e);
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private void FillSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(barPlotRenderer.StrokeSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(barPlotRenderer.StrokeSubpropertyChanged_SL, subscribe: true);
			PlotRenderer.OnNullableBoundVisualPropertyChanged((DependencyObject)(object)barPlotRenderer, e);
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private void StrokeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeDashArrayChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeDashArrayProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(barPlotRenderer.StrokeDashArraySubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(barPlotRenderer.StrokeDashArraySubpropertyChanged_SL, subscribe: true);
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private void StrokeDashArraySubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeDashCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeDashCapProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeDashCapProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeDashCap'.", newValue);
			}
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeEndLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeEndLineCapProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeEndLineCapProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeEndLineCap'.", newValue);
			}
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeStartLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeStartLineCapProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeStartLineCapProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeStartLineCap'.", newValue);
			}
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeLineJoinChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeLineJoinProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineJoin>(newValue))
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeLineJoinProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeLineJoin'.", newValue);
			}
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeDashOffsetChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeDashOffsetProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeMiterLimitChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeMiterLimitProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeThicknessChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(StrokeThicknessProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void BarWidthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_BarWidth_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_BarWidth_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(BarWidthProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_BarWidth_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			object newValue = e.NewValue;
			object obj = DependencyPropertyCallbacks.CoerceNonNegative<double>(d, newValue);
			if (!object.Equals(obj, newValue))
			{
				((DependencyObject)barPlotRenderer).SetValue(BarWidthProperty, obj);
				return;
			}
			PlotRenderer.OnVisualPropertyChanged((DependencyObject)(object)barPlotRenderer, e);
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void FillBaselineChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		BarPlotRenderer barPlotRenderer = (BarPlotRenderer)(object)d;
		if (!barPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL)
		{
			if (barPlotRenderer.IsFrozen)
			{
				barPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(FillBaselineProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL = false;
				barPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", barPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<FillBaseline>(newValue))
			{
				barPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)barPlotRenderer).SetValue(FillBaselineProperty, e.OldValue);
				barPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'FillBaseline'.", newValue);
			}
			PlotRenderer.OnVisualPropertyChanged((DependencyObject)(object)barPlotRenderer, e);
			barPlotRenderer.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		Fill.SafeFreeze<Brush>();
		Stroke.SafeFreeze<Brush>();
		StrokeDashArray.SafeFreeze<DoubleCollection>();
	}
}
