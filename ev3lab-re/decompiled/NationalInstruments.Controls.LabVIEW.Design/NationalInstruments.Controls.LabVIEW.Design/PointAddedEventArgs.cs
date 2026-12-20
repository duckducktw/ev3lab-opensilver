using System;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class PointAddedEventArgs : EventArgs
{
	private PathGeometry _oldPathGeometry;

	private PathGeometry _newPathGeometry;

	public PathGeometry OldPathGeometry => _oldPathGeometry;

	public PathGeometry NewPathGeometry => _newPathGeometry;

	public PointAddedEventArgs(PathGeometry oldGeometry, PathGeometry newGeometry)
	{
		_oldPathGeometry = oldGeometry;
		_newPathGeometry = newGeometry;
	}
}
