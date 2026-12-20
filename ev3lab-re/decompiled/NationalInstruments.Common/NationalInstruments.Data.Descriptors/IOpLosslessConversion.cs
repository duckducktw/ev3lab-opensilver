namespace NationalInstruments.Data.Descriptors;

public interface IOpLosslessConversion<TData, TResult> : IOpConversion<TData, TResult>
{
	TResult Convert(TData value);
}
