using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

[DebuggerTypeProxy(typeof(CollectionDebugView))]
public sealed class TraitSetBuilder : ICollection<Trait>, IEnumerable<Trait>, IEnumerable
{
	private readonly List<Trait> _traits;

	public int Count => _traits.Count;

	bool ICollection<Trait>.IsReadOnly => false;

	public TraitSetBuilder()
	{
		_traits = new List<Trait>();
	}

	public TraitSetBuilder(IEnumerable<Trait> traits)
		: this()
	{
		AddRange(traits);
	}

	public TraitSetBuilder(TraitSet traits)
	{
		traits.GuardParam("traits").NotNull();
		_traits = new List<Trait>(traits.GetTraits<Trait>());
	}

	public bool Contains(Trait trait)
	{
		return _traits.Contains(trait);
	}

	public void Add(Trait trait)
	{
		trait.GuardParam("trait").NotNull();
		int num = _traits.IndexOf(trait.HasSameStructure);
		if (num < 0)
		{
			_traits.Add(trait);
		}
		else
		{
			_traits[num] = trait;
		}
	}

	public void AddRange(IEnumerable<Trait> traits)
	{
		Trait[] array = traits?.ToArray();
		array.GuardParam("traits").NotNull().NoNullElements();
		array.ForEach(Add);
	}

	public bool Remove(Trait trait)
	{
		trait.GuardParam("trait").NotNull();
		return _traits.Remove(trait);
	}

	public void Clear()
	{
		_traits.Clear();
	}

	public void CopyTo(Trait[] array, int arrayIndex)
	{
		_traits.CopyTo(array, arrayIndex);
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
