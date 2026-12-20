using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Resources;
using NationalInstruments.Core.Localization.Restricted;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Localization;

public class X3Localizer : LocalizerExtension
{
	private const string MissingString = "##MISSING##";

	private const string X3AssemblyName = "NationalInstruments.X3.Localization";

	private const string DefaultResourceName = "GeneralEditor";

	private static Assembly _myAssembly = Assembly.GetExecutingAssembly();

	private static Dictionary<string, ResourceManager> _myResourceManagers = new Dictionary<string, ResourceManager>();

	private static CultureInfo _culture;

	private static CultureInfo _cultureForNumericTypes;

	private static bool _cultureHasBeenSet = false;

	private static bool _cultureForNumericTypesHasBeenSet;

	public static bool EducationVersion { get; set; }

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			if (!_cultureHasBeenSet)
			{
				throw new InvalidOperationException("Trying to get X3Localizer.Culture before it has been set");
			}
			return _culture;
		}
		set
		{
			if (_cultureHasBeenSet)
			{
				throw new InvalidOperationException("Trying to set X3Localizer.Culture more than once");
			}
			_cultureHasBeenSet = true;
			_culture = value;
			if (_culture != null)
			{
				Type[] types = typeof(X3Localizer).Assembly.GetTypes();
				Type[] array = types;
				foreach (Type type in array)
				{
					if (type.IsClass && (object)type != typeof(X3Localizer))
					{
						PropertyInfo property = type.GetProperty("Culture", BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty);
						MethodInfo setMethod = property.GetSetMethod(nonPublic: true);
						setMethod.Invoke(null, new object[1] { _culture });
					}
				}
			}
			else
			{
				_culture = new CultureInfo("en-US");
			}
		}
	}

	public static CultureInfo CultureForNumericTypes
	{
		get
		{
			if (!_cultureForNumericTypesHasBeenSet)
			{
				_cultureForNumericTypesHasBeenSet = true;
				_cultureForNumericTypes = Culture;
				if (_cultureForNumericTypes != null && Helpers.IsMac && _cultureForNumericTypes.Name == "ar")
				{
					_cultureForNumericTypes = new CultureInfo("en-US");
				}
			}
			return _cultureForNumericTypes;
		}
	}

	public string Resource { get; set; }

	public static bool HasDatalogging { get; set; }

	public bool HasRetailAndEdu { get; set; }

	public static string GetString(string resource, string key)
	{
		return GetString(resource, key, allowEmptyStrings: false);
	}

	public static string GetString(string resource, string key, bool allowEmptyStrings)
	{
		return ProvideValue(resource, key, hasRetailAndEdu: false, allowEmptyStrings) as string;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return ProvideValue(Resource, Key, HasRetailAndEdu, allowNulEmptyStrings: false);
	}

	private static object ProvideValue(string resource, string key, bool hasRetailAndEdu, bool allowNulEmptyStrings)
	{
		string text = null;
		if (hasRetailAndEdu && EducationVersion && ((!(key == GeneralEditor.TooltipAddProgram) && !(key == Toolbar.TooltipProgramList)) || HasDatalogging))
		{
			key += "Edu";
		}
		string text2 = "NationalInstruments.X3.Localization." + (string.IsNullOrEmpty(resource) ? "GeneralEditor" : resource);
		ResourceManager resourceManager = null;
		if (text == null)
		{
			lock (_myResourceManagers)
			{
				if (_myResourceManagers.ContainsKey(text2))
				{
					resourceManager = _myResourceManagers[text2];
				}
				else
				{
					ResourceManager resourceManager2 = new ResourceManager(text2, _myAssembly);
					resourceManager = resourceManager2;
					_myResourceManagers.Add(text2, resourceManager2);
				}
			}
			if (resourceManager != null)
			{
				try
				{
					if (!string.IsNullOrWhiteSpace(key))
					{
						text = resourceManager.GetString(key, Culture);
					}
				}
				catch (MissingManifestResourceException)
				{
					text = null;
				}
			}
		}
		if (text == null)
		{
			text = "##MISSING##";
		}
		return text;
	}
}
