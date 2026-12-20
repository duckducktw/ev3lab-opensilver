using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal static class BufferExtensions
{
	public const string Aggregator = "New Samples Aggregator";

	public const string SliceTaken = "Slice Taken";

	private static readonly IGenericMaker<Func<object, IBuffer>> _getBufferMaker = GenericMemberUtility.CreateMethodMaker<object, IBuffer>(new Expression<Func<IBuffer>>[1]
	{
		() => GetBuffer(0.0)
	});

	private static readonly IGenericMaker<Func<IBuffer, IBuffer, bool>> _sequenceEqualMaker = GenericMemberUtility.CreateMethodMaker<IBuffer, IBuffer, bool>(new Expression<Func<bool>>[1]
	{
		() => SequenceEqual<double>(null, null)
	});

	private static readonly IGenericMaker<Func<IList<IBuffer>, IBuffer>> _joinBuffersMaker = GenericMemberUtility.CreateMethodMaker<IList<IBuffer>, IBuffer>(new Expression<Func<IBuffer>>[1]
	{
		() => JoinBuffers<double>(null)
	});

	public static IBuffer GetBuffer(object value)
	{
		Func<object, IBuffer> func = _getBufferMaker.Make(value.GetType());
		return func(value);
	}

	public static IList<int> GetCullLocations(Buffer<double> xValues, Buffer<double> yValues)
	{
		TraitQueryOptions query = TraitQueryOptions.FindTraits<NamedIndicesTrait>(TraitScope.BufferScope);
		IEnumerable<Trait> traits = xValues.Traits.GetTraits(query).Concat(yValues.Traits.GetTraits(query));
		return NamedIndicesTrait.GetAllIndices(traits, "Remove Locations");
	}

	public static IBuffer[] GetReadableBuffers(this IList<IBuffer> buffers)
	{
		return buffers.GetReadableBuffers(null);
	}

	public static IBuffer[] GetReadableBuffers(this IList<IBuffer> buffers, Func<Trait, Trait> traitFilter)
	{
		if (buffers == null || buffers.Count == 0)
		{
			return Default<IBuffer>.EmptyArray;
		}
		IBuffer[] array = new IBuffer[buffers.Count];
		for (int i = 0; i < array.Length; i++)
		{
			IBuffer buffer = buffers[i];
			array[i] = buffer.GetReadable(traitFilter);
		}
		return array;
	}

	public static int BinarySearch<TData>(this Buffer<TData> buffer, TData value, IOpComparison<TData> comparer, out int index)
	{
		int num = 0;
		int num2 = buffer.Size;
		while (num2 > num)
		{
			int num3 = num + (num2 - num) / 2;
			TData left = buffer[num3];
			int num4 = comparer.Compare(left, value);
			if (num4 < 0)
			{
				num = num3 + 1;
				continue;
			}
			if (num4 > 0)
			{
				num2 = num3;
				continue;
			}
			int num5 = num2;
			int num6 = num3;
			num2 = num6;
			while (num2 > num)
			{
				num3 = num + (num2 - num) / 2;
				left = buffer[num3];
				num4 = comparer.Compare(left, value);
				if (num4 < 0)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3;
				}
			}
			index = num;
			num = num6;
			num2 = num5;
			while (num2 > num)
			{
				num3 = num + (num2 - num) / 2;
				left = buffer[num3];
				num4 = comparer.Compare(left, value);
				if (num4 <= 0)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3;
				}
			}
			return num - index;
		}
		index = num;
		return 0;
	}

	public static Buffer<TData> ToBuffer<TData>(this TData[] list)
	{
		return BufferPool.Default.GetBuffer(list, Unit.None);
	}

	public static Buffer<TData> ToBuffer<TData>(this TData[] list, Buffer<TData> referenceBuffer)
	{
		return BufferPool.Default.GetBuffer(list, referenceBuffer.Unit);
	}

	public static Buffer<TData> ToBuffer<TData>(this List<TData> list)
	{
		TData[] samples = list.ToArray();
		return BufferPool.Default.GetBuffer(samples, Unit.None);
	}

	public static Buffer<TData> ToBuffer<TData>(this List<TData> list, Buffer<TData> referenceBuffer)
	{
		TData[] samples = list.ToArray();
		return BufferPool.Default.GetBuffer(samples, referenceBuffer.Unit);
	}

	public static bool SequenceEqual(this IBuffer left, IBuffer right)
	{
		Type dataType = left.DataType;
		Func<IBuffer, IBuffer, bool> func = _sequenceEqualMaker.Make(dataType);
		return func(left, right);
	}

	public static IBuffer JoinBuffers(this IList<IBuffer> buffers)
	{
		if (buffers.Count == 1)
		{
			return buffers[0];
		}
		Type dataType = buffers[0].DataType;
		Func<IList<IBuffer>, IBuffer> func = _joinBuffersMaker.Make(dataType);
		return func(buffers);
	}

	private static IBuffer GetBuffer<TData>(TData value)
	{
		return new TData[1] { value }.ToBuffer();
	}

	private static bool SequenceEqual<TData>(Buffer<TData> left, Buffer<TData> right)
	{
		return Enumerable.SequenceEqual(left, right);
	}

	private static IBuffer JoinBuffers<TData>(IList<IBuffer> buffers)
	{
		Unit unit = ((buffers[0].Unit == Unit.None) ? Unit.None : buffers.Select((IBuffer b) => b.Unit).Aggregate((Unit l, Unit r) => (!(l == r)) ? Unit.None : l));
		return BufferPool.Join(buffers.Cast<Buffer<TData>>(), unit);
	}
}
