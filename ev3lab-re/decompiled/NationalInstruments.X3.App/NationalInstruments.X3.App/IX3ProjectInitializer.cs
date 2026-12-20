using System.Windows;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.X3.App;

public interface IX3ProjectInitializer
{
	void Initialize(Project project, string templateProjectPath);

	void OpenFilesOnProjectOpen(Project project);

	FrameworkElement CreateWelcomeWindowContent();
}
