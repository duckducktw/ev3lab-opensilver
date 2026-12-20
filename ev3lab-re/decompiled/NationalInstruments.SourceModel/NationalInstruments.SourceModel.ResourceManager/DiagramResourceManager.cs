using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace NationalInstruments.SourceModel.ResourceManager;

[Export(typeof(IResourceManager))]
public class DiagramResourceManager : IResourceManager
{
	private Dictionary<Assembly, System.Resources.ResourceManager> _resourceManagers;

	private CultureInfo _culture;

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IAssemblyResources, IAssemblyResourcesInfo>> AssemblyResources { get; set; }

	public DiagramResourceManager()
	{
		_culture = CultureInfo.CurrentUICulture;
		_resourceManagers = new Dictionary<Assembly, System.Resources.ResourceManager>();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public string LoadString(Type forType, string stringName)
	{
		return LoadString(forType.Assembly, stringName);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public string LoadString(Assembly assembly, string stringName)
	{
		string text = null;
		if (InitResources(assembly))
		{
			text = _resourceManagers[assembly].GetString(stringName, _culture);
		}
		if (string.IsNullOrEmpty(text))
		{
			foreach (Lazy<IAssemblyResources, IAssemblyResourcesInfo> assemblyResource in AssemblyResources)
			{
				string providedResourcesPrefix = assemblyResource.Metadata.ProvidedResourcesPrefix;
				if (!string.IsNullOrEmpty(providedResourcesPrefix) && stringName.StartsWith(providedResourcesPrefix, StringComparison.Ordinal))
				{
					System.Resources.ResourceManager resources = assemblyResource.Value.GetResources();
					text = resources.GetString(stringName, _culture);
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
				}
			}
		}
		return text;
	}

	private bool InitResources(Assembly assembly)
	{
		if ((object)assembly == null)
		{
			return false;
		}
		if (_resourceManagers.ContainsKey(assembly))
		{
			return true;
		}
		string text = assembly.FullName.Substring(0, assembly.FullName.IndexOf(','));
		System.Resources.ResourceManager resourceManager = null;
		foreach (Lazy<IAssemblyResources, IAssemblyResourcesInfo> assemblyResource in AssemblyResources)
		{
			if (assemblyResource.Metadata.AssemblyName == text)
			{
				resourceManager = assemblyResource.Value.GetResources();
				break;
			}
		}
		if (resourceManager != null)
		{
			_resourceManagers.Add(assembly, resourceManager);
			return true;
		}
		return false;
	}
}
