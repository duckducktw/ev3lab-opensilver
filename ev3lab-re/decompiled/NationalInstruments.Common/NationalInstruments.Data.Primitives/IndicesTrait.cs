using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public abstract class IndicesTrait : Trait
{
	protected internal static readonly int[] AllIndicesInScope = new int[0];

	protected IndicesTrait(TraitScope scope)
		: base(scope)
	{
		scope.GuardParam("scope").NotEmpty().IsRangeScope();
	}

	protected static int[] ValidateIndices(TraitScope scope, string indicesName, IEnumerable<int> indices)
	{
		Guard<IEnumerable<int>> guard = indices.GuardParam(indicesName).NotNull();
		int num = 0;
		List<int> list = new List<int>();
		foreach (int index in indices)
		{
			if (UpdateSortedIndices(list, index) && !scope.Contains(index))
			{
				guard.ElementSatisfies(num, "Index is not in the scope's range.", new object[0]);
			}
			num++;
		}
		if (list.Count != scope.Length)
		{
			return list.ToArray();
		}
		return AllIndicesInScope;
	}

	protected static void UpdateHashCode(int[] indices, ref int hash)
	{
		indices.GuardParam("indices").NotNull();
		if (object.ReferenceEquals(indices, AllIndicesInScope))
		{
			hash = ((hash << 5) + hash) ^ 0x7FFFFFFF;
			return;
		}
		foreach (int num in indices)
		{
			hash = ((hash << 5) + hash) ^ num.GetHashCode();
		}
	}

	protected static IEnumerable<int> GetIndices(TraitScope scope, int[] indices)
	{
		indices.GuardParam("indices").NotNull();
		scope.GuardParam("scope").IsRangeScope();
		if (!object.ReferenceEquals(indices, AllIndicesInScope))
		{
			return indices.WrapEnumerable();
		}
		return Enumerable.Range(scope.StartIndex.Value, scope.Length.Value);
	}

	protected static bool RetargetIndices(ref int[] indices, TraitScope newScope, int offset)
	{
		indices.GuardParam("indices").NotNull();
		if (indices.Length == 0)
		{
			return object.ReferenceEquals(indices, AllIndicesInScope);
		}
		IEnumerable<int> source = ((offset == 0) ? indices : indices.Select((int i) => i + offset));
		indices = source.Where(((TraitScope)newScope).Contains).ToArray();
		return indices.Length > 0;
	}

	internal static bool UpdateSortedIndices(List<int> uniqueSortedIndices, int index)
	{
		int num = uniqueSortedIndices.Count - 1;
		if (num >= 0)
		{
			num = uniqueSortedIndices[num];
		}
		if (num < index)
		{
			uniqueSortedIndices.Add(index);
			return true;
		}
		if (num > index)
		{
			int num2 = uniqueSortedIndices.BinarySearch(index);
			if (num2 < 0)
			{
				uniqueSortedIndices.Insert(~num2, index);
				return true;
			}
		}
		return false;
	}
}
