using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[AttributeUsage(AttributeTargets.Assembly, Inherited = false, AllowMultiple = false)]
public sealed class ExecutionTargetAttribute : Attribute
{
	public Type ExecutionTargetType { get; private set; }

	public ExecutionTargetAttribute(Type executionTargetType)
	{
		ExecutionTargetType = executionTargetType;
	}
}
