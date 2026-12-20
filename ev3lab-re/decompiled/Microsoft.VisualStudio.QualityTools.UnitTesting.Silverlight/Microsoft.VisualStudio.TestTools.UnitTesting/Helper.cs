using System;
using System.Reflection;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

internal static class Helper
{
	private const string TestAdapterHelperName = "Microsoft.VisualStudio.TestTools.TestTypes.Unit.UTAHelper,Microsoft.VisualStudio.QualityTools.Tips.UnitTest.Adapter";

	private const string ExceptionHelperMethod = "AddStackTraceShadow";

	internal static void CheckParameterNotNull(object param, string parameterName, string message)
	{
		if (param == null)
		{
			throw new ArgumentNullException(parameterName, message);
		}
	}

	internal static void CheckParameterNotNullOrEmpty(string param, string parameterName, string message)
	{
		if (string.IsNullOrEmpty(param))
		{
			throw new ArgumentException(parameterName, message);
		}
	}

	internal static void ThrowInnerException(TargetInvocationException outer)
	{
		Type type = Type.GetType("Microsoft.VisualStudio.TestTools.TestTypes.Unit.UTAHelper,Microsoft.VisualStudio.QualityTools.Tips.UnitTest.Adapter", throwOnError: false);
		if ((object)type != null)
		{
			BindingFlags invokeAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod;
			object[] args = new object[1] { outer.InnerException };
			type.InvokeMember("AddStackTraceShadow", invokeAttr, null, null, args);
		}
		throw outer.InnerException ?? outer;
	}
}
