using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

public class UnitTestContext : TestContext
{
	private TestMethod _tm;

	private Dictionary<string, string> _propertyCache;

	public override IDictionary Properties
	{
		get
		{
			if (_propertyCache == null)
			{
				_propertyCache = new Dictionary<string, string>();
				foreach (ITestProperty property in _tm.Properties)
				{
					_propertyCache.Add(property.Name, property.Value);
				}
			}
			return _propertyCache;
		}
	}

	public override System.Data.DataRow DataRow
	{
		get
		{
			throw NotSupportedException("DataRow");
		}
	}

	public override System.Data.Common.DbConnection DataConnection
	{
		get
		{
			throw NotSupportedException("DataConnection");
		}
	}

	public override string TestName => _tm.Name;

	public override UnitTestOutcome CurrentTestOutcome => UnitTestOutcome.Unknown;

	internal UnitTestContext(TestMethod testMethod)
	{
		_tm = testMethod;
	}

	private UnitTestContext()
	{
	}

	public override void WriteLine(string format, params object[] args)
	{
		string s = ((args.Length == 0) ? format : string.Format(CultureInfo.InvariantCulture, format, args));
		_tm.OnWriteLine(s);
	}

	private static Exception NotSupportedException(string functionality)
	{
		return new NotSupportedException(string.Format(CultureInfo.InvariantCulture, UnitTestMessage.UnitTestContext_FeatureNotSupported, new object[1] { functionality }));
	}

	public override void AddResultFile(string fileName)
	{
		throw NotSupportedException("AddResultFile");
	}

	public override void BeginTimer(string timerName)
	{
		throw NotSupportedException("BeginTimer");
	}

	public override void EndTimer(string timerName)
	{
		throw NotSupportedException("EndTimer");
	}
}
