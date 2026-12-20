using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Windows;
using System.Windows.Resources;
using NationalInstruments.Core.Resources;

namespace NationalInstruments.Core.Localization.Restricted;

public static class LocalizationHelpers
{
	public const string ResourcesExtension = ".resources";

	public const string ResourcesNamespaceFragment = ".Resources.";

	public static readonly string DefaultLocalizedNameResourceKey = "DisplayName";

	public static CultureInfo[] GetAvailableCultures(RetrieveAvailableCultures retrieveCultures, object delegateData)
	{
		CultureInfo[] result = null;
		if (retrieveCultures != null)
		{
			result = retrieveCultures(delegateData);
		}
		return result;
	}

	public static CultureInfo[] GetAvailableCultures()
	{
		return GetAvailableCultures(RetrieveAvalailableCulturesViaType, typeof(NationalInstruments.Core.Resources.LocalizerExtension));
	}

	public static CultureInfo[] GetAvailableCultures(Type resourceType)
	{
		return GetAvailableCultures(RetrieveAvalailableCulturesViaType, resourceType);
	}

	public static string[] GetCultureEnglishDisplayNames(this CultureInfo[] cultures)
	{
		return cultures.Select((CultureInfo culture) => culture.EnglishName).ToArray();
	}

	public static string[] GetCultureNativeNames(this CultureInfo[] cultures)
	{
		return cultures.Select((CultureInfo culture) => culture.NativeName).ToArray();
	}

	public static int FindClosestMatchingCulture(this CultureInfo[] culturesToSearch, CultureInfo cultureToFind)
	{
		if (cultureToFind == null)
		{
			cultureToFind = Thread.CurrentThread.CurrentCulture;
		}
		return culturesToSearch.FindIndex((CultureInfo c) =>
		{
			bool flag = c.Name == cultureToFind.Name;
			if (!flag && !cultureToFind.IsNeutralCulture)
			{
				flag = c.Name == cultureToFind.Parent.Name;
			}
			if (!flag && !c.IsNeutralCulture)
			{
				flag = c.Parent.Name == cultureToFind.Name;
			}
			if (!flag && !c.IsNeutralCulture && !cultureToFind.IsNeutralCulture)
			{
				flag = c.Parent.Name == cultureToFind.Parent.Name;
			}
			return flag;
		});
	}

	public static string GetLocalizedString(Type typeToLocateResources)
	{
		return GetLocalizedString(typeToLocateResources, DefaultLocalizedNameResourceKey, null, appendTypeNameToFallback: false, returnNullIfNotFound: true, null);
	}

	public static string GetLocalizedString(Type typeToLocateResources, string resourceKey)
	{
		return GetLocalizedString(typeToLocateResources, resourceKey, null, appendTypeNameToFallback: false, returnNullIfNotFound: true, null);
	}

	public static string GetLocalizedString(Type typeToLocateResources, string resourceKey, string fallbackName, bool appendTypeNameToFallback, bool returnNullIfNotFound, CultureInfo culture)
	{
		string text = fallbackName;
		if (appendTypeNameToFallback && !string.IsNullOrWhiteSpace(fallbackName))
		{
			text = text + ": " + typeToLocateResources.FullName;
		}
		string resourcesTypeNameFromType = GetResourcesTypeNameFromType(typeToLocateResources);
		if (!string.IsNullOrEmpty(resourcesTypeNameFromType))
		{
			ResourceManager resourceManager = new ResourceManager(resourcesTypeNameFromType, typeToLocateResources.Assembly);
			if (resourceManager != null)
			{
				string text2 = resourceManager.GetString(resourceKey, culture);
				if (!string.IsNullOrEmpty(text2))
				{
					text = text2;
				}
			}
		}
		if (string.IsNullOrWhiteSpace(text) && !returnNullIfNotFound)
		{
			text = NationalInstruments.Core.Resources.LocalizerExtension.MissingString;
		}
		return text;
	}

	public static string GetLocalizedString(string assemblyName, string typeName)
	{
		Assembly assembly = LoadAssemblyByName(assemblyName);
		Type typeFromAssembly = GetTypeFromAssembly(assembly, typeName);
		return GetLocalizedString(typeFromAssembly, DefaultLocalizedNameResourceKey, null, appendTypeNameToFallback: false, returnNullIfNotFound: true, null);
	}

	public static string GetLocalizedString(string assemblyName, string typeName, string resourceKey)
	{
		Assembly assembly = LoadAssemblyByName(assemblyName);
		Type typeFromAssembly = GetTypeFromAssembly(assembly, typeName);
		return GetLocalizedString(typeFromAssembly, resourceKey, null, appendTypeNameToFallback: false, returnNullIfNotFound: true, null);
	}

	public static string GetLocalizedString(IList<StringResourceID> resourceChain, Type defaultResourceClass, string defaultResourceKey)
	{
		resourceChain.VerifyArgumentIsNotNull("resourceChain");
		defaultResourceClass.VerifyArgumentIsNotNull("defaultResourceClass");
		defaultResourceKey.VerifyArgumentIsNotNull("defaultResourceKey");
		if (defaultResourceKey.Length == 0 || string.IsNullOrWhiteSpace(defaultResourceKey))
		{
			throw new ArgumentException("defaultResourceKey must not be empty or whitespace.");
		}
		string text = null;
		int num = 0;
		while (text == null && num < resourceChain.Count)
		{
			Type type = null;
			if (!string.IsNullOrWhiteSpace(resourceChain[num].AssemblyName) || !string.IsNullOrWhiteSpace(resourceChain[num].ResourcesClassName))
			{
				Assembly assembly = null;
				if (!string.IsNullOrWhiteSpace(resourceChain[num].AssemblyName))
				{
					assembly = LoadAssemblyByName(resourceChain[num].AssemblyName);
				}
				if ((object)assembly == null)
				{
					assembly = defaultResourceClass.Assembly;
				}
				if (!string.IsNullOrWhiteSpace(resourceChain[num].ResourcesClassName))
				{
					string text2 = resourceChain[num].ResourcesClassName;
					if (!IsRequestedResourceClassInList(assembly.GetManifestResourceNames(), text2))
					{
						string[] array = text2.Split(new char[1] { '.' });
						text2 = LocateResourcesClassNameInAssemblyManifestResources(assembly, string.Join(".", array.Take(array.Length - 1).ToArray()), array.Last());
					}
					type = GetTypeFromAssembly(assembly, text2);
				}
			}
			if ((object)type == null)
			{
				type = defaultResourceClass;
			}
			string text3 = resourceChain[num].Key;
			if (string.IsNullOrWhiteSpace(text3))
			{
				text3 = defaultResourceKey;
			}
			text = GetLocalizedString(type, text3, null, appendTypeNameToFallback: false, returnNullIfNotFound: true, null);
			num++;
		}
		if (text == null)
		{
			text = GetLocalizedString(defaultResourceClass, defaultResourceKey, null, appendTypeNameToFallback: false, returnNullIfNotFound: true, null);
		}
		return text;
	}

	internal static string GetResourcesTypeNameFromType(Type type)
	{
		Assembly assembly = type.Assembly;
		return LocateResourcesClassNameInAssemblyManifestResources(assembly, type.Namespace, type.Name);
	}

	internal static bool IsRequestedResourceClassInList(string[] resourceClasses, string requestedResourceClass)
	{
		bool result = false;
		if (resourceClasses != null && !string.IsNullOrEmpty(requestedResourceClass))
		{
			result = Enumerable.Contains(resourceClasses, requestedResourceClass + ".resources");
		}
		return result;
	}

	internal static string LocateResourcesClassNameInAssemblyManifestResources(Assembly assembly, string namespaceToInspect, string resourceTypeName)
	{
		string[] manifestResourceNames = assembly.GetManifestResourceNames();
		string[] array = namespaceToInspect.Split(new char[1] { '.' });
		string text = null;
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(text))
			{
				break;
			}
			text = BuildResourcesClassName(array, resourceTypeName, i);
			if (!IsRequestedResourceClassInList(manifestResourceNames, text))
			{
				text = null;
			}
		}
		return text;
	}

	internal static Type GetTypeFromAssembly(Assembly assembly, string typeNameIncludingNamespace)
	{
		Type result = null;
		if ((object)assembly != null && !string.IsNullOrWhiteSpace(typeNameIncludingNamespace))
		{
			result = assembly.GetType(typeNameIncludingNamespace);
		}
		return result;
	}

	internal static Assembly LoadAssemblyByName(string assemblyName)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Assembly assembly = null;
		if (!string.IsNullOrWhiteSpace(assemblyName))
		{
			try
			{
				foreach (AssemblyPart item in (PresentationFrameworkCollection<AssemblyPart>)(object)Deployment.Current.Parts)
				{
					if (item.Source.StartsWith(assemblyName, StringComparison.Ordinal))
					{
						StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(item.Source, UriKind.Relative)).Result;
						assembly = new AssemblyPart().Load(resourceStream.Stream);
						if (assemblyName == new AssemblyName(assembly.FullName).Name)
						{
							break;
						}
						assembly = null;
					}
				}
				// OpenSilver/WASM port: Deployment.Current.Parts is empty on WASM; fall back to loaded assemblies
				if ((object)assembly == null && OperatingSystem.IsBrowser())
				{
					assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == assemblyName);
				}
			}
			catch (FileNotFoundException)
			{
			}
		}
		return assembly;
	}

	private static CultureInfo[] RetrieveAvalailableCulturesViaType(object type)
	{
		Type type2 = type as Type;
		List<CultureInfo> list = new List<CultureInfo>();
		CultureInfo[] array = null;
		string[] array2 = new string[6] { "en-US", "de", "fr", "ja", "ko", "zh-Hans" };
		string[] array3 = new string[205]
		{
			string.Empty,
			"af",
			"af-ZA",
			"sq",
			"sq-AL",
			"ar",
			"ar-DZ",
			"ar-BH",
			"ar-EG",
			"ar-IQ",
			"ar-JO",
			"ar-KW",
			"ar-LB",
			"ar-LY",
			"ar-MA",
			"ar-OM",
			"ar-QA",
			"ar-SA",
			"ar-SY",
			"ar-TN",
			"ar-AE",
			"ar-YE",
			"hy",
			"hy-AM",
			"az",
			"az-Cyrl-AZ",
			"az-Latn-AZ",
			"eu",
			"eu-ES",
			"be",
			"be-BY",
			"bg",
			"bg-BG",
			"ca",
			"ca-ES",
			"zh-HK",
			"zh-MO",
			"zh-CN",
			"zh-Hans",
			"zh-SG",
			"zh-TW",
			"zh-Hant",
			"hr",
			"hr-BA",
			"hr-HR",
			"cs",
			"cs-CZ",
			"da",
			"da-DK",
			"dv",
			"dv-MV",
			"nl",
			"nl-BE",
			"nl-NL",
			"en",
			"en-AU",
			"en-BZ",
			"en-CA",
			"en-029",
			"en-IE",
			"en-JM",
			"en-NZ",
			"en-PH",
			"en-ZA",
			"en-TT",
			"en-GB",
			"en-US",
			"en-ZW",
			"et",
			"et-EE",
			"fo",
			"fo-FO",
			"fa",
			"fa-IR",
			"fi",
			"fi-FI",
			"fr",
			"fr-BE",
			"fr-CA",
			"fr-FR",
			"fr-LU",
			"fr-MC",
			"fr-CH",
			"gl",
			"gl-ES",
			"ka",
			"ka-GE",
			"de",
			"de-AT",
			"de-DE",
			"de-DE_phoneb",
			"de-LI",
			"de-LU",
			"de-CH",
			"el",
			"el-GR",
			"gu",
			"gu-IN",
			"he",
			"he-IL",
			"hi",
			"hi-IN",
			"hu",
			"hu-HU",
			"is",
			"is-IS",
			"id",
			"id-ID",
			"it",
			"it-IT",
			"it-CH",
			"ja",
			"ja-JP",
			"kn",
			"kn-IN",
			"kk",
			"kk-KZ",
			"kok",
			"kok-IN",
			"ko",
			"ko-KR",
			"ky",
			"ky-KG",
			"lv",
			"lv-LV",
			"lt",
			"lt-LT",
			"mk",
			"mk-MK",
			"ms",
			"ms-BN",
			"ms-MY",
			"mr",
			"mr-IN",
			"mn",
			"mn-MN",
			"no",
			"nb-NO",
			"nn-NO",
			"pl",
			"pl-PL",
			"pt",
			"pt-BR",
			"pt-PT",
			"pa",
			"pa-IN",
			"ro",
			"ro-RO",
			"ru",
			"ru-RU",
			"sa",
			"sa-IN",
			"sr-Cyrl-CS",
			"sr-Latn-CS",
			"sk",
			"sk-SK",
			"sl",
			"sl-SI",
			"es",
			"es-AR",
			"es-BO",
			"es-CL",
			"es-CO",
			"es-CR",
			"es-DO",
			"es-EC",
			"es-SV",
			"es-GT",
			"es-HN",
			"es-MX",
			"es-NI",
			"es-PA",
			"es-PY",
			"es-PE",
			"es-PR",
			"es-ES",
			"es-ES",
			"es-UY",
			"es-VE",
			"sw",
			"sw-KE",
			"sv",
			"sv-FI",
			"sv-SE",
			"syr",
			"syr-SY",
			"ta",
			"ta-IN",
			"tt",
			"tt-RU",
			"te",
			"te-IN",
			"th",
			"th-TH",
			"tr",
			"tr-TR",
			"uk",
			"uk-UA",
			"ur",
			"ur-PK",
			"uz",
			"uz-Cyrl-UZ",
			"uz-Latn-UZ",
			"vi",
			"vi-VN"
		};
		array = new CultureInfo[array3.Length];
		for (int i = 0; i < array3.Length; i++)
		{
			try
			{
				array[i] = new CultureInfo(array3[i]);
			}
			catch (CultureNotFoundException)
			{
			}
		}
		string resourcesTypeNameFromType = GetResourcesTypeNameFromType(type2);
		ResourceManager resourceManager = new ResourceManager(resourcesTypeNameFromType, type2.Assembly);
		CultureInfo[] array4 = array;
		foreach (CultureInfo cultureInfo in array4)
		{
			ResourceSet resourceSet = resourceManager.GetResourceSet(cultureInfo, createIfNotExists: true, tryParents: false);
			if (resourceSet != null && !cultureInfo.Equals(CultureInfo.InvariantCulture))
			{
				list.Add(cultureInfo);
			}
		}
		if (list.Count < array2.Length)
		{
			list.Clear();
			string[] array5 = array2;
			foreach (string name in array5)
			{
				list.Add(new CultureInfo(name));
			}
		}
		return list.ToArray();
	}

	private static string BuildResourcesClassName(string[] namespaceElements, string typeName, int numNamespaceLayersToStrip)
	{
		string text = string.Join(".", namespaceElements, 0, namespaceElements.Length - numNamespaceLayersToStrip);
		return text + ".Resources." + typeName;
	}
}
