using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public sealed class ReversedUnitConverter<TData> : IUnitConverter<TData>
{
	private readonly IUnitConverter<TData> _converter;

	public IUnitConverter<TData> Converter => _converter;

	public Unit From => Converter.To;

	public Unit To => Converter.From;

	public bool CanConvert => Converter.CanConvertBack;

	public bool CanConvertBack => Converter.CanConvert;

	public ReversedUnitConverter(IUnitConverter<TData> converter)
	{
		converter.GuardParam("converter").NotNull();
		_converter = converter;
	}

	public bool TryConvert(TData value, out TData result)
	{
		return Converter.TryConvertBack(value, out result);
	}

	public bool TryConvertBack(TData value, out TData result)
	{
		return Converter.TryConvert(value, out result);
	}

	public override string ToString()
	{
		return "Reversed " + Converter;
	}
}
