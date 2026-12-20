using System;

namespace Microsoft.Silverlight.Testing;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class ExclusiveAttribute : Attribute
{
}
