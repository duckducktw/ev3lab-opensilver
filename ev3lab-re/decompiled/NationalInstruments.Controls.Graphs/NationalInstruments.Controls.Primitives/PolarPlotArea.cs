using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.Controls.Primitives;

public class PolarPlotArea : PlotArea
{
	private RenderArea _privateBackingFieldForProperty_AboveRenderAreaValue;

	private RenderArea _privateBackingFieldForProperty_BelowRenderAreaValue;

	private DataPlotArea _privateBackingFieldForProperty_DataPlotAreaValue;

	private RenderArea AboveRenderAreaValue
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_AboveRenderAreaValue, null))
			{
				AboveRenderAreaValue = new PolarRenderArea((Control)(object)this);
			}
			return _privateBackingFieldForProperty_AboveRenderAreaValue;
		}
		set
		{
			if (!EqualityComparer<RenderArea>.Default.Equals(_privateBackingFieldForProperty_AboveRenderAreaValue, value))
			{
				_privateBackingFieldForProperty_AboveRenderAreaValue = value;
			}
		}
	}

	private RenderArea BelowRenderAreaValue
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_BelowRenderAreaValue, null))
			{
				BelowRenderAreaValue = new PolarRenderArea((Control)(object)this);
			}
			return _privateBackingFieldForProperty_BelowRenderAreaValue;
		}
		set
		{
			if (!EqualityComparer<RenderArea>.Default.Equals(_privateBackingFieldForProperty_BelowRenderAreaValue, value))
			{
				_privateBackingFieldForProperty_BelowRenderAreaValue = value;
			}
		}
	}

	private DataPlotArea DataPlotAreaValue
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DataPlotAreaValue, null))
			{
				DataPlotAreaValue = new PolarDataPlotArea((Control)(object)this);
			}
			return _privateBackingFieldForProperty_DataPlotAreaValue;
		}
		set
		{
			if (!EqualityComparer<DataPlotArea>.Default.Equals(_privateBackingFieldForProperty_DataPlotAreaValue, value))
			{
				_privateBackingFieldForProperty_DataPlotAreaValue = value;
			}
		}
	}

	protected override RenderArea AboveRenderArea => AboveRenderAreaValue;

	protected override RenderArea BelowRenderArea => BelowRenderAreaValue;

	protected override DataPlotArea DataPlotArea => DataPlotAreaValue;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PolarPlotArea()
	{
	}

	public PolarPlotArea()
	{
		base.DefaultStyleKey = typeof(PolarPlotArea);
	}
}
