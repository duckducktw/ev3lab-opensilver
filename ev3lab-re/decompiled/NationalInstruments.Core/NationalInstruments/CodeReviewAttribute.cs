using System;
using System.Diagnostics;

namespace NationalInstruments;

[Conditional("CODE_ANALYSIS")]
[AttributeUsage(AttributeTargets.All)]
public sealed class CodeReviewAttribute : Attribute
{
	public string Author { get; private set; }

	public string AssignedTo { get; private set; }

	public string Description { get; private set; }

	public CodeReviewAttribute(string author, string assignedTo, string description)
	{
		Author = author;
		AssignedTo = assignedTo;
		Description = description;
	}
}
