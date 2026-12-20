using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class OwnerAttribute : Attribute
{
	private string m_owner;

	public string Owner => m_owner;

	public OwnerAttribute(string owner)
	{
		m_owner = owner;
	}
}
