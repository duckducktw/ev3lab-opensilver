using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Windows;
using System.Windows.Markup;
using System.Xaml;
using NationalInstruments.Core.Resources;

namespace NationalInstruments.Core.Localization.Restricted;

public class LocalizerExtension : MarkupExtension
{
	public const string DefaultResourcesClassName = "Resources";

	public static readonly DependencyProperty ResourceChainProperty = DependencyProperty.RegisterAttached("ResourceChain", typeof(List<StringResourceID>), typeof(LocalizerExtension), new PropertyMetadata((PropertyChangedCallback)null));

	private List<StringResourceID> _resourceChain;

	public string Key { get; set; }

	public string ResourcesClassName { get; set; }

	public string AssemblyName { get; set; }

	public List<StringResourceID> ResourceChain
	{
		get
		{
			if (_resourceChain == null)
			{
				_resourceChain = new List<StringResourceID>();
			}
			return _resourceChain;
		}
		set
		{
			_resourceChain = value;
		}
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		List<StringResourceID> stringResourceIDs = GetStringResourceIDs();
		for (int i = 0; i < stringResourceIDs.Count; i++)
		{
			if (text != null)
			{
				break;
			}
			ResourceManager resourceManager = GetResourceManager(serviceProvider, stringResourceIDs[i].AssemblyName, stringResourceIDs[i].ResourcesClassName);
			if (resourceManager == null)
			{
				continue;
			}
			try
			{
				if (!string.IsNullOrWhiteSpace(stringResourceIDs[i].Key))
				{
					text = resourceManager.GetString(stringResourceIDs[i].Key);
				}
				if (text == null)
				{
					if (text2 == null)
					{
						object targetObject = GetTargetObject(serviceProvider);
						FrameworkElement val = (FrameworkElement)((targetObject is FrameworkElement) ? targetObject : null);
						text2 = ((val == null || string.IsNullOrWhiteSpace(val.Name)) ? string.Empty : val.Name);
					}
					if (!string.IsNullOrEmpty(text2) && string.IsNullOrWhiteSpace(text3))
					{
						text3 = resourceManager.GetString(text2);
					}
				}
			}
			catch (MissingManifestResourceException)
			{
				text = null;
			}
		}
		if (text == null)
		{
			text = text3;
		}
		if (text == null)
		{
			text = NationalInstruments.Core.Resources.LocalizerExtension.MissingString;
		}
		return text;
	}

	private static object GetTargetObject(IServiceProvider serviceProvider)
	{
		object? service = serviceProvider.GetService(typeof(IProvideValueTarget));
		IProvideValueTarget val = (IProvideValueTarget)((service is IProvideValueTarget) ? service : null);
		return (val != null) ? val.TargetObject : null;
	}

	private static ResourceManager GetResourceManager(IServiceProvider serviceProvider, string assemblyName, string resourcesClassName)
	{
		ResourceManager resourceManager = null;
		if (!string.IsNullOrEmpty(assemblyName) || !string.IsNullOrEmpty(resourcesClassName))
		{
			Assembly resourcesAssembly = GetResourcesAssembly(serviceProvider, assemblyName, resourcesClassName);
			string text = resourcesClassName;
			if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(assemblyName))
			{
				text = assemblyName + ".Resources";
				if (!LocalizationHelpers.IsRequestedResourceClassInList(resourcesAssembly.GetManifestResourceNames(), text))
				{
					assemblyName.Split(new char[1] { '.' });
					text = LocalizationHelpers.LocateResourcesClassNameInAssemblyManifestResources(resourcesAssembly, assemblyName, "Resources");
				}
			}
			if (!string.IsNullOrEmpty(text) && (object)resourcesAssembly != null)
			{
				if (!LocalizationHelpers.IsRequestedResourceClassInList(resourcesAssembly.GetManifestResourceNames(), text))
				{
					string[] array = text.Split(new char[1] { '.' });
					text = LocalizationHelpers.LocateResourcesClassNameInAssemblyManifestResources(resourcesAssembly, string.Join(".", array.Take(array.Length - 1).ToArray()), array.Last());
				}
				if (!string.IsNullOrEmpty(text))
				{
					resourceManager = new ResourceManager(text, resourcesAssembly);
				}
			}
		}
		if (resourceManager == null)
		{
			Type type = null;
			object? service = serviceProvider.GetService(typeof(IRootObjectProvider));
			IRootObjectProvider val = (IRootObjectProvider)((service is IRootObjectProvider) ? service : null);
			if (val != null && val.RootObject != null)
			{
				type = val.RootObject.GetType();
			}
			if ((object)type == null)
			{
				object targetObject = GetTargetObject(serviceProvider);
				FrameworkElement val2 = (FrameworkElement)((targetObject is FrameworkElement) ? targetObject : null);
				while (val2 != null)
				{
					type = ((object)val2).GetType();
					DependencyObject parent = val2.Parent;
					val2 = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
				}
			}
			if ((object)type != null)
			{
				string resourcesTypeNameFromType = LocalizationHelpers.GetResourcesTypeNameFromType(type);
				if (!string.IsNullOrEmpty(resourcesTypeNameFromType))
				{
					resourceManager = new ResourceManager(resourcesTypeNameFromType, type.Assembly);
				}
			}
		}
		if (resourceManager == null)
		{
			resourceManager = new ResourceManager(typeof(LocalizerExtension));
		}
		return resourceManager;
	}

	private static Assembly GetResourcesAssembly(IServiceProvider serviceProvider, string assemblyName, string resourcesClassName)
	{
		Assembly assembly = null;
		if (!string.IsNullOrEmpty(assemblyName))
		{
			assembly = LocalizationHelpers.LoadAssemblyByName(assemblyName);
		}
		if ((object)assembly == null && !string.IsNullOrEmpty(resourcesClassName))
		{
			object targetObject = GetTargetObject(serviceProvider);
			string[] array = resourcesClassName.Split(new char[1] { '.' });
			int num = 0;
			while ((object)assembly == null && num < array.Length - 1)
			{
				object obj = targetObject;
				string text = string.Join(".", array, 0, array.Length - num - 1);
				while ((object)assembly == null && obj != null)
				{
					if (text.Equals(obj.GetType().Namespace))
					{
						assembly = obj.GetType().Assembly;
					}
					if ((object)assembly == null)
					{
						FrameworkElement val = (FrameworkElement)((obj is FrameworkElement) ? obj : null);
						object obj2;
						if (val == null)
						{
							obj2 = null;
						}
						else
						{
							DependencyObject parent = val.Parent;
							obj2 = ((parent is FrameworkElement) ? parent : null);
						}
						obj = obj2;
					}
				}
				num++;
			}
		}
		if ((object)assembly == null)
		{
			object? service = serviceProvider.GetService(typeof(IRootObjectProvider));
			IRootObjectProvider val2 = (IRootObjectProvider)((service is IRootObjectProvider) ? service : null);
			if (val2 != null && val2.RootObject != null)
			{
				assembly = val2.RootObject.GetType().Assembly;
			}
		}
		if ((object)assembly == null)
		{
			assembly = typeof(LocalizerExtension).Assembly;
		}
		return assembly;
	}

	private List<StringResourceID> GetStringResourceIDs()
	{
		List<StringResourceID> list = new List<StringResourceID>();
		foreach (StringResourceID item2 in ResourceChain)
		{
			StringResourceID stringResourceID = new StringResourceID(item2.AssemblyName, item2.ResourcesClassName, item2.Key);
			if (string.IsNullOrWhiteSpace(stringResourceID.AssemblyName))
			{
				stringResourceID.AssemblyName = AssemblyName;
			}
			if (string.IsNullOrWhiteSpace(stringResourceID.ResourcesClassName))
			{
				stringResourceID.ResourcesClassName = ResourcesClassName;
			}
			if (string.IsNullOrWhiteSpace(stringResourceID.Key))
			{
				stringResourceID.Key = Key;
			}
			list.Add(stringResourceID);
		}
		StringResourceID item = new StringResourceID(AssemblyName, ResourcesClassName, Key);
		if (!list.Contains(item))
		{
			list.Add(item);
		}
		return list;
	}

	static LocalizerExtension()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
	}
}
