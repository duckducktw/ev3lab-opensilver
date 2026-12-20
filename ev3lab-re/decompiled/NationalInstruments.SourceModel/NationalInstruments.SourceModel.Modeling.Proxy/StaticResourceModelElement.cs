using System;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class StaticResourceModelElement : XamlElement
{
	public string ResourceKey { get; private set; }

	public XamlElement ResourceReferent
	{
		get
		{
			if (AncestorWithResource(ResourceKey) is FrameworkElementModel frameworkElementModel)
			{
				if (!(frameworkElementModel.GetReferenceProperty(new PropertyIdentifier("Resources")) is ResourceDictionaryModelElement resourceDictionaryModelElement))
				{
					return null;
				}
				return resourceDictionaryModelElement[ResourceKey];
			}
			return null;
		}
	}

	public override Type ReflectedType
	{
		get
		{
			if (ResourceReferent == null)
			{
				return base.ReflectedType;
			}
			return ResourceReferent.ReflectedType;
		}
	}

	public StaticResourceModelElement(string resourceKey)
	{
		ResourceKey = resourceKey;
	}

	protected override ProxiedElementEntry CreateProxiedObject(int proxiedEntryId)
	{
		if (Parent == null && OwningXamlElement == null)
		{
			throw new InvalidOperationException();
		}
		XamlElement resourceReferent = ResourceReferent;
		if (resourceReferent != null)
		{
			return resourceReferent.GetProxiedEntryById(proxiedEntryId, createIfNotExists: true);
		}
		throw new InvalidOperationException("There must be a model for the resource referred to.");
	}

	public override XamlElementTypeInfo GetTypeInfo(XamlGeneratingHints hints)
	{
		return new XamlElementTypeInfo(null, "StaticResource", string.Empty);
	}

	public override object GetValueProperty(PropertyIdentifier propIdent)
	{
		XamlElement resourceReferent = ResourceReferent;
		if (resourceReferent != null)
		{
			return resourceReferent.GetValueProperty(propIdent);
		}
		throw new InvalidOperationException("There must be a model for the resource referred to.");
	}

	public override XamlElement GetReferenceProperty(PropertyIdentifier propIdent, bool createIfNotExists)
	{
		XamlElement resourceReferent = ResourceReferent;
		if (resourceReferent != null)
		{
			return resourceReferent.GetReferenceProperty(propIdent, createIfNotExists);
		}
		throw new InvalidOperationException("There must be a model for the resource referred to.");
	}

	public override void SetValueProperty(PropertyIdentifier property, object value, bool useTransactions)
	{
		XamlElement resourceReferent = ResourceReferent;
		if (resourceReferent != null)
		{
			resourceReferent.SetValueProperty(property, value, useTransactions);
			return;
		}
		throw new InvalidOperationException("There must be a model for the resource referred to.");
	}
}
