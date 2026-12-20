using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class ActiveEditorChangedArgs : EventArgs
{
	public DocumentEditControl ActiveEditor { get; private set; }

	public ActiveEditorChangedArgs(DocumentEditControl activeEditor)
	{
		ActiveEditor = activeEditor;
	}
}
