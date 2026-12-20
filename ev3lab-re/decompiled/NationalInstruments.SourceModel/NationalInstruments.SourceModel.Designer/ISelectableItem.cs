using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Documents;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface ISelectableItem
{
	bool ShowStandardSelectionAdorner { get; }

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Select", Justification = "TODO")]
	void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection);

	void Deselect();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	FrameworkElement GetSelectionVisual();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	Collection<Adorner> GetSoftSelectAdorners();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	Collection<Adorner> GetHardSelectAdorners();
}
