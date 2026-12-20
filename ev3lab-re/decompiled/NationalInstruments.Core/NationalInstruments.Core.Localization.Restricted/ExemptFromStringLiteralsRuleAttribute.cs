using System;
using System.Diagnostics;

namespace NationalInstruments.Core.Localization.Restricted;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
[Conditional("CODE_ANALYSIS")]
public sealed class ExemptFromStringLiteralsRuleAttribute : Attribute
{
	public const string Disabled = "Disabled";

	public const string BaseClass = "BaseClass";

	public const string Class = "Class";

	public const string Method = "Method";

	public const string Constant = "Constant";

	public const string File = "File";

	public string Scope { get; set; }

	public string Target { get; set; }

	public string Justification { get; set; }

	public ExemptFromStringLiteralsRuleAttribute()
	{
		Scope = string.Empty;
		Target = string.Empty;
		Justification = string.Empty;
	}
}
