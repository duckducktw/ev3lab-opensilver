using System;
using System.Collections.Generic;
using NationalInstruments.Data.Primitives;

namespace NationalInstruments.Data.Internal;

internal class Aggregator
{
	private List<Trait> _aggregateTraits;

	private Trait _composedTrait;

	private AggregatorNodeCollection _nodes;

	private TraitFactory _traitFactory;

	private bool AreNodesDirty { get; set; }

	public Trait ComposedTrait => _composedTrait;

	public AggregatorNodeCollection Nodes => _nodes;

	public Aggregator(AggregatorNodeCollection nodes, TraitFactory traitFactory)
	{
		_nodes = nodes;
		_aggregateTraits = new List<Trait>();
		_traitFactory = traitFactory;
	}

	public bool Aggregate<TData>(Buffer<TData> buffer, TraitQueryOptions queryOptions, NodeRange nodeRange)
	{
		AggregateFirstNode(buffer, nodeRange.Start, queryOptions);
		AggregateMiddleNodes(buffer, nodeRange, queryOptions);
		AggregateLastNode(buffer, nodeRange, queryOptions);
		ComposeTraits(buffer);
		return AreNodesDirty;
	}

	private void AggregateFirstNode<TData>(Buffer<TData> buffer, int nodeIndex, TraitQueryOptions queryOptions)
	{
		AggregatorNodeBase aggregatorNodeBase = _nodes[nodeIndex];
		int startIndex = Math.Max(queryOptions.Scope.StartIndex.Value, aggregatorNodeBase.StartIndex);
		int endIndex = Math.Min(queryOptions.Scope.EndIndex ?? buffer.Size, aggregatorNodeBase.EndIndex);
		IEnumerable<Trait> collection = AggregateNode(buffer, aggregatorNodeBase, nodeIndex, startIndex, endIndex, queryOptions);
		_aggregateTraits.AddRange(collection);
	}

	private void AggregateMiddleNodes<TData>(Buffer<TData> buffer, NodeRange nodeRange, TraitQueryOptions queryOptions)
	{
		for (int i = nodeRange.Start + 1; i < nodeRange.End; i++)
		{
			AggregatorNodeBase aggregatorNodeBase = _nodes[i];
			IEnumerable<Trait> collection = AggregateNode(buffer, aggregatorNodeBase, i, aggregatorNodeBase.StartIndex, aggregatorNodeBase.EndIndex, queryOptions);
			_aggregateTraits.AddRange(collection);
		}
	}

	private void AggregateLastNode<TData>(Buffer<TData> buffer, NodeRange nodeRange, TraitQueryOptions queryOptions)
	{
		if (nodeRange.Start != nodeRange.End)
		{
			AggregatorNodeBase aggregatorNodeBase = _nodes[nodeRange.End];
			int startIndex = aggregatorNodeBase.StartIndex;
			int endIndex = Math.Min(queryOptions.Scope.EndIndex ?? buffer.Size, aggregatorNodeBase.EndIndex);
			IEnumerable<Trait> collection = AggregateNode(buffer, aggregatorNodeBase, nodeRange.End, startIndex, endIndex, queryOptions);
			_aggregateTraits.AddRange(collection);
		}
	}

	private IEnumerable<Trait> AggregateNode<TData>(Buffer<TData> buffer, AggregatorNodeBase node, int nodeIndex, int startIndex, int endIndex, TraitQueryOptions options)
	{
		TraitQueryOptions nodeOptions = GetNodeOptions(startIndex, endIndex, options);
		AggregatorNodeBase aggregatorNodeBase = node.Query(buffer, nodeOptions, out var traits);
		if (aggregatorNodeBase != null)
		{
			UpdateNode(nodeIndex, aggregatorNodeBase);
		}
		return traits;
	}

	private void ComposeTraits<TData>(Buffer<TData> buffer)
	{
		Trait composedTrait = _traitFactory.Aggregate(buffer, _aggregateTraits);
		_composedTrait = composedTrait;
	}

	private TraitQueryOptions GetNodeOptions(int startIndex, int endIndex, TraitQueryOptions originalQueryOptions)
	{
		TraitScope scope = new TraitScope(startIndex, endIndex - startIndex + 1);
		TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
		traitQueryOptions.CreateMissingTraits = true;
		traitQueryOptions.Scope = scope;
		traitQueryOptions.ScopeComparison = ScopeComparison.Equals;
		traitQueryOptions.TraitType = originalQueryOptions.TraitType;
		return traitQueryOptions;
	}

	private void UpdateNode(int index, AggregatorNodeBase newNode)
	{
		if (!AreNodesDirty)
		{
			_nodes = _nodes.Clone();
			AreNodesDirty = true;
		}
		_nodes.Set(index, newNode);
	}
}
