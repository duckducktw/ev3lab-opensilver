using System.Windows;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.ContextHelp.Overridables;

public class DefaultDomainIdGenerator : IDomainIdGenerator
{
	public string FindDomainId(DependencyObject element)
	{
		if (element != null && element.GetPseudoInheritedValue(AttachedProperties.DomainIdProperty) is string result)
		{
			return result;
		}
		return string.Empty;
	}
}
