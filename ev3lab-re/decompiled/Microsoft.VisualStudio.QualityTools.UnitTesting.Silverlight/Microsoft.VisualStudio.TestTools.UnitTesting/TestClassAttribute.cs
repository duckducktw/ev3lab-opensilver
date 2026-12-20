using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class TestClassAttribute : Attribute
{
}
