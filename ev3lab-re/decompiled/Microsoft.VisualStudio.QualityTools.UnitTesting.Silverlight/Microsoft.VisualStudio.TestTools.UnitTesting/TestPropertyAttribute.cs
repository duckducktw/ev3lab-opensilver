using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class TestPropertyAttribute : Attribute
{
	private string m_name = string.Empty;

	private string m_value = string.Empty;

	public string Name => m_name;

	public string Value => m_value;

	public TestPropertyAttribute(string name, string value)
	{
		m_name = name;
		m_value = value;
	}
}
