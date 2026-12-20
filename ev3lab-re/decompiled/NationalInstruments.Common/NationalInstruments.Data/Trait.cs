using System;
using System.Collections.Generic;
using System.ComponentModel;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public abstract class Trait : IEquatable<Trait>
{
	private readonly TraitScope _privateBackingFieldForProperty_Scope;

	public TraitScope Scope => _privateBackingFieldForProperty_Scope;

	public override string ToString()
	{
		return "{0} {1}".FormatWithCurrentCulture(Scope, GetType().GetDisplayName());
	}

	public Trait Slice(TraitScope scope, int offset, bool preserveGlobalTraits)
	{
		scope.GuardParam("scope").IsRangeScope();
		TraitScope traitScope = TraitScope.Intersect(Scope, scope);
		if (!Scope.Overlaps(scope))
		{
			return null;
		}
		if ((offset == 0 && Scope == traitScope) || (preserveGlobalTraits && !Scope.Length.HasValue))
		{
			return this;
		}
		TraitScope newScope = new TraitScope(traitScope.StartIndex.Value + offset, traitScope.Length.Value);
		return SliceCore(newScope, offset);
	}

	protected abstract Trait SliceCore(TraitScope newScope, int offset);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public bool HasSameStructure(Trait other)
	{
		bool includeScope = true;
		return HasSameStructure(other, includeScope);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public bool HasSameStructure(Trait other, bool includeScope)
	{
		if (!object.ReferenceEquals(other, null) && GetType().Equals(other.GetType()) && (!includeScope || HasSameScopeStructure(Scope, other.Scope)))
		{
			return HasSameLocalStructure(other);
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	protected virtual bool HasSameLocalStructure(Trait other)
	{
		return true;
	}

	protected abstract bool LocalEquals(Trait other);

	protected abstract int GetLocalHashCode();

	private bool EqualsCore(Trait other)
	{
		return LocalEquals(other);
	}

	private int GetHashCodeCore()
	{
		return GetLocalHashCode();
	}

	private static bool HasSameScopeStructure(TraitScope left, TraitScope right)
	{
		if (left.Equals(right))
		{
			return true;
		}
		if (!left.Length.HasValue)
		{
			return !right.Length.HasValue;
		}
		return false;
	}

	protected Trait(TraitScope scope)
	{
		_privateBackingFieldForProperty_Scope = scope;
	}

	public bool Equals(Trait other)
	{
		if (!object.ReferenceEquals(other, null) && (object)GetType() == other.GetType() && EqualityComparer<TraitScope>.Default.Equals(Scope, other.Scope))
		{
			return EqualsCore(other);
		}
		return false;
	}

	public static bool operator ==(Trait left, Trait right)
	{
		return EqualityComparer<Trait>.Default.Equals(left, right);
	}

	public static bool operator !=(Trait left, Trait right)
	{
		return !EqualityComparer<Trait>.Default.Equals(left, right);
	}

	public sealed override bool Equals(object obj)
	{
		return Equals(obj as Trait);
	}

	public sealed override int GetHashCode()
	{
		int hashCode = EqualityComparer<TraitScope>.Default.GetHashCode(Scope);
		return ((hashCode << 5) + hashCode) ^ GetHashCodeCore();
	}
}
