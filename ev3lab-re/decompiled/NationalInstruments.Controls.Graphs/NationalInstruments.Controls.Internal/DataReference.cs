using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

[DataTypeDescriptor(typeof(DataReferenceDescriptor))]
internal sealed class DataReference
{
	private readonly ReadOnlyCollection<Type> _dimensionDataTypes;

	private IList<IBuffer> _data;

	public ReadOnlyCollection<Type> DimensionDataTypes => _dimensionDataTypes;

	public DataReference(IList<IBuffer> data, ReadOnlyCollection<Type> dimensionDataTypes)
	{
		_data = data;
		_dimensionDataTypes = dimensionDataTypes;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static DataReference()
	{
		DataTypeDescriptors.InstantiateType = (Type type) => Activator.CreateInstance(type);
	}

	public IList<IBuffer> GetData()
	{
		return _data.GetReadableBuffers();
	}

	public void ClearData()
	{
		if (_data.Count > 0)
		{
			_data.DisposeAll();
			_data = Default<IBuffer>.EmptyArray;
		}
	}

	public static ReadOnlyCollection<Type> GetDimensionDataTypes(IList<IBuffer> data)
	{
		Type[] array = new Type[data.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = data[i].DataType;
		}
		return array.ToReadOnlyCollection();
	}
}
