using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[Export(typeof(UpdateNameVisitor))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class UpdateNameVisitor
{
	[Import(AllowDefault = true)]
	public INameMappingProvider NameMappingProvider { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
	public void UpdateNamespacesForTypelessRoot(TypelessXamlElement rootElement)
	{
		UpdateNamespacesForTypelessElement(rootElement);
	}

	private void UpdateNamespacesForTypelessElement(TypelessXamlElement element)
	{
		if (NameMappingProvider == null)
		{
			return;
		}
		NameMappingRule nameMappingRule = NameMappingProvider.OrderedRules.FirstOrDefault((NameMappingRule rule) => rule.Match(element.ParsedType));
		if (nameMappingRule != null)
		{
			element.ParsedType = nameMappingRule.Replace(element.ParsedType);
		}
		foreach (NameWithNamespace nwns in element.AttributePropertyValues.Keys.ToList())
		{
			List<NameMappingRule> orderedRules = NameMappingProvider.OrderedRules;
			Func<NameMappingRule, bool> predicate = (NameMappingRule rule) => rule.MatchNamespace(nwns);
			NameMappingRule nameMappingRule2 = orderedRules.FirstOrDefault(predicate);
			if (nameMappingRule2 != null)
			{
				element.AttributePropertyValues.ReplaceKey(nwns, nameMappingRule2.Replace(nwns));
			}
		}
		foreach (NameWithNamespace nwns2 in element.ElementPropertyValues.Keys.ToList())
		{
			List<NameMappingRule> orderedRules2 = NameMappingProvider.OrderedRules;
			Func<NameMappingRule, bool> predicate2 = (NameMappingRule rule) => rule.MatchNamespace(nwns2);
			NameMappingRule nameMappingRule3 = orderedRules2.FirstOrDefault(predicate2);
			if (nameMappingRule3 != null)
			{
				element.ElementPropertyValues.ReplaceKey(nwns2, nameMappingRule3.Replace(nwns2));
			}
		}
		foreach (TypelessXamlElement item in element.TypelessXamlElementChildren())
		{
			UpdateNamespacesForTypelessElement(item);
		}
	}
}
