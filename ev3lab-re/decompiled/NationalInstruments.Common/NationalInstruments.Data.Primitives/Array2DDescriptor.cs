using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Array2DDescriptor<TData> : IOpMultiSample<TData[,]>, IDataTypeDescriptor<TData[,]>
{
	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[3]
	{
		typeof(int),
		typeof(int),
		typeof(TData)
	}.ToReadOnlyCollection();

	private static readonly BufferPool bufferManager = BufferPool.Default;

	public TData[,] GetDefaultValue()
	{
		return new TData[0, 0];
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(TData[,] value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		return _dimensionDataTypes;
	}

	public IList<IBuffer> Decompose(TData[,] value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		int length = value.GetLength(0);
		int length2 = value.GetLength(1);
		int num = length * length2;
		TData[] array = new TData[num];
		int num2 = 0;
		int num3 = 0;
		while (num2 < length)
		{
			for (int i = 0; i < length2; i++)
			{
				int num4 = num3 + i;
				array[num4] = value[num2, i];
			}
			num2++;
			num3 += length2;
		}
		Buffer<int> buffer = SequenceBufferPool.CreateIntervalBuffer(num, Unit.None, 0, 1, Math.Max(length2, 1));
		buffer.Traits.Add(IndexBufferTrait.Instance);
		Buffer<int> buffer2;
		using (Buffer<int> element = SequenceBufferPool.CreateIntervalBuffer(length2, Unit.None, 0, 1, 1))
		{
			buffer2 = BufferPool.Join(Enumerable.Repeat(element, length), Unit.None);
			buffer2.Traits.Add(IndexBufferTrait.Instance);
		}
		Buffer<TData> buffer3 = BufferPool.Default.GetBuffer(array, Unit.None);
		return new IBuffer[3] { buffer, buffer2, buffer3 };
	}

	public TData[,] Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		dimensionValues.GuardParam("dimensionValues").NotNull().BufferTypesAndSizesMatch(_dimensionDataTypes);
		Buffer<int> buffer = dimensionValues[0].AssertType<Buffer<int>>(new string[0]);
		int num = buffer.Distinct().Count();
		int num2 = buffer.Size / num;
		Buffer<TData> buffer2 = dimensionValues[2].AssertType<Buffer<TData>>(new string[0]);
		TData[,] array = new TData[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				int index = i * num2 + j;
				array[i, j] = buffer2[index];
			}
		}
		return array;
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}
}
