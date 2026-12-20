using NationalInstruments.ContextHelp.HelpContent;

namespace NationalInstruments.ContextHelp.HelpDataSource;

public abstract class BaseDataSource : IHelpDataSource
{
	protected abstract IHelpContent RetrieveHelp(HelpSourceInfo sourceInfo, params object[] optionalParameters);

	public IHelpContent RetrieveHelpContent(HelpSourceInfo sourceInfo, params object[] optionalParameters)
	{
		return RetrieveHelp(sourceInfo, optionalParameters);
	}
}
