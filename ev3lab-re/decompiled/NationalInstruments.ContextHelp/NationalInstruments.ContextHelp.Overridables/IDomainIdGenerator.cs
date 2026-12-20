using System.Windows;

namespace NationalInstruments.ContextHelp.Overridables;

public interface IDomainIdGenerator
{
	string FindDomainId(DependencyObject element);
}
