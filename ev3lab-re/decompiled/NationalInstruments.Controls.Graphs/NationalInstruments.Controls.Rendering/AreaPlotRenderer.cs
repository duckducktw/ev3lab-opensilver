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

public sealed class AreaPlotRenderer : PlotRenderer
{
	private static readonly RenderTargetOptionsCreator _visualOptionsCreator;

	private static DataRequirements _dataRequirements;

	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty FillBaselineProperty;

	private RenderTargetOptions _privateBackingFieldForProperty_Options;

	private bool _privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL;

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

	public override SupportedRenderModes SupportedRenderModes => SupportedRenderModes.Vector;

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
		if (Fill != null)
		{
			Buffer<double> buffer = data[0];
			Buffer<double> buffer2 = data[1];
			Buffer<double> buffer3 = data[3];
			Buffer<double> buffer4 = data[2];
			int size = data.Size;
			int num = size * 2;
			double[] array = new double[num];
			double[] array2 = new double[num];
			int num2 = 0;
			int num3 = num - 1;
			while (num2 < size)
			{
				array[num2] = buffer[num2];
				array2[num2] = buffer2[num2];
				array[num3] = buffer3[num2];
				array2[num3] = buffer4[num2];
				num2++;
				num3--;
			}
			Buffer<double> xRelativeValues = array.ToBuffer(buffer);
			Buffer<double> yRelativeValues = array2.ToBuffer(buffer2);
			target.DrawArea(Options, xRelativeValues, yRelativeValues);
		}
	}

	private static void InitializeType()
	{
		_visualOptionsCreator.AddProperty(RenderTargetOptionsProperty.Fill, FillProperty).AddValue(RenderTargetOptionsProperty.StrokeThickness, 0.0);
		_dataRequirements = new DataRequirements(DataCulling.PreserveAreas, DataDecimation.CoLinear, new DataDimension(DataDimensionSource.IndexData, DataDimensionScale.IndependentScale), new DataDimension(DataDimensionSource.SampleData, DataDimensionScale.DependentScale), new DataDimension(DataDimensionSource.FromProperty(FillBaselineProperty, GetBaselineSampleSource), DataDimensionScale.DependentScale), new DataDimension(DataDimensionSource.FromProperty(FillBaselineProperty, GetBaselineIndexSource), DataDimensionScale.IndependentScale));
	}

	private static DataDimensionSource GetBaselineSampleSource(object value, DataDimensionArgs args)
	{
		FillBaseline fillBaseline = value.AssertType<FillBaseline>(new string[0]);
		return fillBaseline.GetDataSource();
	}

	private static DataDimensionSource GetBaselineIndexSource(object value, DataDimensionArgs args)
	{
		FillBaseline fillBaseline = value.AssertType<FillBaseline>(new string[0]);
		if (!fillBaseline.PlotIndex.HasValue)
		{
			return DataDimensionSource.FromCurrentPlot(0);
		}
		return DataDimensionSource.FromPlot(fillBaseline.PlotIndex.Value, 0);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static AreaPlotRenderer()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		_visualOptionsCreator = new RenderTargetOptionsCreator();
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(AreaPlotRenderer), new PropertyMetadata((object)null, (PropertyChangedCallback)FillChangedShim));
		FillBaselineProperty = DependencyProperty.Register("FillBaseline", typeof(FillBaseline), typeof(AreaPlotRenderer), new PropertyMetadata((object)FillBaseline.NegativeInfinity, (PropertyChangedCallback)FillBaselineChangedShim));
		InitializeType();
	}

	private static void FillChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		AreaPlotRenderer areaPlotRenderer = (AreaPlotRenderer)(object)d;
		if (!areaPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL)
		{
			if (areaPlotRenderer.IsFrozen)
			{
				areaPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)areaPlotRenderer).SetValue(FillProperty, e.OldValue);
				areaPlotRenderer._privateBackingFieldForProperty_Fill_RevertingDependencyPropertyChange_SL = false;
				areaPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", areaPlotRenderer);
			}
			e.OldValue.SafeSubpropertyChanged(areaPlotRenderer.FillSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(areaPlotRenderer.FillSubpropertyChanged_SL, subscribe: true);
			PlotRenderer.OnNullableBoundVisualPropertyChanged((DependencyObject)(object)areaPlotRenderer, e);
			areaPlotRenderer.OnSubpropertyChanged();
		}
	}

	private void FillSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void FillBaselineChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		AreaPlotRenderer areaPlotRenderer = (AreaPlotRenderer)(object)d;
		if (!areaPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL)
		{
			if (areaPlotRenderer.IsFrozen)
			{
				areaPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)areaPlotRenderer).SetValue(FillBaselineProperty, e.OldValue);
				areaPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL = false;
				areaPlotRenderer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", areaPlotRenderer);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<FillBaseline>(newValue))
			{
				areaPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)areaPlotRenderer).SetValue(FillBaselineProperty, e.OldValue);
				areaPlotRenderer._privateBackingFieldForProperty_FillBaseline_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'FillBaseline'.", newValue);
			}
			PlotRenderer.OnVisualPropertyChanged((DependencyObject)(object)areaPlotRenderer, e);
			areaPlotRenderer.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		Fill.SafeFreeze<Brush>();
	}
}
