using System;
using System.Diagnostics;

namespace NationalInstruments;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
[Conditional("SILVERLIGHT_PLACEHOLDER_ATTRIBUTE")]
public class SerializableAttribute : Attribute
{
}
