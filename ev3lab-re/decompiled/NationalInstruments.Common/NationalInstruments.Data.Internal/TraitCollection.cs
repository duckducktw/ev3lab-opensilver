using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.Data.Internal;

internal class TraitCollection : IEnumerable<Trait>, IEnumerable
{
	private readonly List<Trait> _traits;

	public int Count => _traits.Count;

	public Trait this[int index] => _traits[index];

	internal TraitCollection()
		: this(new List<Trait>())
	{
	}

	private TraitCollection(List<Trait> traits)
	{
		_traits = traits;
	}

	public TraitCollection Add(Trait trait)
	{
		if (!CanAdd(trait))
		{
			return null;
		}
		List<Trait> list = new List<Trait>(_traits);
		list.Add(trait);
		List<Trait> traits = list;
		return new TraitCollection(traits);
	}

	public bool CanAdd(Trait trait)
	{
		return !_traits.Any(trait.HasSameStructure);
	}

	public IEnumerable<Trait> Query(TraitQueryOptions query)
	{
		foreach (Trait trait in _traits)
		{
			if (query.TraitType.IsAssignableFrom(trait.GetType()) && TraitScope.Compare(query.Scope, trait.Scope, query.ScopeComparison))
			{
				yield return trait;
			}
		}
	}

	public IEnumerator<Trait> GetEnumerator()
	{
		return _traits.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
