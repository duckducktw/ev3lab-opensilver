using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public sealed class PlotValue
{
	private readonly IPlotObserver _privateBackingFieldForProperty_PlotObserver;

	private readonly IList _privateBackingFieldForProperty_Value;

	private readonly int _privateBackingFieldForProperty_ValueIndex;

	public IQueryableGraph Graph => PlotObserver.GraphParent.AssertType<IQueryableGraph>(new string[0]);

	public IPlotObserver PlotObserver => _privateBackingFieldForProperty_PlotObserver;

	public IList Value => _privateBackingFieldForProperty_Value;

	public int ValueIndex => _privateBackingFieldForProperty_ValueIndex;

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design")]
	public Point GetRelativePosition()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return Graph.DataToRelative(PlotObserver, Value);
	}

	public PlotValue(IPlotObserver plotObserver, IList value, int valueIndex)
	{
		plotObserver.GuardParam("plotObserver").NotNull().Satisfies(plotObserver.IsValid, "Plot observer must be valid.", new object[0])
			.Satisfies(plotObserver.GraphParent is IQueryableGraph, "Plot observer must have an IQueryableGraph parent.", new object[0]);
		value.GuardParam("value").NotNull();
		valueIndex.GuardParam("valueIndex").IsInRange(valueIndex >= 0, "Value must be non-negative.", new object[0]);
		_privateBackingFieldForProperty_PlotObserver = plotObserver;
		_privateBackingFieldForProperty_Value = value;
		_privateBackingFieldForProperty_ValueIndex = valueIndex;
	}
}
