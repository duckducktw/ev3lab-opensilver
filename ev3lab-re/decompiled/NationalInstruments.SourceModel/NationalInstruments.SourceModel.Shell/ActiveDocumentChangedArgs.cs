using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class ActiveDocumentChangedArgs : EventArgs
{
	public Document ActiveDocument { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "activedocument", Justification = "TODO")]
	public ActiveDocumentChangedArgs(Document activedocument)
	{
		ActiveDocument = activedocument;
	}
}
