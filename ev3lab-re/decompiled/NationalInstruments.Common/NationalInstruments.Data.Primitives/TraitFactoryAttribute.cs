using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class TraitFactoryAttribute : Attribute
{
	private readonly Type _traitFactoryType;

	public Type TraitFactoryType => _traitFactoryType;

	public TraitFactoryAttribute(Type traitFactoryType)
	{
		_traitFactoryType = traitFactoryType;
	}

	public override string ToString()
	{
		return "{0}: TraitFactoryType={1}".FormatWithCurrentCulture(GetType().GetDisplayName(), TraitFactoryType.GetDisplayName());
	}
}
