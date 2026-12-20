using System;

namespace NationalInstruments.Data.Descriptors;

public interface IOpFormat<TData> : IDataTypeDescriptor<TData>, IOpConversion<string, TData>
{
	string RoundTripFormat { get; }

	string ToString(TData value, string format, IFormatProvider formatProvider);

	bool TryParse(string input, string format, IFormatProvider formatProvider, out TData result);

	TData Parse(string input, string format, IFormatProvider formatProvider);
}
