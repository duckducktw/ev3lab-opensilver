using System;

namespace NationalInstruments.SourceModel.Design;

[AttributeUsage(AttributeTargets.Struct, Inherited = true, AllowMultiple = false)]
public sealed class ClusterAttribute : Attribute
{
	public string Name { get; private set; }

	public ClusterAttribute(string name)
	{
		Name = name;
	}
}
