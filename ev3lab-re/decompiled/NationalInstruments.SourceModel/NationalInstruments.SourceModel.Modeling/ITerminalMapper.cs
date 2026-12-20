using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITerminalMapper
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Relink", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	IEnumerable<Mapping<Terminal>> MapTerminalsForRelink(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals);

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	IEnumerable<Mapping<Terminal>> MapTerminalsForReplace(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals);
}
