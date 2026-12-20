using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.Data.Internal;

internal class TraitAggregator
{
	internal class TestBackdoor
	{
		private TraitAggregator _owner;

		public TestBackdoor(TraitAggregator owner)
		{
			_owner = owner;
		}

		public Trait[] GetCachedTraits()
		{
			return _owner._globalTraits.ToArray();
		}

		public void InjectRoot(AggregatorNodeBase rootNode)
		{
			_owner._rootNode = rootNode;
		}
	}

	private const int ChildNodeCount = 16;

	private readonly TraitCollection _globalTraits;

	private AggregatorNodeBase _rootNode;

	public TraitAggregator()
		: this(new TraitCollection(), null)
	{
	}

	internal TraitAggregator(TraitCollection globalTraits, AggregatorNodeBase root)
	{
		_globalTraits = globalTraits;
		_rootNode = root;
	}

	public virtual TraitAggregator AddTrait<TData>(Buffer<TData> buffer, Trait trait)
	{
		if (trait.Scope == TraitScope.BufferScope || trait.Scope == TraitScope.StreamScope)
		{
			return AddGlobalTrait(trait);
		}
		return AddTraitToTree(buffer, trait);
	}

	public virtual TraitAggregator Query<TData>(Buffer<TData> buffer, TraitQueryOptions options, out IEnumerable<Trait> traits)
	{
		IEnumerable<Trait> first = QueryGlobalTraits(options);
		TraitAggregator traitAggregator = QueryAggregator(buffer, options, out var traits2);
		traits = first.Concat(traits2);
		if (traitAggregator != null)
		{
			return traitAggregator;
		}
		return null;
	}

	private TraitAggregator AddGlobalTrait(Trait trait)
	{
		TraitCollection traitCollection = _globalTraits.Add(trait);
		if (traitCollection != null)
		{
			return new TraitAggregator(traitCollection, _rootNode);
		}
		return null;
	}

	private TraitAggregator AddTraitToTree<TData>(Buffer<TData> buffer, Trait trait)
	{
		AggregatorNodeBase rootNode = GetRootNode(buffer);
		AggregatorNodeBase aggregatorNodeBase = rootNode.AddTrait(trait);
		if (aggregatorNodeBase != null)
		{
			return new TraitAggregator(_globalTraits, aggregatorNodeBase);
		}
		return null;
	}

	private AggregatorNodeBase GetRootNode<TData>(Buffer<TData> buffer)
	{
		if (_rootNode == null)
		{
			int endIndex = ((buffer.Size != 0) ? (buffer.Size - 1) : 0);
			_rootNode = AggregatorNodeFactory.CreateNode(0, endIndex, 16);
		}
		return _rootNode;
	}

	private IEnumerable<Trait> QueryGlobalTraits(TraitQueryOptions queryOptions)
	{
		return _globalTraits.Query(queryOptions);
	}

	private TraitAggregator QueryAggregator<TData>(Buffer<TData> buffer, TraitQueryOptions queryOptions, out IEnumerable<Trait> traits)
	{
		AggregatorNodeBase rootNode = GetRootNode(buffer);
		rootNode = rootNode.Query(buffer, queryOptions, out traits);
		if (rootNode != null)
		{
			return new TraitAggregator(_globalTraits, rootNode);
		}
		return null;
	}

	internal TestBackdoor GetTestBackdoor()
	{
		return new TestBackdoor(this);
	}
}
