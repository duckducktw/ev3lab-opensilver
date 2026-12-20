using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Restricted;

public sealed class CollectionDebugView
{
	private sealed class TraitSetAdapter : ICollection<Trait>, IEnumerable<Trait>, IEnumerable
	{
		private readonly TraitSet _traitSet;

		public int Count => _traitSet.GetTraits<Trait>().Count();

		public bool IsReadOnly => true;

		public TraitSetAdapter(TraitSet traitSet)
		{
			_traitSet = traitSet;
		}

		public void CopyTo(Trait[] array, int arrayIndex)
		{
			_traitSet.GetTraits<Trait>().ToArray().CopyTo(array, arrayIndex);
		}

		public IEnumerator<Trait> GetEnumerator()
		{
			return _traitSet.GetTraits<Trait>().GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(Trait item)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public void Clear()
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public bool Contains(Trait item)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		public bool Remove(Trait item)
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static readonly IGenericMaker<Func<IEnumerable, Array>> _getItemsMaker = GenericMemberUtility.CreateMethodMaker<IEnumerable, Array>(new Expression<Func<Array>>[1]
	{
		() => GetItems<object>(null)
	});

	private readonly IEnumerable _collection;

	private readonly Type _elementType;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public Array Items => GetItems(_collection, _elementType);

	public CollectionDebugView(IEnumerable collection)
	{
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(typeof(ICollection<>), collection.GetType());
		_collection = collection;
		_elementType = assignedTypeArguments[0].Assignments[0];
	}

	public CollectionDebugView(TraitSet traitSet)
		: this(new TraitSetAdapter(traitSet))
	{
	}

	internal static Array GetItems(IEnumerable collection, Type elementType)
	{
		Func<IEnumerable, Array> func = _getItemsMaker.Make(elementType);
		return func(collection);
	}

	private static T[] GetItems<T>(ICollection<T> collection)
	{
		T[] array = new T[collection.Count];
		collection.CopyTo(array, 0);
		return array;
	}
}
