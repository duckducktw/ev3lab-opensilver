using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public sealed class CoordinateSystemTrait : Trait
{
	public static readonly CoordinateSystemTrait Cartesian = new CoordinateSystemTrait("Cartesian");

	public static readonly CoordinateSystemTrait Polar = new CoordinateSystemTrait("Polar");

	private readonly string _coordinateSystem;

	public string CoordinateSystem => _coordinateSystem;

	public CoordinateSystemTrait(string coordinateSystem)
		: base(TraitScope.BufferScope)
	{
		coordinateSystem.GuardParam("coordinateSystem").NotNull().NotEmpty();
		_coordinateSystem = coordinateSystem;
	}

	public override string ToString()
	{
		return CoordinateSystem + " Coordinate System";
	}

	protected override Trait SliceCore(TraitScope newScope, int offset)
	{
		return null;
	}

	protected override bool LocalEquals(Trait other)
	{
		CoordinateSystemTrait coordinateSystemTrait = other.AssertType<CoordinateSystemTrait>(new string[0]);
		return StringComparer.OrdinalIgnoreCase.Equals(CoordinateSystem, coordinateSystemTrait.CoordinateSystem);
	}

	protected override int GetLocalHashCode()
	{
		return StringComparer.OrdinalIgnoreCase.GetHashCode(CoordinateSystem);
	}
}
