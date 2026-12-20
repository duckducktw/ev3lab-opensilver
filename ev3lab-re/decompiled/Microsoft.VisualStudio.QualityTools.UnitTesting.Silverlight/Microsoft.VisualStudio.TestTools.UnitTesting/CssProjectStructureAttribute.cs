using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class CssProjectStructureAttribute : Attribute
{
	private string m_cssProjectStructure;

	public string CssProjectStructure => m_cssProjectStructure;

	public CssProjectStructureAttribute(string cssProjectStructure)
	{
		m_cssProjectStructure = cssProjectStructure;
	}
}
