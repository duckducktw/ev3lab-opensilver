using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal interface IDescriptorHelper
{
	Type DataType { get; }

	bool IsMultiSample { get; }

	bool IsObservable { get; }

	object Tag { get; set; }

	ReadOnlyCollection<Type> GetDimensionDataTypes(object value, Trait decomposeOption);

	IList<IBuffer> DecomposeValues(IBuffer values, Trait decomposeOption);

	IList<IBuffer> Decompose(object value, Trait decomposeOption);

	void RegisterValueChangedHandler(object value, Trait decomposeOption, EventHandler<ObservedValueChangedEventArgs> handler, ref object observer);

	void RegisterValueChangedHandler(IBuffer values, Trait decomposeOption, EventHandler<ObservedValueChangedEventArgs> handler, ref object observer);

	void UnregisterValueChangedHandler(EventHandler<ObservedValueChangedEventArgs> handler, object observer);
}
