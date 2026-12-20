using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
public sealed class DataContextAttribute : Attribute
{
	public string DataContextType { get; private set; }

	public DataContextAttribute(string dataContextType)
	{
		DataContextType = dataContextType;
	}
}
