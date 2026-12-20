using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public interface IImageStateCommandParameter
{
	ImageSource LargeImage { get; set; }

	ImageSource SmallImage { get; set; }
}
