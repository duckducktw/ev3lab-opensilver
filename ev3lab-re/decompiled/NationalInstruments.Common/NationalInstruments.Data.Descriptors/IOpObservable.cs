namespace NationalInstruments.Data.Descriptors;

public interface IOpObservable<TData> : IOpMultiSample<TData>, IDataTypeDescriptor<TData>
{
	IValueObserver<TData> GetValueObserver(TData value, Trait decomposeOption);
}
