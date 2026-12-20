using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Designer;

public class ModelVisualRemovingEventArgs : RoutedUIEventArgs
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Re", Justification = "TODO")]
	public bool ReAdd { get; private set; }

	public ModelVisualRemovingEventArgs(DependencyObject source, bool reAdd)
		: base(DesignerEditControl.ModelVisualRemovingEvent, source)
	{
		ReAdd = reAdd;
	}
}
