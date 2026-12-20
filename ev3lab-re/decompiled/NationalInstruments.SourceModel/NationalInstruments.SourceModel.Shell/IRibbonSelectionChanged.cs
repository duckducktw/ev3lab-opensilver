using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Shell;

public interface IRibbonSelectionChanged
{
	void SelectionChanged(IEnumerable<IDesignerItem> selectedItems);

	void Detach();
}
