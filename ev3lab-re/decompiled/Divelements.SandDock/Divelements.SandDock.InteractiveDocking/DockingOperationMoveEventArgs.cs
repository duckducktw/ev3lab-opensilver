using System;

namespace Divelements.SandDock.InteractiveDocking;

public class DockingOperationMoveEventArgs : EventArgs
{
	private int x873721d4383ca28a;

	public int NewIndex => x873721d4383ca28a;

	internal DockingOperationMoveEventArgs(int newIndex)
	{
		x873721d4383ca28a = newIndex;
	}
}
