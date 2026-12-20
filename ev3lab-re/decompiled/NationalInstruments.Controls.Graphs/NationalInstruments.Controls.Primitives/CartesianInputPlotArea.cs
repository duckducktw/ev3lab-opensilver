using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.Controls.Primitives;

public class CartesianInputPlotArea : InputPlotArea
{
	private InputDataPlotArea _privateBackingFieldForProperty_DataPlotAreaValue;

	protected override InputDataPlotArea DataPlotArea => DataPlotAreaValue;

	private InputDataPlotArea DataPlotAreaValue
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DataPlotAreaValue, null))
			{
				DataPlotAreaValue = new CartesianInputDataPlotArea((Control)(object)this);
			}
			return _privateBackingFieldForProperty_DataPlotAreaValue;
		}
		set
		{
			if (!EqualityComparer<InputDataPlotArea>.Default.Equals(_privateBackingFieldForProperty_DataPlotAreaValue, value))
			{
				_privateBackingFieldForProperty_DataPlotAreaValue = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static CartesianInputPlotArea()
	{
	}

	public CartesianInputPlotArea()
	{
		base.DefaultStyleKey = typeof(CartesianInputPlotArea);
	}
}
