using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "Descriptors do not support equality.")]
[EditorBrowsable(EditorBrowsableState.Never)]
public struct GraphDataCollectionDescriptor<TCollection> : IOpObservable<TCollection>, IOpMultiSample<TCollection>, IDataTypeDescriptor<TCollection> where TCollection : class, IGraphDataCollection
{
	public TCollection GetDefaultValue()
	{
		return Activator.CreateInstance<TCollection>();
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(TCollection value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		return value.GetDataTypes();
	}

	public IList<IBuffer> Decompose(TCollection value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		return value.GetDataBuffers(decomposeOption);
	}

	public TCollection Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		TCollection defaultValue = GetDefaultValue();
		defaultValue.LoadDataBuffers(dimensionValues);
		return defaultValue;
	}

	public IValueObserver<TCollection> GetValueObserver(TCollection value, Trait decomposeOption)
	{
		GraphDataCollectionValueObserver<TCollection> graphDataCollectionValueObserver = new GraphDataCollectionValueObserver<TCollection>(this, decomposeOption);
		graphDataCollectionValueObserver.ObservedValue = value;
		return graphDataCollectionValueObserver;
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}
}
