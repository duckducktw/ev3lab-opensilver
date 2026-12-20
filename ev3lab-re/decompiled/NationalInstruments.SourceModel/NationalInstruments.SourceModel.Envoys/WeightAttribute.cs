using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
public class WeightAttribute : Attribute
{
	private readonly double _weight;

	public double Weight => _weight;

	public WeightAttribute(double weight)
	{
		_weight = weight;
	}
}
