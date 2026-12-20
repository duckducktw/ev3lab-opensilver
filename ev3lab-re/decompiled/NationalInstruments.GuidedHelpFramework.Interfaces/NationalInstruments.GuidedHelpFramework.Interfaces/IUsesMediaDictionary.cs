using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix", Justification = "It's fine.")]
public interface IUsesMediaDictionary
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IEnumerable<string> GetFileNameList();
}
