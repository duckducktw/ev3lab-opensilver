using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public sealed class CompositeUnitConverter<TData> : IUnitConverter<TData>
{
	private const string LogCategory = "CompositeUnitConverter";

	private readonly IUnitConverter<TData> _fromConverter;

	private readonly IUnitConverter<TData> _toConverter;

	public IUnitConverter<TData> FromConverter => _fromConverter;

	public IUnitConverter<TData> ToConverter => _toConverter;

	public Unit From => FromConverter.From;

	public Unit To => FromConverter.To;

	public bool CanConvert => FromConverter.CanConvert;

	public bool CanConvertBack => ToConverter.CanConvert;

	public CompositeUnitConverter(IUnitConverter<TData> fromConverter, IUnitConverter<TData> toConverter)
	{
		fromConverter.GuardParam("fromConverter").NotNull();
		toConverter.GuardParam("toConverter").NotNull().Satisfies(fromConverter.From == toConverter.To && toConverter.From == fromConverter.To, "Converters must support complimentary units.", new object[0]);
		_fromConverter = fromConverter;
		_toConverter = toConverter;
		if (!FromConverter.CanConvert)
		{
			Log.Warning("CompositeUnitConverter", "Given '{0}' to '{1}' converter returns false for CanConvert: {2}", From, To, FromConverter);
		}
		if (!ToConverter.CanConvert)
		{
			Log.Warning("CompositeUnitConverter", "Given '{0}' to '{1}' converter returns false for CanConvert: {2}", To, From, ToConverter);
		}
	}

	public bool TryConvert(TData value, out TData result)
	{
		return FromConverter.TryConvert(value, out result);
	}

	public bool TryConvertBack(TData value, out TData result)
	{
		return ToConverter.TryConvert(value, out result);
	}

	public override string ToString()
	{
		return "CompositeUnitConverter<{0}>: From={1}, To={2}".FormatWithCurrentCulture(typeof(TData).Name, From, To);
	}
}
