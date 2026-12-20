namespace NationalInstruments.Data.Descriptors;

public interface IOpInfinity<TData> : IDataTypeDescriptor<TData>
{
	TData Infinity { get; }
}
