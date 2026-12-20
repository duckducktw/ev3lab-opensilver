using System;

namespace NationalInstruments.Data.Descriptors;

public interface IOpFormatInBase<TData> : IOpFormat<TData>, IDataTypeDescriptor<TData>, IOpConversion<string, TData>
{
	string ToString(TData value, int toBase, IFormatProvider formatProvider);

	bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out TData result);

	TData Parse(string input, int fromBase, IFormatProvider formatProvider);
}
