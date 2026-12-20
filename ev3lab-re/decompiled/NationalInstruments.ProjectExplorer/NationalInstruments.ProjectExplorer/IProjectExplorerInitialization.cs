using NationalInstruments.ProjectExplorer.Modeling;

namespace NationalInstruments.ProjectExplorer;

public interface IProjectExplorerInitialization
{
	void OnProjectExplorerCreated(ProjectManager projectManager);
}
