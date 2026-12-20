using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.SourceModel.Designer;

public interface IPlacementHelperMasterTool
{
	void PlacementHelperToolFinished();

	void PlacementHelperToolCanceled();

	void PlacementHelperToolFinished(IEnumerable<UIElement> elements);
}
