using System;

namespace Divelements.SandDock.InteractiveDocking;

public class DockingOperationCompletedEventArgs : EventArgs
{
	private DockingOperationBase x1437816edeb48c46;

	public DockingOperationBase Operation => x1437816edeb48c46;

	internal DockingOperationCompletedEventArgs(DockingOperationBase operation)
	{
		x1437816edeb48c46 = operation;
	}
}
