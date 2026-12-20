using System.Windows.Controls;

namespace NationalInstruments.Controls.Primitives;

public abstract class Region : Panel
{
	public object Token { get; set; }

	public object Geometry { get; set; }

	public object Padding { get; set; }
}
