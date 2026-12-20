namespace NationalInstruments.SourceModel.Envoys;

public interface IProjectInitialization
{
	void OnProjectCreated(Project project);

	void InitializeTarget(TargetEnvoy target);
}
