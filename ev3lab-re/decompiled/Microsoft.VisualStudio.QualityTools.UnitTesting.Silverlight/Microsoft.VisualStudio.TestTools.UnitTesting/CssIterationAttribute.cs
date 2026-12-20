using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class CssIterationAttribute : Attribute
{
	private string m_cssIteration;

	public string CssIteration => m_cssIteration;

	public CssIterationAttribute(string cssIteration)
	{
		m_cssIteration = cssIteration;
	}
}
