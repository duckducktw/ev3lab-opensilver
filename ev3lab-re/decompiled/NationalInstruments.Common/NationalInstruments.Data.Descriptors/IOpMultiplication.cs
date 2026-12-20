namespace NationalInstruments.Data.Descriptors;

public interface IOpMultiplication<TData, TFactor> : IDataTypeDescriptor<TData>
{
	TData Multiply(TData value, TFactor factor);
}
