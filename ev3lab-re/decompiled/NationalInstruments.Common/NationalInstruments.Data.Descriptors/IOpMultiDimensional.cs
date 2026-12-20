using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace NationalInstruments.Data.Descriptors;

public interface IOpMultiDimensional<TData> : IDataTypeDescriptor<TData>
{
	TData GetDefaultValue();

	ReadOnlyCollection<Type> GetDimensionDataTypes(TData value, Trait decomposeOption);

	IList<IBuffer> DecomposeValues(Buffer<TData> values, Trait decomposeOption);

	Buffer<TData> ComposeValues(IList<IBuffer> dimensionValues, Trait composeOption);
}
