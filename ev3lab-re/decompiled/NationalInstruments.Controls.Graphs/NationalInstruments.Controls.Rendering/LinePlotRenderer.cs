using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public sealed class LinePlotRenderer : PlotRenderer
{
	private static readonly RenderTargetOptionsCreator _visualOptionsCreator;

	private static DataRequirements _dataRequirements;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty StrokeDashArrayProperty;

	public static readonly DependencyProperty StrokeDashOffsetProperty;

	public static readonly DependencyProperty StrokeDashCapProperty;

	public static readonly DependencyProperty StrokeEndLineCapProperty;

	public static readonly DependencyProperty StrokeStartLineCapProperty;

	public static readonly DependencyProperty StrokeLineJoinProperty;

	public static readonly DependencyProperty StrokeMiterLimitProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty LineStepProperty;

	private RenderTargetOptions _privateBackingFieldForProperty_Options;

	private bool _privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LineStep_RevertingDependencyPropertyChange_SL;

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

	public LineStep LineStep
	{
		get
		{
			return (LineStep)((DependencyObject)this).GetValue(LineStepProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LineStepProperty, (object)value);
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
		RenderInternal(renderArgs.RenderTarget, PlotRenderer.DefaultLegendData);
	}

	protected override void RenderGraphCore(PlotRenderArgs renderArgs)
	{
		RenderInternal(renderArgs.RenderTarget, renderArgs.RelativeData);
	}

	private void RenderInternal(IRenderTarget target, RelativeDataCollection data)
	{
		if (Stroke.Opacity != 0.0 && Stroke != null && StrokeThickness != 0.0)
		{
			LineStep.Render(target, data, Options);
		}
	}

	private static void InitializeType()
	{
		_visualOptionsCreator.AddProperty(RenderTargetOptionsProperty.Stroke, StrokeProperty).AddProperty(RenderTargetOptionsProperty.StrokeDashArray, StrokeDashArrayProperty).AddProperty(RenderTargetOptionsProperty.StrokeDashCap, StrokeDashCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashOffset, StrokeDashOffsetProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeEndLineCap, StrokeEndLineCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeLineJoin, StrokeLineJoinProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeMiterLimit, StrokeMiterLimitProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeStartLineCap, StrokeStartLineCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, StrokeThicknessProperty);
		_dataRequirements = new DataRequirements(DataCulling.PreserveLines, DataDecimation.CoLinear, new DataDimension(DataDimensionSource.IndexData, DataDimensionScale.IndependentScale), new DataDimension(DataDimensionSource.SampleData, DataDimensionScale.DependentScale));
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LinePlotRenderer()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected Obj, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected Obj, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected Obj, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected Obj, but got Unknown
		_visualOptionsCreator = new RenderTargetOptionsCreator();
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(LinePlotRenderer), new PropertyMetadata((object)null, (PropertyChangedCallback)StrokeChangedShim));
		StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(LinePlotRenderer), new PropertyMetadata((object)null, (PropertyChangedCallback)StrokeDashArrayChangedShim));
		StrokeDashOffsetProperty = DependencyProperty.Register("StrokeDashOffset", typeof(double), typeof(LinePlotRenderer), new PropertyMetadata((object)0.0, (PropertyChangedCallback)StrokeDashOffsetChangedShim));
		StrokeDashCapProperty = DependencyProperty.Register("StrokeDashCap", typeof(PenLineCap), typeof(LinePlotRenderer), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeDashCapChangedShim));
		StrokeEndLineCapProperty = DependencyProperty.Register("StrokeEndLineCap", typeof(PenLineCap), typeof(LinePlotRenderer), new PropertyMetadata((object)(PenLineCap)1, (PropertyChangedCallback)StrokeEndLineCapChangedShim));
		StrokeStartLineCapProperty = DependencyProperty.Register("StrokeStartLineCap", typeof(PenLineCap), typeof(LinePlotRenderer), new PropertyMetadata((object)(PenLineCap)1, (PropertyChangedCallback)StrokeStartLineCapChangedShim));
		StrokeLineJoinProperty = DependencyProperty.Register("StrokeLineJoin", typeof(PenLineJoin), typeof(LinePlotRenderer), new PropertyMetadata((object)(PenLineJoin)2, (PropertyChangedCallback)StrokeLineJoinChangedShim));
		StrokeMiterLimitProperty = DependencyProperty.Register("StrokeMiterLimit", typeof(double), typeof(LinePlotRenderer), new PropertyMetadata((object)0.0, (PropertyChangedCallback)StrokeMiterLimitChangedShim));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(LinePlotRenderer), new PropertyMetadata((object)1.0, (PropertyChangedCallback)StrokeThicknessChangedShim));
		LineStepProperty = DependencyProperty.Register("LineStep", typeof(LineStep), typeof(LinePlotRenderer), new PropertyMetadata((object)LineStep.None, (PropertyChangedCallback)LineStepChangedShim));
		InitializeType();
	}

	private static void StrokeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(linePlotRenderer.StrokeSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(linePlotRenderer.StrokeSubpropertyChanged_SL, subscribe: true);
			PlotRenderer.OnNullableBoundVisualPropertyChanged((DependencyObject)(object)linePlotRenderer, e);
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private void StrokeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeDashArrayChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeDashArrayProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(linePlotRenderer.StrokeDashArraySubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(linePlotRenderer.StrokeDashArraySubpropertyChanged_SL, subscribe: true);
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private void StrokeDashArraySubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeDashOffsetChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeDashOffsetProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeDashCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeDashCapProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeDashCapProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeDashCap'.", newValue);
			}
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeEndLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeEndLineCapProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeEndLineCapProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeEndLineCap'.", newValue);
			}
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeStartLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeStartLineCapProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeStartLineCapProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeStartLineCap'.", newValue);
			}
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeLineJoinChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeLineJoinProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineJoin>(newValue))
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeLineJoinProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeLineJoin'.", newValue);
			}
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeMiterLimitChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeMiterLimitProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeThicknessChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(StrokeThicknessProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			PlotRenderer.OnVisualPropertyChanged((DependencyObject)(object)linePlotRenderer, e);
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void LineStepChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		LinePlotRenderer linePlotRenderer = (LinePlotRenderer)(object)d;
		if (!linePlotRenderer._privateBackingFieldForProperty_LineStep_RevertingDependencyPropertyChange_SL)
		{
			if (linePlotRenderer.IsFrozen)
			{
				linePlotRenderer._privateBackingFieldForProperty_LineStep_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(LineStepProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_LineStep_RevertingDependencyPropertyChange_SL = false;
				linePlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", linePlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<LineStep>(newValue))
			{
				linePlotRenderer._privateBackingFieldForProperty_LineStep_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linePlotRenderer).SetValue(LineStepProperty, e.OldValue);
				linePlotRenderer._privateBackingFieldForProperty_LineStep_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'LineStep'.", newValue);
			}
			PlotRenderer.OnVisualPropertyChanged((DependencyObject)(object)linePlotRenderer, e);
			linePlotRenderer.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		Stroke.SafeFreeze<Brush>();
		StrokeDashArray.SafeFreeze<DoubleCollection>();
	}
}
