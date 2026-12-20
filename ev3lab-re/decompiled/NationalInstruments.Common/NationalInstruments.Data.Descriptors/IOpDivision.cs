namespace NationalInstruments.Data.Descriptors;

public interface IOpDivision<TData, TFactor> : IDataTypeDescriptor<TData>
{
	TData Divide(TData value, TFactor factor);

	TFactor Remainder(TData value, TFactor factor);
}
