using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Silverlight.Testing.Properties;

[DebuggerNonUserCode]
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class UnitTestMessage
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("Microsoft.Silverlight.Testing.Properties.UnitTestMessage", typeof(UnitTestMessage).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string CompositeWorkItem_Invoke_NoRemainingWorkItems => ResourceManager.GetString("CompositeWorkItem_Invoke_NoRemainingWorkItems", resourceCulture);

	internal static string LogException => ResourceManager.GetString("LogException", resourceCulture);

	internal static string LogIgnore => ResourceManager.GetString("LogIgnore", resourceCulture);

	internal static string LogIncorrectExceptionType => ResourceManager.GetString("LogIncorrectExceptionType", resourceCulture);

	internal static string LogNoException => ResourceManager.GetString("LogNoException", resourceCulture);

	internal static string TagAttribute_ctor_EmptyTag => ResourceManager.GetString("TagAttribute_ctor_EmptyTag", resourceCulture);

	internal static string TagAttribute_ctor_ReservedCharacter => ResourceManager.GetString("TagAttribute_ctor_ReservedCharacter", resourceCulture);

	internal static string TagAttribute_ctor_ReservedTag => ResourceManager.GetString("TagAttribute_ctor_ReservedTag", resourceCulture);

	internal static string TagManager_ExpressionEvaluator_EmptyTagExpression => ResourceManager.GetString("TagManager_ExpressionEvaluator_EmptyTagExpression", resourceCulture);

	internal static string TagManager_ExpressionEvaluator_ExpectedEndOfTagExpression => ResourceManager.GetString("TagManager_ExpressionEvaluator_ExpectedEndOfTagExpression", resourceCulture);

	internal static string TagManager_ExpressionEvaluator_ExpectedTag => ResourceManager.GetString("TagManager_ExpressionEvaluator_ExpectedTag", resourceCulture);

	internal static string TagManager_ExpressionEvaluator_InvalidTagExpression => ResourceManager.GetString("TagManager_ExpressionEvaluator_InvalidTagExpression", resourceCulture);

	internal static string TagTestRunFilter_TaggingInUse => ResourceManager.GetString("TagTestRunFilter_TaggingInUse", resourceCulture);

	internal static string TestClassHelper_ExclusiveClassesInUse => ResourceManager.GetString("TestClassHelper_ExclusiveClassesInUse", resourceCulture);

	internal static string TestMethodHelper_ExclusiveMethodsInUse => ResourceManager.GetString("TestMethodHelper_ExclusiveMethodsInUse", resourceCulture);

	internal static string TestMethodManager_CompleteMethod_UnVerifiedBug => ResourceManager.GetString("TestMethodManager_CompleteMethod_UnVerifiedBug", resourceCulture);

	internal static string UnitTestCompositeWorkItem_ctor_NoTestHarness => ResourceManager.GetString("UnitTestCompositeWorkItem_ctor_NoTestHarness", resourceCulture);

	internal static string UnitTestContext_FeatureNotSupported => ResourceManager.GetString("UnitTestContext_FeatureNotSupported", resourceCulture);

	internal static string UnitTestHarness_Initialize_UnitTestHarnessInitialize => ResourceManager.GetString("UnitTestHarness_Initialize_UnitTestHarnessInitialize", resourceCulture);

	internal static string UnitTestHarness_RunNextStep_NoCompositeWorkItemsExist => ResourceManager.GetString("UnitTestHarness_RunNextStep_NoCompositeWorkItemsExist", resourceCulture);

	internal static string UnitTestHarness_TestAssembliesNotActionable => ResourceManager.GetString("UnitTestHarness_TestAssembliesNotActionable", resourceCulture);

	internal static string UnitTestSystem_Run_NoTestHarnessInSettings => ResourceManager.GetString("UnitTestSystem_Run_NoTestHarnessInSettings", resourceCulture);

	internal static string WorkItemTest_EnqueueWorkItem_AsynchronousFeatureUnavailable => ResourceManager.GetString("WorkItemTest_EnqueueWorkItem_AsynchronousFeatureUnavailable", resourceCulture);

	internal UnitTestMessage()
	{
	}
}
