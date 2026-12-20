using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class PriorityAttribute : Attribute
{
	private int m_priority;

	public int Priority => m_priority;

	public PriorityAttribute(int priority)
	{
		m_priority = priority;
	}
}
