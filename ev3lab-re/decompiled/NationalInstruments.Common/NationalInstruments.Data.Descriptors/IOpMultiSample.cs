using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace NationalInstruments.Data.Descriptors;

public interface IOpMultiSample<TData> : IDataTypeDescriptor<TData>
{
	TData GetDefaultValue();

	ReadOnlyCollection<Type> GetDimensionDataTypes(TData value, Trait decomposeOption);

	IList<IBuffer> Decompose(TData value, Trait decomposeOption);

	TData Compose(IList<IBuffer> dimensionValues, Trait composeOption);
}
