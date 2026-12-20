using System.Collections.Generic;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Shell;

public interface IProvideRibbonContent
{
	IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> selection);

	IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> selection);
}
