using System;
using System.Diagnostics;

namespace NationalInstruments;

[Conditional("CODE_ANALYSIS")]
[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public sealed class TodoAttribute : Attribute
{
	public string Author { get; private set; }

	public string Description { get; private set; }

	public string TargetVersion { get; private set; }

	public TodoAttribute(string author, string description)
	{
		Author = author;
		Description = description;
		TargetVersion = "None";
	}

	public TodoAttribute(string author, string description, string targetVersion)
	{
		Author = author;
		Description = description;
		TargetVersion = targetVersion;
	}
}
