using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public sealed class NoOpUnitConverter<TData> : IUnitConverter<TData>
{
	private readonly Unit _from;

	private readonly Unit _to;

	public Unit From => _from;

	public Unit To => _to;

	public bool CanConvert => false;

	public bool CanConvertBack => false;

	public NoOpUnitConverter(Unit from, Unit to)
	{
		from.GuardParam("from").NotNull();
		to.GuardParam("to").NotNull();
		_from = from;
		_to = to;
	}

	public bool TryConvert(TData value, out TData result)
	{
		result = default;
		return false;
	}

	public bool TryConvertBack(TData value, out TData result)
	{
		result = default;
		return false;
	}

	public override string ToString()
	{
		return "NoOpUnitConverter<{0}>: From={1}, To={2}".FormatWithCurrentCulture(typeof(TData).Name, From, To);
	}
}
