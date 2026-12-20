using System;
using System.Collections.Generic;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public sealed class TraitQueryOptions
{
	private Type _privateBackingFieldForProperty_TraitType;

	private TraitScope _privateBackingFieldForProperty_Scope;

	private ScopeComparison _privateBackingFieldForProperty_ScopeComparison;

	public Type TraitType
	{
		get
		{
			return _privateBackingFieldForProperty_TraitType;
		}
		set
		{
			value.GuardParam("value").NotNull().Satisfies(typeof(Trait).IsAssignableFrom(value), "Type must derive from Trait base class.", new object[0]);
			if (!EqualityComparer<Type>.Default.Equals(_privateBackingFieldForProperty_TraitType, value))
			{
				_privateBackingFieldForProperty_TraitType = value;
			}
		}
	}

	public TraitScope Scope
	{
		get
		{
			return _privateBackingFieldForProperty_Scope;
		}
		set
		{
			if (!EqualityComparer<TraitScope>.Default.Equals(_privateBackingFieldForProperty_Scope, value))
			{
				_privateBackingFieldForProperty_Scope = value;
			}
		}
	}

	public ScopeComparison ScopeComparison
	{
		get
		{
			return _privateBackingFieldForProperty_ScopeComparison;
		}
		set
		{
			value.GuardParam("value").EnumIsDefined();
			if (!EqualityComparer<ScopeComparison>.Default.Equals(_privateBackingFieldForProperty_ScopeComparison, value))
			{
				_privateBackingFieldForProperty_ScopeComparison = value;
			}
		}
	}

	public bool CreateMissingTraits { get; set; }

	public TraitQueryOptions()
	{
		_privateBackingFieldForProperty_TraitType = typeof(Trait);
		_privateBackingFieldForProperty_Scope = TraitScope.StreamScope;
		_privateBackingFieldForProperty_ScopeComparison = ScopeComparison.Contains;
	}

	public static TraitQueryOptions FindTrait<TTrait>(TraitScope scope) where TTrait : Trait
	{
		TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
		traitQueryOptions.TraitType = typeof(TTrait);
		traitQueryOptions.Scope = scope;
		traitQueryOptions.ScopeComparison = ScopeComparison.Equals;
		return traitQueryOptions;
	}

	public static TraitQueryOptions FindTraits<TTrait>(TraitScope scope) where TTrait : Trait
	{
		TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
		traitQueryOptions.TraitType = typeof(TTrait);
		traitQueryOptions.Scope = scope;
		traitQueryOptions.ScopeComparison = ScopeComparison.Contains;
		return traitQueryOptions;
	}

	public static TraitQueryOptions CreateTrait<TTrait>() where TTrait : Trait
	{
		TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
		traitQueryOptions.TraitType = typeof(TTrait);
		traitQueryOptions.Scope = TraitScope.BufferScope;
		traitQueryOptions.ScopeComparison = ScopeComparison.Equals;
		traitQueryOptions.CreateMissingTraits = true;
		return traitQueryOptions;
	}

	public override string ToString()
	{
		string format = "Find{0} {1}s {2} {3}";
		string text = (CreateMissingTraits ? " or create" : "");
		string text2 = (((object)TraitType == typeof(Trait)) ? "all trait" : TraitType.GetDisplayName());
		string text3 = ScopeComparison switch
		{
			ScopeComparison.Overlaps => "overlapping", 
			ScopeComparison.Contains => "under", 
			ScopeComparison.ContainedBy => "containing", 
			_ => "at", 
		};
		return format.FormatWithCurrentCulture(text, text2, text3, Scope);
	}
}
