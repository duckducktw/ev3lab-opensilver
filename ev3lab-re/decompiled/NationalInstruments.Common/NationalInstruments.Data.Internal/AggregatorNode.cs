using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal class AggregatorNode : AggregatorNodeBase
{
	internal class TestBackdoor
	{
		private AggregatorNode _owner;

		public TestBackdoor(AggregatorNode owner)
		{
			_owner = owner;
		}

		public AggregatorNodeBase[] GetChildNodes()
		{
			return _owner._childNodes.ToArray();
		}

		public Trait[] GetCachedTraits()
		{
			return _owner._cachedTraits.ToArray();
		}
	}

	private readonly int _childNodeSize;

	private readonly AggregatorNodeCollection _childNodes;

	private readonly TraitCollection _cachedTraits;

	public AggregatorNode(int startIndex, int endIndex, int nodeCount)
		: this(startIndex, endIndex, nodeCount, new AggregatorNodeCollection(nodeCount), new TraitCollection())
	{
	}

	protected AggregatorNode(int startIndex, int endIndex, int nodeCount, AggregatorNodeCollection childNodes, TraitCollection cachedTraits)
		: base(startIndex, endIndex, nodeCount)
	{
		_childNodes = childNodes;
		_cachedTraits = cachedTraits;
		int num = endIndex - startIndex + 1;
		_childNodeSize = num / nodeCount;
	}

	public override AggregatorNodeBase AddTrait(Trait trait)
	{
		if (!_cachedTraits.CanAdd(trait))
		{
			return null;
		}
		NodeRange nodeRange = GetNodeRange(trait.Scope);
		if (nodeRange.Start == nodeRange.End)
		{
			AggregatorNodeBase aggregatorNodeBase = _childNodes[nodeRange.Start] ?? CreateChildNode(nodeRange.Start);
			aggregatorNodeBase = aggregatorNodeBase.AddTrait(trait);
			if (aggregatorNodeBase != null)
			{
				AggregatorNodeCollection aggregatorNodeCollection = _childNodes.Clone();
				aggregatorNodeCollection.Set(nodeRange.Start, aggregatorNodeBase);
				return new AggregatorNode(StartIndex, EndIndex, ChildCount, aggregatorNodeCollection, _cachedTraits);
			}
			return null;
		}
		TraitCollection traitCollection = _cachedTraits.Add(trait);
		if (traitCollection != null)
		{
			return new AggregatorNode(StartIndex, EndIndex, ChildCount, _childNodes, traitCollection);
		}
		return null;
	}

	public override AggregatorNodeBase Query<TData>(Buffer<TData> buffer, TraitQueryOptions queryOptions, out IEnumerable<Trait> traits)
	{
		IEnumerable<Trait> enumerable = _cachedTraits.Query(queryOptions);
		for (int i = 0; i < _childNodes.Count; i++)
		{
			AggregatorNodeBase aggregatorNodeBase = _childNodes[i];
			if (aggregatorNodeBase != null)
			{
				aggregatorNodeBase.Query(buffer, queryOptions, out var traits2);
				enumerable = enumerable.Concat(traits2);
			}
		}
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

	private NodeRange GetNodeRange(TraitScope scope)
	{
		int value = scope.StartIndex.Value;
		int value2 = scope.EndIndex.Value;
		int val = (value - StartIndex) / _childNodeSize;
		int val2 = (value2 - StartIndex) / _childNodeSize;
		int val3 = ChildCount - 1;
		val = Math.Min(val3, val);
		val2 = Math.Min(val3, val2);
		return new NodeRange(val, val2);
	}

	private AggregatorNodeCollection EnsureNodesExist(NodeRange nodeRange)
	{
		List<int> list = new List<int>(ChildCount);
		for (int i = nodeRange.Start; i <= nodeRange.End; i++)
		{
			if (_childNodes[i] == null)
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		AggregatorNodeCollection aggregatorNodeCollection = _childNodes.Clone();
		foreach (int item in list)
		{
			aggregatorNodeCollection.Set(item, CreateChildNode(item));
		}
		return aggregatorNodeCollection;
	}

	private void GetChildNodeIndices(int nodeIndex, out int startIndex, out int endIndex)
	{
		startIndex = StartIndex + nodeIndex * _childNodeSize;
		if (nodeIndex != _childNodes.Count - 1)
		{
			endIndex = startIndex + _childNodeSize - 1;
		}
		else
		{
			endIndex = EndIndex;
		}
	}

	private AggregatorNodeBase CreateChildNode(int nodeIndex)
	{
		int startIndex = 0;
		int endIndex = 0;
		GetChildNodeIndices(nodeIndex, out startIndex, out endIndex);
		return AggregatorNodeFactory.CreateNode(startIndex, endIndex, ChildCount);
	}

	private AggregatorNodeBase QueryWithCreation<TData>(Buffer<TData> buffer, TraitQueryOptions queryOptions, out IEnumerable<Trait> traits)
	{
		Type traitType = queryOptions.TraitType;
		TraitScope scope = (queryOptions.Scope.IsBufferScope ? new TraitScope(0, buffer.Size) : queryOptions.Scope);
		TraitFactory factory = TraitFactory.GetFactory(traitType);
		if (factory == null)
		{
			traits = Enumerable.Empty<Trait>();
			return null;
		}
		NodeRange nodeRange = GetNodeRange(scope);
		AggregatorNodeCollection aggregatorNodeCollection = EnsureNodesExist(nodeRange);
		bool flag = aggregatorNodeCollection != null;
		aggregatorNodeCollection = aggregatorNodeCollection ?? _childNodes;
		Aggregator aggregator = new Aggregator(aggregatorNodeCollection, factory);
		flag |= aggregator.Aggregate(buffer, queryOptions, nodeRange);
		Trait composedTrait = aggregator.ComposedTrait;
		TraitCollection traitCollection = null;
		int? startIndex = composedTrait.Scope.StartIndex;
		int startIndex2 = StartIndex;
		if (startIndex.GetValueOrDefault() == startIndex2 && startIndex.HasValue && composedTrait.Scope.EndIndex == EndIndex)
		{
			traitCollection = _cachedTraits.Add(composedTrait);
			flag |= traitCollection != null;
		}
		traits = composedTrait.MakeEnumerable();
		if (flag)
		{
			traitCollection = traitCollection ?? _cachedTraits;
			AggregatorNodeCollection nodes = aggregator.Nodes;
			return new AggregatorNode(StartIndex, EndIndex, ChildCount, nodes, traitCollection);
		}
		return null;
	}

	[Conditional("DEBUG")]
	private void DebugValidateScope(TraitScope otherScope)
	{
		int length = EndIndex - StartIndex + 1;
		new TraitScope(StartIndex, length);
	}

	internal TestBackdoor GetTestBackdoor()
	{
		return new TestBackdoor(this);
	}
}
