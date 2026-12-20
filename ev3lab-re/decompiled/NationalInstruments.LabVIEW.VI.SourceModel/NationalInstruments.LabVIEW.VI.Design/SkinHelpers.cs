using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

public sealed class SkinHelpers
{
	public const string DefaultSkin = "Metallic";

	private static Dictionary<string, ISkinProvider> _providers = new Dictionary<string, ISkinProvider>();

	private SkinHelpers()
	{
	}

	private static ISkinProvider LoadProvider(ICompositionHost host, string controlSkin)
	{
		IEnumerable<Lazy<ISkinProvider, ISkinProviderInfo>> exports = host.CompositionContainer.GetExports<ISkinProvider, ISkinProviderInfo>();
		return exports.FirstOrDefault((Lazy<ISkinProvider, ISkinProviderInfo> lazy) => lazy.Metadata.SkinName == controlSkin)?.Value;
	}

	private static ISkinProvider GetSkinProvider(ICompositionHost host, string controlSkin)
	{
		if (string.IsNullOrEmpty(controlSkin))
		{
			return null;
		}
		if (!_providers.ContainsKey(controlSkin))
		{
			_providers.Add(controlSkin, LoadProvider(host, controlSkin));
		}
		return _providers[controlSkin];
	}

	public static void ApplyControlSkin(ISkinUpdater skinUpdater, string controlSkin, XamlElementFactory factory)
	{
		UpdateSkin(skinUpdater, controlSkin, factory);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "factory", Justification = "TODO")]
	private static void UpdateSkin(ISkinUpdater skinUpdater, string controlSkin, XamlElementFactory factory)
	{
		skinUpdater.UpdateSkins(controlSkin);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public static Uri GetSkinUri(ICompositionHost host, string controlSkin, bool forSilverlight, Type t)
	{
		ISkinProvider skinProvider = GetSkinProvider(host, controlSkin);
		if (skinProvider != null)
		{
			string text = skinProvider.SkinPathFromType(t, forSilverlight);
			if (!string.IsNullOrEmpty(text))
			{
				return new Uri(text, UriKind.Relative);
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public static string GetSkinString(ICompositionHost host, string controlSkin, bool forSilverlight, Type t)
	{
		ISkinProvider skinProvider = GetSkinProvider(host, controlSkin);
		return skinProvider.SkinPathFromType(t, forSilverlight);
	}

	private static void SetupSkinForModelElement(ISkinUpdater skinUpdater, XamlElement element)
	{
		if (skinUpdater == null)
		{
			return;
		}
		skinUpdater.AddRequiredSkin(element.ReflectedType);
		if (element.Children.Count <= 0)
		{
			return;
		}
		foreach (XamlElement item in element.Children.Cast<XamlElement>())
		{
			SetupSkinForModelElement(skinUpdater, item);
		}
	}

	public static void SetupSkins(ISkinUpdater skinUpdater, XamlElement element)
	{
		if (element != null)
		{
			SetupSkinForModelElement(skinUpdater, element);
			string controlSkin = GetControlSkin(element);
			if (!string.IsNullOrEmpty(controlSkin))
			{
				skinUpdater.UpdateSkins(controlSkin);
			}
		}
	}

	private static string GetControlSkin(XamlElement element)
	{
		string result = string.Empty;
		XamlElement xamlElement = element;
		if (!(element is FrontPanel))
		{
			xamlElement = element;
			while (xamlElement != null && !(xamlElement is FrontPanel))
			{
				if (!(xamlElement.Parent is XamlElement))
				{
					xamlElement = null;
					break;
				}
				xamlElement = (XamlElement)xamlElement.Parent;
			}
		}
		if (xamlElement != null)
		{
			result = (string)xamlElement.GetValueProperty(new PropertyIdentifier("ControlSkin"));
		}
		return result;
	}
}
