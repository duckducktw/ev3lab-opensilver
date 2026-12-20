using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public static class PopupControlHelpers
{
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public static void ClosePopup(UserControl theControl)
	{
		VisualTreeWalker.FindAncestorOfType<PopupOverlay>((DependencyObject)(object)theControl)?.ClosePopup();
		VisualTreeWalker.FindAncestorOfType<X3PopupOverlay>((DependencyObject)(object)theControl)?.ClosePopup();
	}
}
