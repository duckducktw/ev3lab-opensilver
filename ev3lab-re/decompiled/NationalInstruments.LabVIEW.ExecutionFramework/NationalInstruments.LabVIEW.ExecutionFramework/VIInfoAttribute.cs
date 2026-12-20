using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
public sealed class VIInfoAttribute : Attribute
{
	public string TypeName { get; private set; }

	public string VIName { get; private set; }

	public VIInfoAttribute(string typeName, string viName)
	{
		TypeName = typeName;
		VIName = viName;
	}
}
