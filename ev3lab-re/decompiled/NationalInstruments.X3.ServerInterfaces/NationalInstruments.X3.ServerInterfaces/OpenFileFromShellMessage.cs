using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ServerInterfaces;

public class OpenFileFromShellMessage : ServerMessage
{
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	public string Filename { get; set; }
}
