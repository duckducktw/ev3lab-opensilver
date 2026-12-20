using System;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.ContextHelp.HelpBroker;

[Export(typeof(HelpBrokerFactory))]
public class HelpBrokerFactory
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[ImportMany(typeof(IHelpBroker), AllowRecomposition = true)]
	public Collection<Lazy<IHelpBroker, IHelpBrokerMetadata>> HelpBrokers { get; set; }

	public IHelpBroker GetHelpBroker(string helpBrokerName, string domainId)
	{
		domainId = ((domainId == null) ? string.Empty : domainId);
		if (HelpBrokers == null)
		{
			return null;
		}
		IHelpBroker result = null;
		foreach (Lazy<IHelpBroker, IHelpBrokerMetadata> helpBroker in HelpBrokers)
		{
			if (helpBroker.Metadata.Name.Equals(helpBrokerName) && helpBroker.Metadata.DomainId == domainId)
			{
				result = helpBroker.Value;
				break;
			}
		}
		return result;
	}
}
