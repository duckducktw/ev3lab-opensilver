using System.Windows;

namespace NationalInstruments.ContextHelp.Overridables;

public interface IElementSupportsContextHelp
{
	bool CanShowContextHelp(DependencyObject element);
}
