using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct DataReferenceDescriptor : IOpMultiSample<DataReference>, IDataTypeDescriptor<DataReference>
{
	public DataReference GetDefaultValue()
	{
		IBuffer[] data = new IBuffer[1] { BufferPool.GetEmptyBuffer<int>() };
		ReadOnlyCollection<Type> dimensionDataTypes = new Type[1] { typeof(int) }.ToReadOnlyCollection();
		return new DataReference(data, dimensionDataTypes);
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(DataReference value, Trait decomposeOption)
	{
		return value.DimensionDataTypes;
	}

	public IList<IBuffer> Decompose(DataReference value, Trait decomposeOption)
	{
		return value.GetData();
	}

	public DataReference Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		ReadOnlyCollection<Type> dimensionDataTypes = DataReference.GetDimensionDataTypes(dimensionValues);
		return new DataReference(dimensionValues, dimensionDataTypes);
	}
}
