using System;

namespace Microsoft.Silverlight.Testing;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class BugAttribute : Attribute
{
	public string Description { get; private set; }

	public bool Fixed { get; set; }

	public BugAttribute()
	{
	}

	public BugAttribute(string description)
	{
		Description = description;
	}

	public override string ToString()
	{
		if (!Fixed)
		{
			return Description;
		}
		return "Fixed: " + Description;
	}
}
