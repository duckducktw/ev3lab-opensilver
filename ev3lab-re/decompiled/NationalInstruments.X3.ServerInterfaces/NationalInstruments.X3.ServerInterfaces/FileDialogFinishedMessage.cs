using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ServerInterfaces;

public class FileDialogFinishedMessage : ServerMessage
{
	public bool Canceled { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> Files { get; set; }

	public FileDialogFinishedMessage()
	{
		Files = new List<string>();
	}
}
