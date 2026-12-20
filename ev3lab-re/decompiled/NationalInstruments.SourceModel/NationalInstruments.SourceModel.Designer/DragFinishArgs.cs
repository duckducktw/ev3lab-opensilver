using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class DragFinishArgs : EventArgs
{
	public DragInformation DragInformation { get; private set; }

	public DesignerEditControl DestinationDesigner { get; private set; }

	public DragFinishArgs(DragInformation dragInformation, DesignerEditControl destinationDesigner)
	{
		DragInformation = dragInformation;
		DestinationDesigner = destinationDesigner;
	}
}
