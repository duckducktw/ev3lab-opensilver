using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

[DebuggerTypeProxy(typeof(CollectionDebugView))]
public abstract class TraitSet
{
	private readonly object LockObject = new object();

	internal TraitSet()
	{
	}

	internal static TraitSet Create<TData>(Buffer<TData> buffer, IEnumerable<Trait> traits)
	{
		TraitSet<TData> traitSet = new TraitSet<TData>(buffer);
		foreach (Trait trait in traits)
		{
			traitSet.AddCore(trait);
		}
		return traitSet;
	}

	public bool Add(Trait trait)
	{
		trait.GuardParam("trait").NotNull();
		lock (LockObject)
		{
			return AddCore(trait);
		}
	}

	public bool UnionWith(IEnumerable<Trait> traits)
	{
		Trait[] array = traits?.ToArray();
		array.GuardParam("traits").NotNull().NoNullElements();
		lock (LockObject)
		{
			bool flag = false;
			Trait[] array2 = array;
			foreach (Trait trait in array2)
			{
				flag |= AddCore(trait);
			}
			return flag;
		}
	}

	protected abstract bool AddCore(Trait trait);

	public bool Contains(Trait trait)
	{
		trait.GuardParam("trait").NotNull();
		TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
		traitQueryOptions.TraitType = trait.GetType();
		traitQueryOptions.Scope = trait.Scope;
		traitQueryOptions.ScopeComparison = ScopeComparison.Equals;
		TraitQueryOptions query = traitQueryOptions;
		IEnumerable<Trait> traits = GetTraits(query);
		return traits.Contains(trait);
	}

	public IEnumerable<Trait> GetTraits(TraitQueryOptions query)
	{
		query.GuardParam("query").NotNull();
		lock (LockObject)
		{
			return GetTraitsCore(query);
		}
	}

	protected abstract IEnumerable<Trait> GetTraitsCore(TraitQueryOptions query);

	public IEnumerable<Trait> GetTraits(TraitScope scope)
	{
		TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
		traitQueryOptions.Scope = scope;
		traitQueryOptions.ScopeComparison = ScopeComparison.Equals;
		TraitQueryOptions query = traitQueryOptions;
		return GetTraits(query);
	}

	public IEnumerable<TTrait> GetTraits<TTrait>() where TTrait : Trait
	{
		TraitQueryOptions query = TraitQueryOptions.FindTraits<TTrait>(TraitScope.StreamScope);
		return GetTraits(query).Cast<TTrait>();
	}

	public IEnumerable<TTrait> GetTraits<TTrait>(TraitScope scope) where TTrait : Trait
	{
		TraitQueryOptions query = TraitQueryOptions.FindTrait<TTrait>(scope);
		return GetTraits(query).Cast<TTrait>();
	}

	public IEnumerable<Trait> Slice(TraitScope scope)
	{
		int offset = -scope.StartIndex.GetValueOrDefault();
		return Slice(scope, offset, preserveGlobalTraits: true, null);
	}

	public IEnumerable<Trait> Slice(TraitScope scope, int offset, bool preserveGlobalTraits)
	{
		return Slice(scope, offset, preserveGlobalTraits, null);
	}

	public IEnumerable<Trait> Slice(TraitScope scope, int offset, bool preserveGlobalTraits, Func<Trait, Trait> traitFilter)
	{
		scope.GuardParam("scope").IsRangeScope();
		IEnumerable<Trait> enumerable;
		lock (LockObject)
		{
			enumerable = SliceCore(scope, offset, preserveGlobalTraits);
		}
		if (traitFilter != null)
		{
			enumerable = enumerable.Select(traitFilter).WhereNotNull();
		}
		return enumerable;
	}

	protected abstract IEnumerable<Trait> SliceCore(TraitScope scope, int offset, bool preserveGlobalTraits);

	internal TraitSet AssociateWithBuffer<TData>(Buffer<TData> buffer)
	{
		return AssociateWithBufferCore(buffer);
	}

	protected abstract TraitSet AssociateWithBufferCore<TData>(Buffer<TData> buffer);
}
