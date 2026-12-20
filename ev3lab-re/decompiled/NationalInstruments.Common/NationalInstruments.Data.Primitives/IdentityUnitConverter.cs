using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public sealed class IdentityUnitConverter<TData> : IUnitConverter<TData>
{
	private readonly Unit _unit;

	public Unit From => _unit;

	public Unit To => _unit;

	public bool CanConvert => true;

	public bool CanConvertBack => true;

	public IdentityUnitConverter(Unit unit)
	{
		unit.GuardParam("unit").NotNull();
		_unit = unit;
	}

	public bool TryConvert(TData value, out TData result)
	{
		result = value;
		return true;
	}

	public bool TryConvertBack(TData value, out TData result)
	{
		result = value;
		return true;
	}

	public override string ToString()
	{
		return "IdentityUnitConverter<{0}>: Unit={1}".FormatWithCurrentCulture(typeof(TData).Name, _unit);
	}
}
