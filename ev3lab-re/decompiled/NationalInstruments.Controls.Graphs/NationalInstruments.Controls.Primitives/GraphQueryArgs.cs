using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class GraphQueryArgs
{
	private readonly PlotsToSearch _privateBackingFieldForProperty_Plots;

	private readonly SearchDimensions _privateBackingFieldForProperty_Dimension;

	private readonly SearchDirections _privateBackingFieldForProperty_Direction;

	private readonly bool _privateBackingFieldForProperty_IsInclusive;

	public PlotsToSearch Plots => _privateBackingFieldForProperty_Plots;

	public SearchDimensions Dimension => _privateBackingFieldForProperty_Dimension;

	public SearchDirections Direction => _privateBackingFieldForProperty_Direction;

	public bool IsInclusive => _privateBackingFieldForProperty_IsInclusive;

	public GraphQueryArgs(PlotsToSearch plots, SearchDimensions dimension, SearchDirections direction, bool isInclusive)
	{
		plots.GuardParam("plots").EnumIsDefined();
		dimension.GuardParam("dimension").EnumIsDefined();
		direction.GuardParam("direction").EnumIsDefined();
		_privateBackingFieldForProperty_Plots = plots;
		_privateBackingFieldForProperty_Dimension = dimension;
		_privateBackingFieldForProperty_Direction = direction;
		_privateBackingFieldForProperty_IsInclusive = isInclusive;
	}
}
