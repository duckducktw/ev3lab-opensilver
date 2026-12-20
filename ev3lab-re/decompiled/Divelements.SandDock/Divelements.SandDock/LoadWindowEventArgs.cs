using System;

namespace Divelements.SandDock;

public class LoadWindowEventArgs : EventArgs
{
	private Guid xb51cd75f17ace1ec;

	private ToolWindow x76b3d9d2638e5ecd;

	public Guid Guid => xb51cd75f17ace1ec;

	public ToolWindow Window
	{
		get
		{
			return x76b3d9d2638e5ecd;
		}
		set
		{
			x76b3d9d2638e5ecd = value;
		}
	}

	internal LoadWindowEventArgs(Guid guid)
	{
		xb51cd75f17ace1ec = guid;
	}
}
