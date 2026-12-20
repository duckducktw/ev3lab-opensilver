using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public interface IAcceptInitObject
{
	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "object", Justification = "It's fine.")]
	void Initialize(object initObject);
}
