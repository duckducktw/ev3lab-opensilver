using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime;

[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Dont", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public sealed class DontSetClumpStart : Attribute
{
}
