using System;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Data;

public sealed class RelativeValueUnit : Unit
{
	private static readonly RelativeValueUnit _instanceValue = new RelativeValueUnit();

	public static RelativeValueUnit Instance => _instanceValue;

	private RelativeValueUnit()
	{
	}

	protected override string ToStringCore(string format, IFormatProvider provider)
	{
		return "Relative Value";
	}

	protected override IUnitConverter<TData> CreateConverter<TData>(Unit to)
	{
		return null;
	}

	protected override bool EqualsCore(Unit other)
	{
		return object.ReferenceEquals(other, Instance);
	}

	protected override int GetHashCodeCore()
	{
		return 0;
	}
}
