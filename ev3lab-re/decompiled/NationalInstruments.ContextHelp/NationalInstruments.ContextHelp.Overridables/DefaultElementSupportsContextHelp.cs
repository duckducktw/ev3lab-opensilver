using System.Windows;

namespace NationalInstruments.ContextHelp.Overridables;

public class DefaultElementSupportsContextHelp : IElementSupportsContextHelp
{
	public bool CanShowContextHelp(DependencyObject element)
	{
		if (element != null && (!string.IsNullOrEmpty(AttachedProperties.GetHelpId(element)) || AttachedProperties.GetHasHelp(element)))
		{
			return true;
		}
		return false;
	}
}
