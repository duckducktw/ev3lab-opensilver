using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Shell;

public interface ISelectionManager
{
	IEnumerable<IDesignerItem> SelectedItems { get; }
}
