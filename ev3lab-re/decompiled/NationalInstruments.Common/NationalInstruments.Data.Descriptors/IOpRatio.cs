namespace NationalInstruments.Data.Descriptors;

public interface IOpRatio<TData> : IDataTypeDescriptor<TData>
{
	double Ratio(TData left, TData right);
}
