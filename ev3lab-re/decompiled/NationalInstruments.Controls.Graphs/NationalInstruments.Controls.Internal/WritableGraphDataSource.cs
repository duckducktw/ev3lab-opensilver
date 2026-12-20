using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

[DataTypeDescriptor(typeof(WritableGraphDataSource))]
internal struct WritableGraphDataSource(ReadOnlyCollection<IBuffer> buffers) : IOpMultiSample<WritableGraphDataSource>, IDataTypeDescriptor<WritableGraphDataSource>
{
	private readonly ReadOnlyCollection<IBuffer> _buffers = buffers;

	[SuppressMessage("Microsoft.Usage", "CA2207:InitializeValueTypeStaticFieldsInline", Justification = "Required for SL workaround.")]
	static WritableGraphDataSource()
	{
		DataTypeDescriptors.InstantiateType = (Type type) => Activator.CreateInstance(type);
	}

	public override string ToString()
	{
		return typeof(WritableGraphDataSource).Name;
	}

	public WritableGraphDataSource GetDefaultValue()
	{
		return default;
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(WritableGraphDataSource value, Trait decomposeOption)
	{
		Type[] array = new Type[value._buffers.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = value._buffers[i].DataType;
		}
		return array.ToReadOnlyCollection();
	}

	public IList<IBuffer> Decompose(WritableGraphDataSource value, Trait decomposeOption)
	{
		return GetBuffers(value._buffers);
	}

	public WritableGraphDataSource Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		IBuffer[] buffers = GetBuffers(dimensionValues);
		return new WritableGraphDataSource(buffers.ToReadOnlyCollection());
	}

	private static IBuffer[] GetBuffers(IList<IBuffer> dimensionValues)
	{
		IBuffer[] array = new IBuffer[dimensionValues.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = dimensionValues[i].GetReadable();
		}
		return array;
	}
}
