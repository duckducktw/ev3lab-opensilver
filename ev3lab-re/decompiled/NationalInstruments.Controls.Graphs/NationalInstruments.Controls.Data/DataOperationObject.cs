using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public abstract class DataOperationObject : EnumObject
{
	internal interface IValueTester
	{
		int Size { get; }

		bool IsInvalidValue(int valueIndex);
	}

	public static readonly Range<double> VisibleRange = MathUtility.VisibleRelativeRange;

	public static int[] Reduce(IList<DataOperationObject> requested)
	{
		requested.GuardParam("requested").NotNull().NotEmpty();
		int[] array = new int[requested.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = i;
			DataOperationObject right = requested[i];
			for (int j = 0; j < array.Length; j++)
			{
				if (j > i || (j < i && array[j] == j))
				{
					DataOperationObject left = requested[j];
					DataOperationComparison dataOperationComparison = Compare(left, right);
					if (dataOperationComparison == DataOperationComparison.MoreConservative || dataOperationComparison == DataOperationComparison.Equivalent)
					{
						array[i] = j;
						break;
					}
				}
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			int num;
			for (num = array[k]; num != array[num]; num = array[num])
			{
			}
			array[k] = num;
		}
		return array;
	}

	public static DataOperationComparison Compare(DataOperationObject left, DataOperationObject right)
	{
		left.GuardParam("left").NotNull();
		right.GuardParam("right").NotNull().Satisfies(object.ReferenceEquals(left.UnderlyingType, right.UnderlyingType), "Cannot compare objects with different underlying types.", new object[0]);
		if (object.ReferenceEquals(left, right))
		{
			return DataOperationComparison.Equivalent;
		}
		return Combine(left.CompareOperation(right), right.CompareOperation(left));
	}

	protected abstract DataOperationComparison CompareOperation(DataOperationObject other);

	public sealed override bool Equals(object obj)
	{
		DataOperationObject dataOperationObject = obj as DataOperationObject;
		if (!object.ReferenceEquals(dataOperationObject, null) && object.ReferenceEquals(UnderlyingType, dataOperationObject.UnderlyingType))
		{
			return Compare(this, dataOperationObject) == DataOperationComparison.Equivalent;
		}
		return false;
	}

	public override int GetHashCode()
	{
		Log.Warning(typeof(DataOperationObject).Name, "Data operation objects are not intended for use as dictionary keys.");
		return 0;
	}

	private static DataOperationComparison Combine(DataOperationComparison left, DataOperationComparison originalRight)
	{
		DataOperationComparison dataOperationComparison = Reverse(originalRight);
		if (left == DataOperationComparison.Unknown && dataOperationComparison == DataOperationComparison.Unknown)
		{
			return DataOperationComparison.Incompatible;
		}
		if (dataOperationComparison == DataOperationComparison.Unknown)
		{
			return left;
		}
		if (left == DataOperationComparison.Unknown)
		{
			return dataOperationComparison;
		}
		return (left <= dataOperationComparison) ? left : dataOperationComparison;
	}

	private static DataOperationComparison Reverse(DataOperationComparison value)
	{
		return value switch
		{
			DataOperationComparison.MoreConservative => DataOperationComparison.MoreAggressive, 
			DataOperationComparison.MoreAggressive => DataOperationComparison.MoreConservative, 
			_ => value, 
		};
	}

	private static void GuardIndices(IList<int> indices, string paramName, int dataCount, IList<int> otherIndices)
	{
		indices.GuardParam(paramName).NotNull().NotEmpty()
			.ElementSatisfies(indices.IndexOf((int i) => i >= dataCount), "Collection cannot contain index values outside of the data collection.", new object[0])
			.ElementSatisfies(indices.IndexOf((int i) => otherIndices.Contains(i)), "Collection cannot contain same index values as other collection.", new object[0]);
	}

	internal static bool GetCoordinateData(RelativeDataCollection data, IList<int> horizontalIndices, IList<int> verticalIndices, out RelativeDataCollection horizontalData, out RelativeDataCollection verticalData)
	{
		data.GuardParam("data").NotNull().NotEmpty();
		GuardIndices(horizontalIndices, "horizontalIndices", data.Count, Default<int>.EmptyArray);
		GuardIndices(verticalIndices, "verticalIndices", data.Count, horizontalIndices);
		if (data.Size == 0)
		{
			horizontalData = null;
			verticalData = null;
			return false;
		}
		horizontalData = new RelativeDataCollection(horizontalIndices.Select((int i) => data[i]));
		verticalData = new RelativeDataCollection(verticalIndices.Select((int i) => data[i]));
		return true;
	}

	internal static RelativeDataCollection RemoveBufferRanges(RelativeDataCollection data, IList<Range<int>> removeRanges, bool markRemoveLocations)
	{
		if (removeRanges.Count == 0)
		{
			return data;
		}
		int size = data.Size;
		int num = 0;
		List<int> list = new List<int>(removeRanges.Count);
		List<Pair<int, int>> list2 = new List<Pair<int, int>>(removeRanges.Count + 1);
		int i = 0;
		int num2 = 0;
		for (; i <= removeRanges.Count; i++)
		{
			Range<int> range;
			if (i == removeRanges.Count)
			{
				range = new Range<int>(size, size);
			}
			else
			{
				range = removeRanges[i];
				bool condition = range.Minimum >= num2 && range.Maximum <= size;
				range.GuardValue("GetRemoveRanges").Satisfies(condition, "Remove ranges contained out of order range '{0}'.", range);
			}
			int num3 = range.Minimum - num2;
			if (num3 > 0)
			{
				if ((double)num > 0.0)
				{
					list.Add(num);
				}
				num += num3;
				list2.Add(Pair.Create(num2, num3));
			}
			num2 = 1 + range.Maximum;
		}
		int count = data.Count;
		Buffer<double>[] array = new Buffer<double>[count];
		NamedIndicesTrait removeLocations = ((markRemoveLocations && list.Count > 0) ? new NamedIndicesTrait(new TraitScope(0, num), "Remove Locations", list) : null);
		for (int j = 0; j < count; j++)
		{
			Buffer<double> buffer = data[j];
			WritableBuffer<double> writableBuffer = GetWritableBuffer(buffer, num, removeLocations, list2);
			int num4 = 0;
			foreach (Pair<int, int> item3 in list2)
			{
				int item = item3.Item1;
				int item2 = item3.Item2;
				buffer.CopyTo(item, writableBuffer, num4, item2);
				num4 += item2;
			}
			array[j] = writableBuffer.MakeReadable();
		}
		return new RelativeDataCollection(array);
	}

	private static WritableBuffer<double> GetWritableBuffer(Buffer<double> buffer, int size, NamedIndicesTrait removeLocations, List<Pair<int, int>> copyRanges)
	{
		WritableBuffer<double> writableBuffer = BufferPool.Default.GetWritableBuffer<double>(size, buffer.Unit);
		List<int> list = null;
		TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
		traitQueryOptions.Scope = TraitScope.BufferScope;
		traitQueryOptions.ScopeComparison = ScopeComparison.ContainedBy;
		TraitQueryOptions query = traitQueryOptions;
		foreach (Trait trait in buffer.Traits.GetTraits(query))
		{
			NamedIndicesTrait namedIndicesTrait = trait as NamedIndicesTrait;
			if (namedIndicesTrait == null)
			{
				writableBuffer.Traits.Add(trait);
			}
			else if (namedIndicesTrait.Name.OrdinalEqual("Remove Locations"))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.AddRange(namedIndicesTrait.Indices);
			}
		}
		if (list != null && list.Count > 0)
		{
			list.Sort();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (Pair<int, int> copyRange in copyRanges)
			{
				int item = copyRange.Item1;
				int item2 = copyRange.Item2;
				int num4 = item + item2;
				num2 += item - num3;
				num3 = num4;
				while (num < list.Count && list[num] < num4)
				{
					int num5 = list[num];
					if (num5 < item)
					{
						list.RemoveAt(num);
						continue;
					}
					list[num] = num5 - num2;
					num++;
				}
				if (num >= list.Count)
				{
					break;
				}
			}
			list.RemoveRange(num, list.Count - num);
			if (removeLocations != null)
			{
				list.AddRange(removeLocations.Indices);
			}
			removeLocations = new NamedIndicesTrait(new TraitScope(0, size), "Remove Locations", list);
		}
		if (removeLocations != null)
		{
			writableBuffer.Traits.Add(removeLocations);
		}
		return writableBuffer;
	}

	internal static IList<Range<int>> GetRemoveRanges(IValueTester valueTester)
	{
		List<Range<int>> list = new List<Range<int>>();
		int num = -1;
		int size = valueTester.Size;
		for (int num2 = size - 1; num2 >= -1; num2--)
		{
			bool flag = num2 >= 0 && valueTester.IsInvalidValue(num2);
			bool flag2 = num >= 0;
			if (flag != flag2)
			{
				if (flag)
				{
					num = num2;
				}
				else
				{
					Range<int> item = new Range<int>(num2 + 1, num);
					list.Add(item);
					num = -1;
				}
			}
		}
		list.Reverse();
		return list;
	}
}
