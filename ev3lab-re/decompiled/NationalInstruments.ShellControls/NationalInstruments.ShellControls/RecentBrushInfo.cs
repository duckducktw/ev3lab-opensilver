using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public class RecentBrushInfo
{
	public FrameworkElement Element { get; set; }

	public string PropertyName { get; set; }

	public Brush Brush { get; set; }
}
