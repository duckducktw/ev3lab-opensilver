using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class XamlNamespaceVisitor : BaseElementVisitor
{
	public Collection<string> Namespaces { get; private set; }

	public XamlGeneratorOption Option { get; private set; }

	public override ElementVisitorBaseCalling BaseCalling => ElementVisitorBaseCalling.None;

	public XamlNamespaceVisitor(XamlGeneratorOption option)
	{
		Namespaces = new Collection<string>();
		Option = option;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public override void VisitXamlElement(XamlElement xamlElement)
	{
		if (!Namespaces.Contains("http://schemas.microsoft.com/winfx/2006/xaml"))
		{
			Namespaces.Add("http://schemas.microsoft.com/winfx/2006/xaml");
		}
		if (xamlElement.Name != QualifiedName.Empty && xamlElement.Name.Leaf != xamlElement.XamlName && !Namespaces.Contains("NationalInstruments.Designer"))
		{
			Namespaces.Add("NationalInstruments.Designer");
		}
		XamlElementTypeInfo typeInfo = xamlElement.GetTypeInfo(Option.HintsFromOption());
		if (!Namespaces.Contains(typeInfo.ElementNamespace))
		{
			Namespaces.Add(typeInfo.ElementNamespace);
		}
		XamlGeneratingHints hints = Option.HintsFromOption();
		foreach (XamlElementPropertyInfo item in xamlElement.PropertyEnumerator(hints))
		{
			PropertyIdentifier propertyIdentifier = item.PropertyIdentifier;
			PropertyUsageAttribute propertyUsage = propertyIdentifier.GetPropertyUsage(xamlElement.ReflectedType, favorDependencyProperty: true);
			if ((propertyUsage != null && ((Option == XamlGeneratorOption.DesignTime && !propertyUsage.DesignTime) || (Option == XamlGeneratorOption.CompileTime && !propertyUsage.CompileTime))) || XamlModelGenerator.FilterProperty(xamlElement.ReflectedType, item.PropertyIdentifier, Option) || item.Value == null)
			{
				continue;
			}
			if ((object)item.PropertyIdentifier.AttachedType != null)
			{
				string xmlnsFromType = ReflectionHelpers.GetXmlnsFromType(item.PropertyIdentifier.AttachedType);
				if (!Namespaces.Contains(xmlnsFromType))
				{
					Namespaces.Add(xmlnsFromType);
				}
			}
			else if (item.Value is Type && XamlModelGenerator.XTypeMarkupSupported(XamlModelGenerator.Platform, Option))
			{
				string xmlnsFromType2 = ReflectionHelpers.GetXmlnsFromType((Type)item.Value);
				if (!Namespaces.Contains(xmlnsFromType2))
				{
					Namespaces.Add(xmlnsFromType2);
				}
			}
		}
		IEnumerable<string> enumerable = xamlElement.AdditionalXamlNamespaces(hints);
		if (enumerable.Any())
		{
			foreach (string item2 in enumerable)
			{
				if (!Namespaces.Contains(item2))
				{
					Namespaces.Add(item2);
				}
			}
		}
		foreach (XamlElement xamlElementDescendant in xamlElement.GetXamlElementDescendants())
		{
			xamlElementDescendant.AcceptVisitor(this);
		}
	}
}
