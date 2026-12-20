using System.Windows.Media;

namespace NationalInstruments.ProjectExplorer;

public interface IProjectItemOverlaySupport
{
	ImageSource TopLeftOverlay { get; }

	ImageSource TopRightOverlay { get; }

	ImageSource BottomLeftOverlay { get; }

	ImageSource BottomRightOverlay { get; }
}
