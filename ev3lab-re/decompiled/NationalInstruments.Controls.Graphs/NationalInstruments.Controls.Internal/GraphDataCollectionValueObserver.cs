using System;
using System.Collections.Generic;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class GraphDataCollectionValueObserver<TCollection> : IValueObserver<TCollection> where TCollection : class, IGraphDataCollection
{
	private readonly IOpMultiSample<TCollection> _descriptor;

	private readonly Trait _decomposeOption;

	private TCollection _collection;

	public TCollection ObservedValue
	{
		get
		{
			return _collection;
		}
		set
		{
			if (!object.ReferenceEquals(_collection, value))
			{
				RegisterEvent(_collection, value);
				_collection = value;
			}
		}
	}

	public Trait DecomposeOption => _decomposeOption;

	public event EventHandler<ObservedValueChangedEventArgs> ObservedValueChanged;

	public GraphDataCollectionValueObserver(IOpMultiSample<TCollection> descriptor, Trait decomposeOption)
	{
		descriptor.GuardValue("descriptor").NotNull();
		_descriptor = descriptor;
		_decomposeOption = decomposeOption;
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}

	private void RegisterEvent(TCollection oldCollection, TCollection newCollection)
	{
		oldCollection.IfNotNull((TCollection c) =>
		{
			c.DataChanged -= OnCollectionChanged;
		});
		newCollection.IfNotNull((TCollection c) =>
		{
			c.DataChanged += OnCollectionChanged;
		});
	}

	private void OnCollectionChanged(object sender, GraphCollectionChangedEventArgs e)
	{
		IList<IBuffer> list = _descriptor.Decompose(_collection, _decomposeOption);
		if (e.ChangedElementCount > 0)
		{
			NewSamplesTrait trait = new NewSamplesTrait(e.ChangedElementCount);
			foreach (IBuffer item in list)
			{
				item.Traits.Add(trait);
			}
		}
		OnDataChanged(new ObservedValueChangedEventArgs(list));
	}

	private void OnDataChanged(ObservedValueChangedEventArgs e)
	{
		if (ObservedValueChanged != null)
		{
			ObservedValueChanged(this, e);
		}
	}
}
