using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public sealed class PointPlotRenderer : PlotRenderer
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

	public static readonly DependencyProperty SizeProperty;

	public static readonly DependencyProperty ShapeProperty;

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

	private bool _privateBackingFieldForProperty_Size_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Shape_RevertingDependencyPropertyChange_SL;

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

	public Size Size
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(SizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(SizeProperty, (object)value);
		}
	}

	public PointShape Shape
	{
		get
		{
			return (PointShape)((DependencyObject)this).GetValue(ShapeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShapeProperty, (object)value);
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Size size = Size;
		bool flag = (Stroke == null || StrokeThickness == 0.0) && Fill == null;
		if (Stroke.Opacity != 0.0 && !flag && !size.IsEmpty && size.Width != 0.0 && size.Height != 0.0)
		{
			target.DrawShapes(Options, data[0], data[1], Shape, size);
		}
	}

	private static void InitializeType()
	{
		_visualOptionsCreator.AddProperty(RenderTargetOptionsProperty.Fill, FillProperty).AddProperty(RenderTargetOptionsProperty.Stroke, StrokeProperty).AddProperty(RenderTargetOptionsProperty.StrokeDashArray, StrokeDashArrayProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashCap, StrokeDashCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashOffset, StrokeDashOffsetProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeEndLineCap, StrokeEndLineCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeLineJoin, StrokeLineJoinProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeMiterLimit, StrokeMiterLimitProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeStartLineCap, StrokeStartLineCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, StrokeThicknessProperty)
			.AddValue(RenderTargetOptionsProperty.Stretch, (object)(Stretch)1)
			.AddSetting(RenderTargetOptionsSetting.FillRule, (object)(FillRule)1);
		_dataRequirements = new DataRequirements(DataCulling.PreservePoints, DataDecimation.CoLocated, new DataDimension(DataDimensionSource.IndexData, DataDimensionScale.IndependentScale), new DataDimension(DataDimensionSource.SampleData, DataDimensionScale.DependentScale));
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PointPlotRenderer()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected Obj, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected Obj, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected Obj, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected Obj, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected Obj, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected Obj, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected Obj, but got Unknown
		_visualOptionsCreator = new RenderTargetOptionsCreator();
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(PointPlotRenderer), new PropertyMetadata((object)null, (PropertyChangedCallback)FillChangedShim));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(PointPlotRenderer), new PropertyMetadata((object)null, (PropertyChangedCallback)StrokeChangedShim));
		StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(PointPlotRenderer), new PropertyMetadata((object)null, (PropertyChangedCallback)StrokeDashArrayChangedShim));
		StrokeDashCapProperty = DependencyProperty.Register("StrokeDashCap", typeof(PenLineCap), typeof(PointPlotRenderer), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeDashCapChangedShim));
		StrokeEndLineCapProperty = DependencyProperty.Register("StrokeEndLineCap", typeof(PenLineCap), typeof(PointPlotRenderer), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeEndLineCapChangedShim));
		StrokeStartLineCapProperty = DependencyProperty.Register("StrokeStartLineCap", typeof(PenLineCap), typeof(PointPlotRenderer), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeStartLineCapChangedShim));
		StrokeLineJoinProperty = DependencyProperty.Register("StrokeLineJoin", typeof(PenLineJoin), typeof(PointPlotRenderer), new PropertyMetadata((object)(PenLineJoin)0, (PropertyChangedCallback)StrokeLineJoinChangedShim));
		StrokeDashOffsetProperty = DependencyProperty.Register("StrokeDashOffset", typeof(double), typeof(PointPlotRenderer), new PropertyMetadata((object)0.0, (PropertyChangedCallback)StrokeDashOffsetChangedShim));
		StrokeMiterLimitProperty = DependencyProperty.Register("StrokeMiterLimit", typeof(double), typeof(PointPlotRenderer), new PropertyMetadata((object)10.0, (PropertyChangedCallback)StrokeMiterLimitChangedShim));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(PointPlotRenderer), new PropertyMetadata((object)1.0, (PropertyChangedCallback)StrokeThicknessChangedShim));
		SizeProperty = DependencyProperty.Register("Size", typeof(Size), typeof(PointPlotRenderer), new PropertyMetadata((object)new Size(5.0, 5.0), (PropertyChangedCallback)SizeChangedShim));
		ShapeProperty = DependencyProperty.Register("Shape", typeof(PointShape), typeof(PointPlotRenderer), new PropertyMetadata((object)PointShape.Rectangle, (PropertyChangedCallback)ShapeChangedShim));
		InitializeType();
	}

	private static void FillChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(FillProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(pointPlotRenderer.FillSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(pointPlotRenderer.FillSubpropertyChanged_SL, subscribe: true);
			PlotRenderer.OnNullableBoundVisualPropertyChanged((DependencyObject)(object)pointPlotRenderer, e);
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private void FillSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(pointPlotRenderer.StrokeSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(pointPlotRenderer.StrokeSubpropertyChanged_SL, subscribe: true);
			PlotRenderer.OnNullableBoundVisualPropertyChanged((DependencyObject)(object)pointPlotRenderer, e);
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private void StrokeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeDashArrayChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeDashArrayProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(pointPlotRenderer.StrokeDashArraySubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(pointPlotRenderer.StrokeDashArraySubpropertyChanged_SL, subscribe: true);
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private void StrokeDashArraySubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeDashCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeDashCapProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeDashCapProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeDashCap'.", newValue);
			}
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeEndLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeEndLineCapProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeEndLineCapProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeEndLineCap'.", newValue);
			}
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeStartLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeStartLineCapProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeStartLineCapProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeStartLineCap'.", newValue);
			}
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeLineJoinChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeLineJoinProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineJoin>(newValue))
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeLineJoinProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeLineJoin'.", newValue);
			}
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeDashOffsetChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeDashOffsetProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeMiterLimitChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeMiterLimitProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeMiterLimit_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void StrokeThicknessChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(StrokeThicknessProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void SizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_Size_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_Size_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(SizeProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_Size_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			PlotRenderer.OnVisualPropertyChanged((DependencyObject)(object)pointPlotRenderer, e);
			pointPlotRenderer.OnSubpropertyChanged();
		}
	}

	private static void ShapeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		PointPlotRenderer pointPlotRenderer = (PointPlotRenderer)(object)d;
		if (!pointPlotRenderer._privateBackingFieldForProperty_Shape_RevertingDependencyPropertyChange_SL)
		{
			if (pointPlotRenderer.IsFrozen)
			{
				pointPlotRenderer._privateBackingFieldForProperty_Shape_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(ShapeProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_Shape_RevertingDependencyPropertyChange_SL = false;
				pointPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", pointPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<PointShape>(newValue))
			{
				pointPlotRenderer._privateBackingFieldForProperty_Shape_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)pointPlotRenderer).SetValue(ShapeProperty, e.OldValue);
				pointPlotRenderer._privateBackingFieldForProperty_Shape_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Shape'.", newValue);
			}
			PlotRenderer.OnVisualPropertyChanged((DependencyObject)(object)pointPlotRenderer, e);
			pointPlotRenderer.OnSubpropertyChanged();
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
