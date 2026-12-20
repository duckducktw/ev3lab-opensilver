namespace NationalInstruments.Data.Descriptors;

public interface IOpConversion<TData, TResult>
{
	ConversionResult TryConvert(TData value, out TResult result);
}
