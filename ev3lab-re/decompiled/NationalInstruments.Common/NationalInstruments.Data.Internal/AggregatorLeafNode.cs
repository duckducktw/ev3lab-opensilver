using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal class AggregatorLeafNode : AggregatorNodeBase
{
	internal class TestBackdoor
	{
		private AggregatorLeafNode _owner;

		public TestBackdoor(AggregatorLeafNode owner)
		{
			_owner = owner;
		}

		public Trait[] GetStoredTraits()
		{
			return _owner._traitList.ToArray();
		}
	}

	private TraitCollection _traitList;

	private readonly int _length;

	public AggregatorLeafNode(int startIndex, int endIndex, int childCount)
		: base(startIndex, endIndex, childCount)
	{
		_traitList = new TraitCollection();
		_length = endIndex - startIndex + 1;
	}

	public override AggregatorNodeBase AddTrait(Trait trait)
	{
		TraitCollection traitCollection = _traitList.Add(trait);
		if (traitCollection != null)
		{
			return CloneWithNewTraits(traitCollection);
		}
		return null;
	}

	public override AggregatorNodeBase Query<TData>(Buffer<TData> buffer, TraitQueryOptions queryOptions, out IEnumerable<Trait> traits)
	{
		IEnumerable<Trait> enumerable = _traitList.Query(queryOptions);
		if (!enumerable.IsEmpty())
		{
			traits = enumerable;
			return null;
		}
		if (queryOptions.CreateMissingTraits && (object)queryOptions.TraitType != null)
		{
			return QueryWithCreation(buffer, queryOptions, out traits);
		}
		traits = Enumerable.Empty<Trait>();
		return null;
	}

	private AggregatorLeafNode CloneWithNewTraits(TraitCollection newTraits)
	{
		AggregatorLeafNode aggregatorLeafNode = new AggregatorLeafNode(StartIndex, EndIndex, ChildCount);
		aggregatorLeafNode._traitList = newTraits;
		return aggregatorLeafNode;
	}

	private TraitFactory GetTraitFactory(Type traitType)
	{
		return TraitFactory.GetFactory(traitType);
	}

	private AggregatorNodeBase QueryWithCreation<TData>(Buffer<TData> buffer, TraitQueryOptions options, out IEnumerable<Trait> traits)
	{
		Type traitType = options.TraitType;
		TraitFactory traitFactory = GetTraitFactory(traitType);
		if (traitFactory != null)
		{
			IList<int> allIndices = NamedIndicesTrait.GetAllIndices(buffer.Traits, "Invalid Samples");
			IEnumerable<Trait> enumerable = traitFactory.Create(buffer, options.Scope, allIndices);
			TraitScope myScope = default;
			ref TraitScope reference = ref myScope;
			reference = new TraitScope(StartIndex, _length);
			Trait trait = enumerable.Where((Trait t) => t.Scope == myScope).FirstOrDefault();
			if (trait != null)
			{
				traits = enumerable;
				TraitCollection traitCollection = _traitList.Add(trait);
				if (traitCollection != null)
				{
					return CloneWithNewTraits(traitCollection);
				}
				return null;
			}
			traits = enumerable;
			return null;
		}
		traits = Enumerable.Empty<Trait>();
		return null;
	}

	internal TestBackdoor GetTestBackdoor()
	{
		return new TestBackdoor(this);
	}
}
