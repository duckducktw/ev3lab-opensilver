using System.Collections.Generic;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public class WebSettingsProvider : SettingsProvider
{
	private const string MethodName_GetRunParameters = "getRunParameters";

	public WebSettingsProvider(TestServiceProvider testService)
		: base(testService)
	{
	}

	public override void Initialize()
	{
		string uniqueTestRunIdentifier = TestService.UniqueTestRunIdentifier;
		if (string.IsNullOrEmpty(uniqueTestRunIdentifier))
		{
			ReadRunParameters(null);
			return;
		}
		((SilverlightTestService)TestService).WebService.CallMethod("getRunParameters", WebTestService.Dictionary("guid", uniqueTestRunIdentifier), ReadRunParameters);
	}

	private void ReadRunParameters(ServiceResult result)
	{
		SimpleXElement simpleXElement = result?.TryGetElement();
		if (simpleXElement != null)
		{
			Dictionary<string, string> dictionary = simpleXElement.Descendants("option").ToTransformedDictionary((SimpleXElement option) => option.Attribute("name"), (SimpleXElement option) => option.Attribute("value"));
			foreach (string key in dictionary.Keys)
			{
				Settings[key] = dictionary[key];
			}
		}
		base.Initialize();
	}
}
