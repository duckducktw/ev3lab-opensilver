using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ClientInterfaces;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class OpenFileFromShellArgs : EventArgs
{
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	public string Filename { get; set; }
}
