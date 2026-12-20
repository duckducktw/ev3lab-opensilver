using System;

namespace Divelements.SandDock;

public class ToolWindowEventArgs : EventArgs
{
	private ToolWindow x76b3d9d2638e5ecd;

	public ToolWindow Window => x76b3d9d2638e5ecd;

	internal ToolWindowEventArgs(ToolWindow window)
	{
		x76b3d9d2638e5ecd = window;
	}
}
