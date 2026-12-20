using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "Equality operator behavior is not different for this type.")]
public struct DependencyPropertyInfo
{
	public PropertyIdentifier PropertyName { get; set; }

	public Type PropertyType { get; set; }
}
