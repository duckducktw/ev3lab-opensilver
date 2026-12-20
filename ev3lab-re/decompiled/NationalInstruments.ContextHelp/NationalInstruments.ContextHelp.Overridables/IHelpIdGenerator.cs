using System.Windows;

namespace NationalInstruments.ContextHelp.Overridables;

public interface IHelpIdGenerator
{
	string FindOrGenerateHelpId(DependencyObject element);
}
