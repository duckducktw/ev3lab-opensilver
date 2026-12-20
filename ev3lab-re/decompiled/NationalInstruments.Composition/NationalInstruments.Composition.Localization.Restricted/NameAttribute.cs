using System;
using System.ComponentModel.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Localization.Restricted;

namespace NationalInstruments.Composition.Localization.Restricted;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
public class NameAttribute : Attribute
{
	private readonly string _localizedName;

	public string Name => _localizedName;

	public NameAttribute(Type resourceType)
	{
		_localizedName = LocalizationHelpers.GetLocalizedString(resourceType, LocalizationHelpers.DefaultLocalizedNameResourceKey, PublicResources.MissingStringResource, appendTypeNameToFallback: true, returnNullIfNotFound: false, null);
	}

	public NameAttribute(Type resourceType, string resourceKey)
	{
		_localizedName = LocalizationHelpers.GetLocalizedString(resourceType, resourceKey, PublicResources.MissingStringResource, appendTypeNameToFallback: true, returnNullIfNotFound: false, null);
	}
}
