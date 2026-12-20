using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MetaData", Justification = "TODO")]
public interface ISimpleControlTypeMetaData
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	string UniqueID { get; }
}
