using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting.Web;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class UrlToTestAttribute : Attribute
{
	private string m_urlToTest;

	public string UrlToTest => m_urlToTest;

	public UrlToTestAttribute(string urlToTest)
	{
		m_urlToTest = urlToTest;
	}
}
