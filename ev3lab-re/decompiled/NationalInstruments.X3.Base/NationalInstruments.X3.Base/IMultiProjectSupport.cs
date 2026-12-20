using NationalInstruments.Composition;

namespace NationalInstruments.X3.Base;

public interface IMultiProjectSupport
{
	X3ProjectInstance GetX3ProjectInstanceForHost(ICompositionHost host);

	void OpenProjectTemplateLink(string link, X3ProjectInstance referringProjectInstance);
}
