using System;

namespace NationalInstruments.SourceModel.Design;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public sealed class ParameterAttribute : Attribute
{
	public string Name { get; private set; }

	public int InputIndex { get; set; }

	public int OutputIndex { get; set; }

	public ParameterAttribute(string name)
	{
		Name = name;
	}
}
