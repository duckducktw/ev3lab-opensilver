using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "API", Justification = "TODO")]
public interface IGuidedHelpAPI
{
	IMediaDictionary MediaDictionary { get; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Javascript", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	void JavascriptFunction(string p);
}
