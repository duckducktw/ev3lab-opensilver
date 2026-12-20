using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public sealed class PolarPlot : RenderablePlot
{
	public static readonly DependencyProperty AdjustRadiusScaleProperty;

	protected override bool AdjustHorizontalScaleCore => false;

	protected override bool AdjustVerticalScaleCore => AdjustRadiusScale;

	public bool AdjustRadiusScale
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AdjustRadiusScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AdjustRadiusScaleProperty, (object)value);
		}
	}

	public PolarPlot()
	{
	}

	public PolarPlot(object label)
	{
		Label = label;
	}

	protected override void OnParentRegistered()
	{
		GraphParent.GuardParam("parent").Is<PolarGraph>();
		base.OnParentRegistered();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PolarPlot()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		AdjustRadiusScaleProperty = DependencyProperty.Register("AdjustRadiusScale", typeof(bool), typeof(PolarPlot), new PropertyMetadata((object)true));
	}
}
