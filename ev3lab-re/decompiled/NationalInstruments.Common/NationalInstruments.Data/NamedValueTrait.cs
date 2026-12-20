using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public sealed class NamedValueTrait : Trait
{
	public const string Interval = "Interval";

	public const string Stride = "Stride";

	private readonly string _name;

	private readonly object _value;

	public string Name => _name;

	public object Value => _value;

	public NamedValueTrait(string name, object value)
		: this(TraitScope.BufferScope, name, value)
	{
	}

	public NamedValueTrait(TraitScope scope, string name, object value)
		: base(scope)
	{
		name.GuardParam("name").NotNull().NotEmpty();
		value.GuardParam("value").NotNull();
		if (!scope.IsBufferScope)
		{
			scope.GuardParam("scope").NotEmpty().IsRangeScope();
		}
		_name = name;
		_value = value;
	}

	public override string ToString()
	{
		return "{0} {1}={2}".FormatWithCurrentCulture(Scope, _name, _value);
	}

	public static NamedValueTrait GetNamedTrait(TraitSet traits, TraitScope scope, string name)
	{
		traits.GuardParam("traits").NotNull();
		name.GuardParam("name").NotNull().NotEmpty();
		foreach (NamedValueTrait trait in traits.GetTraits<NamedValueTrait>(scope))
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(name, trait._name))
			{
				return trait;
			}
		}
		return null;
	}

	public static IEnumerable<NamedValueTrait> GetNamedTraits(TraitSet traits, string name)
	{
		traits.GuardParam("traits").NotNull();
		name.GuardParam("name").NotNull().NotEmpty();
		return from t in traits.GetTraits<NamedValueTrait>()
			where StringComparer.OrdinalIgnoreCase.Equals(name, t._name)
			select t;
	}

	protected override bool LocalEquals(Trait other)
	{
		NamedValueTrait namedValueTrait = other.AssertType<NamedValueTrait>(new string[0]);
		if (StringComparer.OrdinalIgnoreCase.Equals(_name, namedValueTrait._name))
		{
			return _value.Equals(namedValueTrait._value);
		}
		return false;
	}

	protected override int GetLocalHashCode()
	{
		int hashCode = StringComparer.OrdinalIgnoreCase.GetHashCode(_name);
		return ((hashCode << 5) + hashCode) ^ _value.GetHashCode();
	}

	protected override bool HasSameLocalStructure(Trait other)
	{
		NamedValueTrait namedValueTrait = other.AssertType<NamedValueTrait>(new string[0]);
		if (base.HasSameLocalStructure(other))
		{
			return StringComparer.OrdinalIgnoreCase.Equals(_name, namedValueTrait._name);
		}
		return false;
	}

	protected override Trait SliceCore(TraitScope newScope, int offset)
	{
		if (!newScope.IsEmptyScope)
		{
			return new NamedValueTrait(newScope, _name, _value);
		}
		return null;
	}
}
