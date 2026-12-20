using System;
using System.Collections.Generic;
using NationalInstruments.Data.Primitives;

namespace NationalInstruments.Data.Internal;

internal class TraitSet<TData> : TraitSet
{
	internal class TestBackdoor
	{
		private TraitSet<TData> _owner;

		public Buffer<TData> Buffer => _owner._buffer;

		public TestBackdoor(TraitSet<TData> owner)
		{
			_owner = owner;
		}
	}

	private Buffer<TData> _buffer;

	private TraitAggregator _traitAggregator;

	public TraitSet(Buffer<TData> buffer)
		: this(buffer, new TraitAggregator())
	{
	}

	internal TraitSet(Buffer<TData> buffer, TraitAggregator traitAggregator)
	{
		_traitAggregator = traitAggregator;
		_buffer = buffer;
	}

	protected override bool AddCore(Trait trait)
	{
		TraitAggregator traitAggregator = _traitAggregator.AddTrait(_buffer, trait);
		if (traitAggregator != null)
		{
			_traitAggregator = traitAggregator;
			return true;
		}
		return false;
	}

	protected override TraitSet AssociateWithBufferCore<TBuffer>(Buffer<TBuffer> buffer)
	{
		if ((object)typeof(TBuffer) != typeof(TData))
		{
			throw new InvalidOperationException("Type mismatch when re-associating a TraitSet.");
		}
		return new TraitSet<TBuffer>(buffer, _traitAggregator);
	}

	protected override IEnumerable<Trait> GetTraitsCore(TraitQueryOptions queryOptions)
	{
		TraitAggregator traitAggregator = _traitAggregator.Query(_buffer, queryOptions, out var traits);
		TraitScope traitScope = new TraitScope(0, _buffer.Size);
		if (queryOptions.Scope.IsBufferScope || queryOptions.Scope.Equals(traitScope))
		{
			TraitScope scope = (queryOptions.Scope.IsBufferScope ? traitScope : TraitScope.BufferScope);
			TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
			traitQueryOptions.TraitType = queryOptions.TraitType;
			traitQueryOptions.Scope = scope;
			traitQueryOptions.ScopeComparison = queryOptions.ScopeComparison;
			traitQueryOptions.CreateMissingTraits = false;
			TraitQueryOptions options = traitQueryOptions;
			TraitAggregator traitAggregator2 = (traitAggregator ?? _traitAggregator).Query(_buffer, options, out var traits2);
			traitAggregator = traitAggregator2 ?? traitAggregator;
			HashSet<Trait> hashSet = new HashSet<Trait>(traits);
			hashSet.UnionWith(traits2);
			traits = hashSet;
		}
		if (traitAggregator != null)
		{
			_traitAggregator = traitAggregator;
		}
		return traits;
	}

	protected override IEnumerable<Trait> SliceCore(TraitScope scope, int offset, bool preserveGlobalTraits)
	{
		List<Trait> list = new List<Trait>();
		foreach (Trait trait2 in GetTraits<Trait>())
		{
			if (TraitFactory.GetFactory(trait2) == null || !(trait2.Scope != scope))
			{
				Trait trait = trait2.Slice(scope, offset, preserveGlobalTraits);
				if (trait != null)
				{
					list.Add(trait);
				}
			}
		}
		return list;
	}

	internal static TestBackdoor GetTestBackdoor(TraitSet<TData> traitSet)
	{
		return new TestBackdoor(traitSet);
	}
}
