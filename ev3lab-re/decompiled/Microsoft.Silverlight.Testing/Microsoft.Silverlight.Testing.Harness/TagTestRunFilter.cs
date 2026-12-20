using System.Collections.Generic;
using System.Globalization;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TagTestRunFilter : TestRunFilter
{
	private const string NullTagRunName = "Unknown tag expression run";

	private static bool _hasLoggedWarning;

	public string TagExpression { get; private set; }

	public TagTestRunFilter(UnitTestSettings settings, UnitTestHarness harness)
		: base(settings, harness)
	{
		SetTagExpression(settings.TagExpression);
	}

	public TagTestRunFilter(UnitTestSettings settings, UnitTestHarness harness, string tagExpression)
		: base(settings, harness)
	{
		SetTagExpression(tagExpression);
	}

	private void SetTagExpression(string tagExpression)
	{
		TagExpression = tagExpression;
		TestRunName = (string.IsNullOrEmpty(TagExpression) ? "Unknown tag expression run" : TagExpression);
	}

	protected override void FilterCustomTestClasses(IList<ITestClass> classes, TestClassInstanceDictionary instances)
	{
		if (string.IsNullOrEmpty(TagExpression))
		{
			return;
		}
		List<ITestClass> list = new List<ITestClass>();
		foreach (ITestClass @class in classes)
		{
			object instance = instances.GetInstance(@class.Type);
			ICollection<ITestMethod> testMethods = GetTestMethods(@class, instance);
			TagManager tagManager = new TagManager(@class.Type, testMethods);
			ApplyExpression(tagManager, testMethods);
			if (testMethods.Count == 0)
			{
				list.Add(@class);
			}
		}
		if (list.Count > 0)
		{
			foreach (ITestClass item in list)
			{
				classes.Remove(item);
			}
		}
		if (!_hasLoggedWarning)
		{
			UnitTestHarness.LogWriter.Information(string.Format(CultureInfo.InvariantCulture, UnitTestMessage.TagTestRunFilter_TaggingInUse, new object[1] { TagExpression }));
			_hasLoggedWarning = true;
		}
	}

	protected override void FilterCustomTestMethods(IList<ITestMethod> methods)
	{
		if (methods != null && methods.Count != 0 && !string.IsNullOrEmpty(TagExpression))
		{
			TagManager tagManager = new TagManager(methods[0].Method.ReflectedType, methods);
			ApplyExpression(tagManager, methods);
		}
	}

	private void ApplyExpression(TagManager tagManager, ICollection<ITestMethod> methods)
	{
		List<ITestMethod> list = new List<ITestMethod>(methods);
		methods.Clear();
		tagManager.EvaluateExpression(TagExpression);
		foreach (ITestMethod item in tagManager.EvaluateExpression(TagExpression))
		{
			if (list.Contains(item))
			{
				methods.Add(item);
			}
		}
	}

	protected override void FilterExclusiveTestClasses(IList<ITestClass> classes, TestClassInstanceDictionary instances)
	{
	}

	protected override void FilterExclusiveTestMethods(IList<ITestMethod> methods)
	{
	}
}
