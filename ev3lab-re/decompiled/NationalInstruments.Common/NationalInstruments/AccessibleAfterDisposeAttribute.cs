using System;

namespace NationalInstruments;

[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
public sealed class AccessibleAfterDisposeAttribute : Attribute
{
}
