namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.All)]
[Conditional("SILVERLIGHT_PLACEHOLDER_ATTRIBUTE")]
public class ExcludeFromCodeCoverageAttribute : Attribute
{
}
