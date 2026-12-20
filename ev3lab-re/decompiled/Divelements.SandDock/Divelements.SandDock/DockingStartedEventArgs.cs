using System;
using Divelements.SandDock.InteractiveDocking;

namespace Divelements.SandDock;

public class DockingStartedEventArgs : EventArgs
{
	private WindowDragSourceType x6e664442a9e05ea0;

	private DockingRules xd447c58f1b8b8e4b;

	public WindowDragSourceType DragSource => x6e664442a9e05ea0;

	public DockingRules DockingRules => xd447c58f1b8b8e4b;

	internal DockingStartedEventArgs(WindowDragSourceType dragSource, DockingRules dockingRules)
	{
		x6e664442a9e05ea0 = dragSource;
		xd447c58f1b8b8e4b = dockingRules;
	}
}
