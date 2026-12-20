using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
public sealed class VICallerAttribute : Attribute
{
	public string MethodName { get; private set; }

	public string VIType { get; private set; }

	public VICallerAttribute(string viType, string methodName)
	{
		VIType = viType;
		MethodName = methodName;
	}
}
