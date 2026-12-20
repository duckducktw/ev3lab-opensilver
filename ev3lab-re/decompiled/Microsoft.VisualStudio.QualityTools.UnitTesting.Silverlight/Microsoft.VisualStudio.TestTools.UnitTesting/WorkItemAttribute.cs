using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class WorkItemAttribute : Attribute
{
	private int m_id;

	public int Id => m_id;

	public WorkItemAttribute(int id)
	{
		m_id = id;
	}
}
