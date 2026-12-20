using NationalInstruments.ContextHelp.HelpContent;

namespace NationalInstruments.ContextHelp.HelpDataSource;

public interface IHelpDataSource
{
	IHelpContent RetrieveHelpContent(HelpSourceInfo sourceInfo, params object[] optionalParameters);
}
