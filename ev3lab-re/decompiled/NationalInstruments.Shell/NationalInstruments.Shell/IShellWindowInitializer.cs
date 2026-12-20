using System.Windows;

namespace NationalInstruments.Shell;

public interface IShellWindowInitializer
{
	void InitializeShellWindow(FrameworkElement shellWindow);
}
