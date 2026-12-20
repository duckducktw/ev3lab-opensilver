namespace NationalInstruments.Shell;

public interface IApplicationPage
{
	void ShowShell();

	void HandleShellInitialized();

	void HandleUpdateAvailable();
}
