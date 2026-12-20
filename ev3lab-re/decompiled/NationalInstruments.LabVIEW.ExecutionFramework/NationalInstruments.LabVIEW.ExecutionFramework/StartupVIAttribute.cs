using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[AttributeUsage(AttributeTargets.Assembly)]
public sealed class StartupVIAttribute : Attribute
{
	public string VIName { get; private set; }

	public string TypeName { get; private set; }

	public StartupVIAttribute(string typeName, string viName)
	{
		TypeName = typeName;
		VIName = viName;
	}
}
