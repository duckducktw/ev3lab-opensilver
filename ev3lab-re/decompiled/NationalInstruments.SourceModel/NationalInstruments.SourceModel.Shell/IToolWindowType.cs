using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Shell;

public interface IToolWindowType
{
	Control CreateToolWindow();
}
