using System;

namespace NationalInstruments.Core.TestUtilities;

public static class UITestStartHelper
{
	private const string AppDomainNameBase = "NewAppDomain";

	private static readonly object _appDomainLock = new object();

	public static void StartTest(AsyncTest testRunner, Action callback)
	{
		callback();
	}
}
