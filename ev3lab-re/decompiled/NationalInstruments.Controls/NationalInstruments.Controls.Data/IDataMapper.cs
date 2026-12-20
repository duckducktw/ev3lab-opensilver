using System;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Data;

public interface IDataMapper
{
	Type DataType { get; }

	event EventHandler<DataMapperChangedEventArgs> DataMapperChanged;

	void Transform(double panFactor, double zoomFactor);
}
public interface IDataMapper<TData> : IDataMapper
{
	IDataTypeDescriptor<TData> Descriptor { get; }

	bool Contains(TData value);

	void AdjustRange(BufferCollection<TData> data);

	Buffer<double> Map(Buffer<TData> values);

	double Map(TData value);

	Buffer<TData> InverseMap(Buffer<double> relativeValues, Unit unit);

	bool TryInverseMap(double relativeValue, out TData value);
}
