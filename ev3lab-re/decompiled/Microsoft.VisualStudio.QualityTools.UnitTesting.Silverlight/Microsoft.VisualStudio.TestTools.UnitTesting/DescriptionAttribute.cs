using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class DescriptionAttribute : Attribute
{
	private string m_description;

	public string Description => m_description;

	public DescriptionAttribute(string description)
	{
		m_description = description;
	}
}
