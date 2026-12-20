using NationalInstruments.ContextHelp.HelpBroker;

namespace NationalInstruments.ContextHelp.HelpContent;

public interface IHelpContent
{
	string HelpType { get; }

	object HelpContent { get; set; }

	void ProcessDynamicHelp(IAnnotationAdapter annotationParser);
}
