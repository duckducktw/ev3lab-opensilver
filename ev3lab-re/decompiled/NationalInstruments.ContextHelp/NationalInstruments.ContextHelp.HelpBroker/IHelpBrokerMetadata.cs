using System.Collections.Generic;
using System.ComponentModel;

namespace NationalInstruments.ContextHelp.HelpBroker;

public interface IHelpBrokerMetadata
{
	string Name { get; }

	[DefaultValue("")]
	string DomainId { get; }

	[DefaultValue(null)]
	IEnumerable<string> ConfigurationItems { get; }
}
