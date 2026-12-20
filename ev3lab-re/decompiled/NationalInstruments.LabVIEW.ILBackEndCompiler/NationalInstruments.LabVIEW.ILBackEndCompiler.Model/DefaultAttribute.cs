using System;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

[AttributeUsage(AttributeTargets.Parameter)]
public sealed class DefaultAttribute : Attribute
{
	public object Value { get; private set; }

	public DefaultAttribute(object value)
	{
		Value = value;
	}
}
