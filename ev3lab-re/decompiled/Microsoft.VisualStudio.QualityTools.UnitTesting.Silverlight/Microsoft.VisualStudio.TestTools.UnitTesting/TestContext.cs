using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting.Resources;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public abstract class TestContext
{
	public abstract IDictionary Properties { get; }

	public abstract DataRow DataRow { get; }

	public abstract DbConnection DataConnection { get; }

	public virtual string TestLogsDir => GetProperty<string>("TestLogsDir");

	public virtual string TestDir => GetProperty<string>("TestDir");

	public virtual string TestDeploymentDir => GetProperty<string>("TestDeploymentDir");

	public virtual string TestName => GetProperty<string>("TestName");

	public virtual UnitTestOutcome CurrentTestOutcome => UnitTestOutcome.Unknown;

	public abstract void WriteLine(string format, params object[] args);

	public abstract void AddResultFile(string fileName);

	public abstract void BeginTimer(string timerName);

	public abstract void EndTimer(string timerName);

	private T GetProperty<T>(string name) where T : class
	{
		object obj = Properties[name];
		if (obj != null && !(obj is T))
		{
			throw new InvalidCastException(FrameworkMessages.InvalidPropertyType(name, obj.GetType(), typeof(T)));
		}
		return (T)obj;
	}
}
