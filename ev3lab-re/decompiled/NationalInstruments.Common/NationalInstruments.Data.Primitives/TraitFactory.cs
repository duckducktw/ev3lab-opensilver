using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Internal;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public abstract class TraitFactory
{
	private const string LogCategory = "Trait Factory";

	private static readonly LazyMap<Type, TraitFactory> _factoryCache = new LazyMap<Type, TraitFactory>(CreateFactory);

	public abstract Type TraitType { get; }

	public IEnumerable<Trait> Create<TData>(Buffer<TData> buffer)
	{
		IList<int> invalidSamples = ((buffer == null) ? null : NamedIndicesTrait.GetAllIndices(buffer.Traits, "Invalid Samples"));
		return Create(buffer, TraitScope.BufferScope, invalidSamples);
	}

	public IEnumerable<Trait> Create<TData>(Buffer<TData> buffer, TraitScope scope, IList<int> invalidSamples)
	{
		buffer.GuardParam("buffer").NotNull();
		invalidSamples.GuardParam("invalidSamples").NotNull();
		if (scope.IsBufferScope)
		{
			scope = new TraitScope(0, buffer.Size);
		}
		else
		{
			scope.GuardParam("scope").IsRangeScope();
		}
		return CreateCore(buffer, scope, invalidSamples);
	}

	protected abstract IEnumerable<Trait> CreateCore<T>(Buffer<T> buffer, TraitScope scope, IList<int> invalidSamples);

	public Trait Aggregate<TData>(Buffer<TData> buffer, params Trait[] traits)
	{
		buffer.GuardParam("buffer").NotNull();
		traits.GuardParam("traits").NotNull().NoNullElements();
		if (traits.Length == 0)
		{
			return null;
		}
		if (traits.Length == 1)
		{
			return traits[0];
		}
		return AggregateCore(buffer, traits);
	}

	public Trait Aggregate<TData>(Buffer<TData> buffer, IEnumerable<Trait> traits)
	{
		Trait[] traits2 = traits?.ToArray();
		return Aggregate(buffer, traits2);
	}

	protected abstract Trait AggregateCore<TData>(Buffer<TData> buffer, Trait[] traits);

	private static TraitFactory CreateFactory(Type traitType)
	{
		bool inherit = false;
		TraitFactoryAttribute[] customAttributes = CommonExtensions.GetCustomAttributes<TraitFactoryAttribute>(traitType, inherit);
		Type type = ((customAttributes.Length == 0) ? null : customAttributes[0].TraitFactoryType);
		bool flag = customAttributes.Length > 0 && type.IsAssignableTo<TraitFactory>();
		TraitFactory traitFactory;
		if (!flag)
		{
			Log.Info("Trait Factory", "Found {0}{1} factory attributes for trait type {2}.", customAttributes.Length, (customAttributes.Length == 0) ? "" : " invalid", traitType.GetDisplayName());
			traitFactory = null;
		}
		else
		{
			Log.Info("Trait Factory", "Found {0} valid trait factory attribute for trait type {1}.", customAttributes.Length, flag ? "valid" : "invalid", traitType.GetDisplayName());
			traitFactory = (TraitFactory)Activator.CreateInstance(type);
			Log.Verbose("Trait Factory", "Using {0} trait factory for trait type {1}.", traitFactory, traitType.GetDisplayName());
		}
		return traitFactory;
	}

	internal static TraitFactory GetFactory(Trait trait)
	{
		return GetFactory(trait.GetType());
	}

	internal static TraitFactory GetFactory(Type traitType)
	{
		return _factoryCache[traitType];
	}
}
