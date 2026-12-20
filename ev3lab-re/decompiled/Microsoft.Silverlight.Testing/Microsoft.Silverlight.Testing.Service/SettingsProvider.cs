using System;
using System.Collections.Generic;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public class SettingsProvider : ProviderBase
{
	public IDictionary<string, string> Settings { get; private set; }

	public bool IsReadOnly { get; protected set; }

	public string SourceName { get; protected set; }

	public SettingsProvider(TestServiceProvider testService)
		: this(testService, "Settings")
	{
	}

	public SettingsProvider(TestServiceProvider testService, string serviceName)
		: base(testService, serviceName)
	{
		Settings = new Dictionary<string, string>();
		IsReadOnly = true;
	}

	public virtual void SaveSettings(Action<ServiceResult> callback)
	{
		string message = (IsReadOnly ? "Settings cannot be saved, they are read only." : "Save is not implemented.");
		ProviderBase.Callback(callback, ServiceResult.CreateExceptionalResult(new NotSupportedException(message)));
	}
}
