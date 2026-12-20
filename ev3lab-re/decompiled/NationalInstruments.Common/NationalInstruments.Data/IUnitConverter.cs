namespace NationalInstruments.Data;

public interface IUnitConverter<TData>
{
	Unit From { get; }

	Unit To { get; }

	bool CanConvert { get; }

	bool CanConvertBack { get; }

	bool TryConvert(TData value, out TData result);

	bool TryConvertBack(TData value, out TData result);
}
