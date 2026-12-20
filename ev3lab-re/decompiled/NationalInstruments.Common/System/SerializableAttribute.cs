using System.Diagnostics;

namespace System;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Delegate, Inherited = false)]
[Conditional("NEVER")]
internal sealed class SerializableAttribute : Attribute
{
}
