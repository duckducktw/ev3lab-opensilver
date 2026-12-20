using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime;

[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public sealed class CustomTargetMnemonic : Attribute
{
	public string Value { get; private set; }

	public CustomTargetMnemonic(string value)
	{
		Value = value;
	}
}
