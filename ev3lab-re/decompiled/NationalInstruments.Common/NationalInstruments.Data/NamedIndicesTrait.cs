using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public sealed class NamedIndicesTrait : IndicesTrait
{
	public const string InvalidSamples = "Invalid Samples";

	public const string JoinLocations = "Join Locations";

	public const string RemoveLocations = "Remove Locations";

	private readonly string _name;

	private readonly int[] _indices;

	private readonly int _hash;

	public string Name => _name;

	public IEnumerable<int> Indices => IndicesTrait.GetIndices(Scope, _indices);

	public NamedIndicesTrait(TraitScope scope, string name, IEnumerable<int> indices)
		: base(scope)
	{
		name.GuardParam("name").NotNull().NotEmpty();
		_name = name;
		_indices = IndicesTrait.ValidateIndices(scope, "indices", indices);
		_hash = StringComparer.OrdinalIgnoreCase.GetHashCode(_name);
		IndicesTrait.UpdateHashCode(_indices, ref _hash);
	}

	public override string ToString()
	{
		int num = (object.ReferenceEquals(_indices, IndicesTrait.AllIndicesInScope) ? Scope.Length.Value : _indices.Length);
		return "{0} {1}: {2}".FormatWithCurrentCulture(Scope, _name, num);
	}

	public static IList<int> GetAllIndices(TraitSet traits, string name)
	{
		traits.GuardParam("traits").NotNull();
		TraitQueryOptions query = TraitQueryOptions.FindTraits<NamedIndicesTrait>(TraitScope.BufferScope);
		return GetAllIndicesCore(traits.GetTraits(query), name);
	}

	public static IList<int> GetAllIndices(IEnumerable<Trait> traits, string name)
	{
		traits.GuardParam("traits").NotNull();
		return GetAllIndicesCore(traits.Where((Trait t) => t is NamedIndicesTrait), name);
	}

	private static IList<int> GetAllIndicesCore(IEnumerable<Trait> namedIndicesTraits, string name)
	{
		name.GuardParam("name").NotNull().NotEmpty();
		List<int> list = new List<int>();
		foreach (NamedIndicesTrait namedIndicesTrait in namedIndicesTraits)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals(name, namedIndicesTrait.Name))
			{
				continue;
			}
			foreach (int index in namedIndicesTrait.Indices)
			{
				IndicesTrait.UpdateSortedIndices(list, index);
			}
		}
		return list;
	}

	protected override bool LocalEquals(Trait other)
	{
		NamedIndicesTrait namedIndicesTrait = other.AssertType<NamedIndicesTrait>(new string[0]);
		if (StringComparer.OrdinalIgnoreCase.Equals(_name, namedIndicesTrait._name))
		{
			int hash = _hash;
			if (hash.Equals(namedIndicesTrait._hash))
			{
				return Enumerable.SequenceEqual(_indices, namedIndicesTrait._indices);
			}
		}
		return false;
	}

	protected override int GetLocalHashCode()
	{
		return _hash;
	}

	protected override bool HasSameLocalStructure(Trait other)
	{
		NamedIndicesTrait namedIndicesTrait = other.AssertType<NamedIndicesTrait>(new string[0]);
		if (base.HasSameLocalStructure(other))
		{
			return StringComparer.OrdinalIgnoreCase.Equals(_name, namedIndicesTrait._name);
		}
		return false;
	}

	protected override Trait SliceCore(TraitScope newScope, int offset)
	{
		int[] indices = _indices;
		if (!IndicesTrait.RetargetIndices(ref indices, newScope, offset))
		{
			return null;
		}
		return new NamedIndicesTrait(newScope, _name, indices);
	}
}
