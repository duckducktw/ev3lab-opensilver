using System.Collections.Generic;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Shell;

public interface IProvideToolWindowRibbonContent
{
	IEnumerable<Control> CreateRibbonContent();
}
