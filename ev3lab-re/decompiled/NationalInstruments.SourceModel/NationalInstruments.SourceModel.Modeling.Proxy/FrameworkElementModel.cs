using System;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class FrameworkElementModel : UIElementModel
{
	public static readonly PropertyIdentifier ResourcesIdentifier = new PropertyIdentifier("Resources");

	public void AddResource(string key, XamlElement resource)
	{
		ResourceDictionaryModelElement resourceDictionaryModelElement = GetReferenceProperty(ResourcesIdentifier, createIfNotExists: true) as ResourceDictionaryModelElement;
		resourceDictionaryModelElement.Add(key, resource);
	}

	public void RemoveResource(string key)
	{
		if (GetReferenceProperty(ResourcesIdentifier) is ResourceDictionaryModelElement resourceDictionaryModelElement)
		{
			resourceDictionaryModelElement.Remove(key);
		}
	}

	public void SetPropertyAsDynamicResource(PropertyIdentifier identifier, string key, bool useTransactions)
	{
		object propertyObject = identifier.GetPropertyObject(ReflectedType, favorDependencyProperty: true);
		if (propertyObject == null || !(propertyObject is DependencyProperty))
		{
			throw new ArgumentException("Only dependency properties may be bound to DynamicResources.", "identifier");
		}
		MarkupExtension markupExtension = new MarkupExtension();
		markupExtension.Name = "DynamicResource";
		markupExtension.Properties[key] = string.Empty;
		SetValueProperty(identifier, markupExtension, useTransactions);
	}

	protected override PropertyExpression CreatePropertyExpression(PropertyIdentifier propIdent, object value)
	{
		return base.CreatePropertyExpression(propIdent, value);
	}

	protected internal override bool HasResource(string key)
	{
		if (!(GetReferenceProperty(ResourcesIdentifier) is ResourceDictionaryModelElement resourceDictionaryModelElement) || !resourceDictionaryModelElement.Keys.Cast<object>().Contains(key))
		{
			return base.HasResource(key);
		}
		return true;
	}

	protected internal override XamlElement AncestorWithResource(string key)
	{
		if (!(GetReferenceProperty(ResourcesIdentifier) is ResourceDictionaryModelElement resourceDictionaryModelElement) || !resourceDictionaryModelElement.Keys.Cast<object>().Contains(key))
		{
			return base.AncestorWithResource(key);
		}
		return this;
	}
}
