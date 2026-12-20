using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public sealed class ExtremeSamplesTraitFactory : TraitFactory
{
	private interface IFactory<TData>
	{
		IEnumerable<Trait> Create(Buffer<TData> buffer, TraitScope scope, IList<int> invalidSamples);

		Trait Aggregate(Buffer<TData> buffer, Trait[] traits);
	}

	private sealed class Factory<TData, TOperations> : IFactory<TData> where TOperations : struct, IOpComparison<TData>
	{
		private const int MinimumComparisonFactor = -1;

		private const int MaximumComparisonFactor = 1;

		private static readonly TOperations _ops = default;

		public IEnumerable<Trait> Create(Buffer<TData> buffer, TraitScope scope, IList<int> invalidSamples)
		{
			int value = scope.StartIndex.Value;
			int value2 = scope.EndIndex.Value;
			int index = -1;
			int nextIndexValue = invalidSamples.GetNextIndexValue(ref index, value);
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			for (int i = value; i <= value2; i++)
			{
				if (i == nextIndexValue)
				{
					nextIndexValue = invalidSamples.GetNextIndexValue(ref index);
					continue;
				}
				TData value3 = buffer[i];
				if (_ops.IsDefined(value3) && !_ops.IsInfinite(value3))
				{
					UpdateCreateIndices(buffer, value3, i, list, -1);
					UpdateCreateIndices(buffer, value3, i, list2, 1);
				}
			}
			ExtremeSamplesTrait extremeSamplesTrait = new ExtremeSamplesTrait(scope, list, list2);
			return new Trait[1] { extremeSamplesTrait };
		}

		public Trait Aggregate(Buffer<TData> buffer, Trait[] traits)
		{
			int num = int.MaxValue;
			int num2 = int.MinValue;
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			for (int i = 0; i < traits.Length; i++)
			{
				ExtremeSamplesTrait extremeSamplesTrait = (ExtremeSamplesTrait)traits[i];
				TraitScope scope = extremeSamplesTrait.Scope;
				int value = scope.StartIndex.Value;
				if (value < num)
				{
					num = value;
				}
				int value2 = scope.EndIndex.Value;
				if (value2 > num2)
				{
					num2 = value2;
				}
				UpdateAggregateIndices(buffer, list, extremeSamplesTrait.MinimumIndices, -1);
				UpdateAggregateIndices(buffer, list2, extremeSamplesTrait.MaximumIndices, 1);
			}
			int num3 = 1 + num2 - num;
			if (num3 > 0)
			{
				return new ExtremeSamplesTrait(new TraitScope(num, num3), list, list2);
			}
			return null;
		}

		private static void UpdateCreateIndices(Buffer<TData> buffer, TData value, int index, List<int> indices, int comparisonFactor)
		{
			if (ShouldUpdateIndices(buffer, value, indices, comparisonFactor))
			{
				indices.Add(index);
			}
		}

		private static void UpdateAggregateIndices(Buffer<TData> buffer, List<int> indices, IEnumerable<int> traitIndices, int comparisonFactor)
		{
			using IEnumerator<int> enumerator = traitIndices.GetEnumerator();
			if (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				TData value = buffer[current];
				if (ShouldUpdateIndices(buffer, value, indices, comparisonFactor))
				{
					indices.AddRange(traitIndices);
				}
			}
		}

		private static bool ShouldUpdateIndices(Buffer<TData> buffer, TData value, List<int> indices, int comparisonFactor)
		{
			if (indices.Count == 0)
			{
				return true;
			}
			TData right = buffer[indices[0]];
			int num = _ops.Compare(value, right);
			if (num * comparisonFactor >= 0)
			{
				if (num != 0)
				{
					indices.Clear();
				}
				return true;
			}
			return false;
		}
	}

	private static readonly IGenericMaker<Func<object>> _createFactory = GenericMemberUtility.CreateTypeMaker<object>(new Type[1] { typeof(Factory<, >) });

	public override Type TraitType => typeof(ExtremeSamplesTrait);

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}

	protected override IEnumerable<Trait> CreateCore<TData>(Buffer<TData> buffer, TraitScope scope, IList<int> invalidSamples)
	{
		Func<object> func = _createFactory.Make(typeof(TData));
		if (func == null)
		{
			return Enumerable.Empty<Trait>();
		}
		IFactory<TData> factory = func().AssertType<IFactory<TData>>(new string[0]);
		return factory.Create(buffer, scope, invalidSamples);
	}

	protected override Trait AggregateCore<TData>(Buffer<TData> buffer, Trait[] traits)
	{
		Func<object> func = _createFactory.Make(typeof(TData));
		if (func == null)
		{
			return null;
		}
		IFactory<TData> factory = func().AssertType<IFactory<TData>>(new string[0]);
		return factory.Aggregate(buffer, traits);
	}
}
